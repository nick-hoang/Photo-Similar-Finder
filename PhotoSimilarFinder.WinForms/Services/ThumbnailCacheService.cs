using System;
using System.Collections.Concurrent;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace PhotoSimilarFinder.WinForms.Services;

public sealed class ThumbnailCacheService : IDisposable
{
    private readonly ConcurrentDictionary<string, CacheEntry> _memoryCache = new(StringComparer.OrdinalIgnoreCase);
    private readonly StoragePaths? _storagePaths;
    private readonly bool _enableDiskCache;
    private readonly IPdfImageExtractor? _pdfExtractor;
    private bool _enablePdfSupport = true;

    public ThumbnailCacheService(StoragePaths? storagePaths = null, bool enableDiskCache = true, IPdfImageExtractor? pdfExtractor = null, bool enablePdfSupport = true)
    {
        _storagePaths = storagePaths;
        _enableDiskCache = enableDiskCache && storagePaths != null;
        _pdfExtractor = pdfExtractor;
        _enablePdfSupport = enablePdfSupport && pdfExtractor != null;
        if (_enableDiskCache)
        {
            Directory.CreateDirectory(_storagePaths!.ThumbnailsDirectory);
        }
    }

    public void SetPdfSupportEnabled(bool enabled)
    {
        _enablePdfSupport = enabled && _pdfExtractor != null;
    }

    public Task<Image?> GetThumbnailAsync(string filePath, int maxEdge, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
        {
            return Task.FromResult<Image?>(null);
        }

        if (maxEdge <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(maxEdge), "Max edge must be greater than zero.");
        }

        return Task.Run(() => GetOrCreateThumbnail(filePath, maxEdge, cancellationToken), cancellationToken);
    }

    public void Clear()
    {
        foreach (var entry in _memoryCache.Values)
        {
            entry.Image.Dispose();
        }

        _memoryCache.Clear();
    }

    public void Dispose()
    {
        Clear();
        GC.SuppressFinalize(this);
    }

    private Image? GetOrCreateThumbnail(string filePath, int maxEdge, CancellationToken cancellationToken)
    {
        var lastWrite = File.GetLastWriteTimeUtc(filePath);
        var cacheKey = BuildCacheKey(filePath, maxEdge);

        // Check memory cache first
        if (_memoryCache.TryGetValue(cacheKey, out var entry) && entry.LastWriteUtc == lastWrite)
        {
            entry.LastAccessUtc = DateTime.UtcNow;
            return Clone(entry.Image);
        }

        // Try disk cache if enabled
        if (_enableDiskCache)
        {
            var diskPath = GetDiskCachePath(filePath, maxEdge);
            if (File.Exists(diskPath))
            {
                var diskInfo = new FileInfo(diskPath);
                if (diskInfo.LastWriteTimeUtc >= lastWrite)
                {
                    try
                    {
                        using var diskStream = new FileStream(diskPath, FileMode.Open, FileAccess.Read, FileShare.Read);
                        using var tempBitmap = new Bitmap(diskStream);
                        // Clone to detach from stream
                        var diskThumbnail = new Bitmap(tempBitmap);
                        var newEntry = new CacheEntry(diskThumbnail, lastWrite, DateTime.UtcNow);
                        _memoryCache.AddOrUpdate(cacheKey, newEntry, (_, oldEntry) =>
                        {
                            oldEntry.Image.Dispose();
                            return newEntry;
                        });
                        return Clone(diskThumbnail);
                    }
                    catch
                    {
                        // Disk cache corrupted, regenerate
                    }
                }
            }
        }

        // Create new thumbnail
        var thumbnail = CreateThumbnail(filePath, maxEdge, cancellationToken);
        if (thumbnail == null)
        {
            return null;
        }

        // Save to disk cache if enabled
        if (_enableDiskCache)
        {
            try
            {
                var diskPath = GetDiskCachePath(filePath, maxEdge);
                Directory.CreateDirectory(Path.GetDirectoryName(diskPath)!);
                thumbnail.Save(diskPath, ImageFormat.Png);
            }
            catch
            {
                // Disk save failed, continue with memory cache only
            }
        }

        var newEntry2 = new CacheEntry(thumbnail, lastWrite, DateTime.UtcNow);
        _memoryCache.AddOrUpdate(cacheKey, newEntry2, (_, oldEntry) =>
        {
            oldEntry.Image.Dispose();
            return newEntry2;
        });

        return Clone(thumbnail);
    }

    private Image? CreateThumbnail(string filePath, int maxEdge, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        Image? original = null;
        Image? clonedOriginal = null;
        try
        {
            // Handle PDF files (only if PDF support is enabled)
            if (_enablePdfSupport && SupportedFileExtensions.IsPdf(filePath))
            {
                if (_pdfExtractor == null)
                {
                    return null;
                }

                original = _pdfExtractor.ExtractFirstPageImageAsync(filePath, cancellationToken).GetAwaiter().GetResult();
                if (original == null)
                {
                    return null;
                }
                
                // Clone to ensure we have an independent copy
                clonedOriginal = (Image)original.Clone();
            }
            else
            {
                // Handle regular image files
                // GDI+ requires the stream to remain open for the image lifetime
                // So we load and immediately clone to detach from the stream
                using var originalStream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
                original = Image.FromStream(originalStream, useEmbeddedColorManagement: false, validateImageData: false);
                // Clone immediately to detach from stream before it's disposed
                clonedOriginal = (Image)original.Clone();
            }

            if (clonedOriginal == null)
            {
                return null;
            }

            var targetSize = CalculateTargetSize(clonedOriginal.Size, maxEdge);

            var bitmap = new Bitmap(maxEdge, maxEdge, PixelFormat.Format32bppArgb);
            bitmap.SetResolution(clonedOriginal.HorizontalResolution, clonedOriginal.VerticalResolution);

            using var graphics = Graphics.FromImage(bitmap);
            graphics.Clear(Color.FromArgb(240, 240, 240));
            graphics.CompositingQuality = CompositingQuality.HighQuality;
            graphics.SmoothingMode = SmoothingMode.HighQuality;
            graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

            var destination = new Rectangle(
                (maxEdge - targetSize.Width) / 2,
                (maxEdge - targetSize.Height) / 2,
                targetSize.Width,
                targetSize.Height);

            cancellationToken.ThrowIfCancellationRequested();
            graphics.DrawImage(clonedOriginal, destination);

            return bitmap;
        }
        finally
        {
            // Dispose cloned copy
            clonedOriginal?.Dispose();
            // Dispose original if it's a PDF (we created it)
            if (original != null && _enablePdfSupport && SupportedFileExtensions.IsPdf(filePath))
            {
                original.Dispose();
            }
        }
    }

    private static Size CalculateTargetSize(Size original, int maxEdge)
    {
        if (original.Width == 0 || original.Height == 0)
        {
            return new Size(Math.Min(maxEdge, Math.Max(original.Width, 1)), Math.Min(maxEdge, Math.Max(original.Height, 1)));
        }

        var maxDimension = Math.Max(original.Width, original.Height);
        if (maxDimension <= maxEdge)
        {
            return original;
        }

        var scale = (double)maxEdge / maxDimension;
        return new Size(
            width: Math.Max(1, (int)Math.Round(original.Width * scale)),
            height: Math.Max(1, (int)Math.Round(original.Height * scale)));
    }

    private static Image Clone(Image source)
        => (Image)source.Clone();

    private static string BuildCacheKey(string path, int maxEdge)
        => string.Create(path.Length + 8, (path, maxEdge), static (span, state) =>
        {
            var (p, size) = state;
            p.AsSpan().CopyTo(span);
            var suffix = $"|{size}";
            suffix.AsSpan().CopyTo(span[p.Length..]);
        });

    private string GetDiskCachePath(string filePath, int maxEdge)
    {
        if (!_enableDiskCache || _storagePaths == null)
        {
            throw new InvalidOperationException("Disk cache not enabled");
        }

        // Create a safe filename from the file path hash
        using var sha256 = SHA256.Create();
        var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(filePath));
        var hashString = Convert.ToHexString(hashBytes).Substring(0, 16);
        var fileName = $"{hashString}_{maxEdge}.png";
        return Path.Combine(_storagePaths.ThumbnailsDirectory, fileName);
    }

    private sealed class CacheEntry
    {
        public CacheEntry(Image image, DateTime lastWriteUtc, DateTime lastAccessUtc)
        {
            Image = image;
            LastWriteUtc = lastWriteUtc;
            LastAccessUtc = lastAccessUtc;
        }

        public Image Image { get; }

        public DateTime LastWriteUtc { get; }

        public DateTime LastAccessUtc { get; set; }
    }
}

