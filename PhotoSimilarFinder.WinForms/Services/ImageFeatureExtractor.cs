using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Numerics;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using PhotoSimilarFinder.WinForms.Features;
using System.Runtime.InteropServices;

namespace PhotoSimilarFinder.WinForms.Services;

public sealed class ImageFeatureExtractor
{
    private const int HistogramBinsPerChannel = 4;
    private const int HistogramLength = HistogramBinsPerChannel * HistogramBinsPerChannel * HistogramBinsPerChannel;
    private readonly ThumbnailCacheService? _thumbnailCache;
    private readonly int _thumbnailSize;
    private readonly IPdfImageExtractor? _pdfExtractor;
    private bool _enablePdfSupport = true;

    public ImageFeatureExtractor(
        ThumbnailCacheService? thumbnailCache = null,
        int thumbnailSize = 512,
        IPdfImageExtractor? pdfExtractor = null,
        bool enablePdfSupport = true)
    {
        _thumbnailCache = thumbnailCache;
        _thumbnailSize = thumbnailSize > 0 ? thumbnailSize : 512;
        _pdfExtractor = pdfExtractor;
        _enablePdfSupport = enablePdfSupport && pdfExtractor != null;
    }

    public void SetPdfSupportEnabled(bool enabled)
    {
        _enablePdfSupport = enabled && _pdfExtractor != null;
    }

    public async Task<ImageFeatureVector?> ExtractAsync(string filePath, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
        {
            return null;
        }

        return await ExtractInternalAsync(filePath, cancellationToken).ConfigureAwait(false);
    }

    private async Task<ImageFeatureVector?> ExtractInternalAsync(string filePath, CancellationToken cancellationToken)
    {
        var info = new FileInfo(filePath);
        
        // Handle PDF files separately (only if PDF support is enabled)
        if (_enablePdfSupport && SupportedFileExtensions.IsPdf(filePath))
        {
            return await ExtractFromPdfAsync(filePath, info, cancellationToken).ConfigureAwait(false);
        }

        // Compute SHA256 and get dimensions from original file in one pass
        Size originalSize = Size.Empty;
        string sha256;
        try
        {
            using var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read, bufferSize: 81920, FileOptions.SequentialScan);
            sha256 = ComputeSha256(stream, cancellationToken);
            
            // Try to get dimensions (skip for PDFs - will get from extracted image)
            if (!SupportedFileExtensions.IsPdf(filePath))
            {
                try
                {
                    stream.Position = 0;
                    using var infoImage = Image.FromStream(stream, useEmbeddedColorManagement: false, validateImageData: false);
                    originalSize = infoImage.Size;
                }
                catch
                {
                    // If image loading fails, continue without dimensions
                }
            }
        }
        catch
        {
            // If reading fails, try to at least get SHA256
            try
            {
                using var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read, bufferSize: 81920, FileOptions.SequentialScan);
                sha256 = ComputeSha256(stream, cancellationToken);
            }
            catch
            {
                return null;
            }
        }

        cancellationToken.ThrowIfCancellationRequested();

        // Get thumbnail from cache (or create if not cached)
        Image? thumbnail = null;
        if (_thumbnailCache != null)
        {
            thumbnail = await _thumbnailCache.GetThumbnailAsync(filePath, _thumbnailSize, cancellationToken).ConfigureAwait(false);
        }

        Bitmap? analysisBitmap = null;
        try
        {
            if (thumbnail != null)
            {
                // Use cached thumbnail - convert to bitmap for analysis
                // Clone to ensure we have an independent copy
                analysisBitmap = new Bitmap(thumbnail.Width, thumbnail.Height, thumbnail.PixelFormat);
                using var graphics = Graphics.FromImage(analysisBitmap);
                graphics.DrawImage(thumbnail, 0, 0);
            }
            else
            {
                // Fallback: create thumbnail from original (if cache not available)
                try
                {
                    using var originalStream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
                    using var original = Image.FromStream(originalStream, useEmbeddedColorManagement: false, validateImageData: false);
                    analysisBitmap = CreateAnalysisBitmap(original, _thumbnailSize);
                }
                catch
                {
                    // If image loading fails, return null
                    return null;
                }
            }

            cancellationToken.ThrowIfCancellationRequested();

            var hash = ComputePerceptualHash(analysisBitmap);
            var histogram = new float[HistogramLength];
            var averageColor = ComputeHistogramAndAverage(analysisBitmap, histogram);

            return new ImageFeatureVector
            {
                PerceptualHash = hash,
                Histogram = histogram,
                Width = originalSize.Width,
                Height = originalSize.Height,
                AverageColor = averageColor,
                Sha256Hash = sha256,
                LastModifiedUtc = info.LastWriteTimeUtc,
                FileSizeBytes = info.Length
            };
        }
        finally
        {
            thumbnail?.Dispose();
            analysisBitmap?.Dispose();
        }
    }

    private async Task<ImageFeatureVector?> ExtractFromPdfAsync(string filePath, FileInfo info, CancellationToken cancellationToken)
    {
        if (_pdfExtractor == null)
        {
            return null;
        }

        // Compute SHA256 from PDF file
        string sha256;
        try
        {
            using var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read, bufferSize: 81920, FileOptions.SequentialScan);
            sha256 = ComputeSha256(stream, cancellationToken);
        }
        catch
        {
            return null;
        }

        cancellationToken.ThrowIfCancellationRequested();

        // Extract first page from PDF
        Image? pdfPageImage = null;
        try
        {
            pdfPageImage = await _pdfExtractor.ExtractFirstPageImageAsync(filePath, cancellationToken).ConfigureAwait(false);
            if (pdfPageImage == null)
            {
                return null;
            }

            cancellationToken.ThrowIfCancellationRequested();

            // Get thumbnail from cache (or create if not cached)
            Image? thumbnail = null;
            if (_thumbnailCache != null)
            {
                thumbnail = await _thumbnailCache.GetThumbnailAsync(filePath, _thumbnailSize, cancellationToken).ConfigureAwait(false);
            }

            Bitmap? analysisBitmap = null;
            try
            {
                if (thumbnail != null)
                {
                    // Clone to ensure we have an independent copy
                    analysisBitmap = new Bitmap(thumbnail.Width, thumbnail.Height, thumbnail.PixelFormat);
                    using var graphics = Graphics.FromImage(analysisBitmap);
                    graphics.DrawImage(thumbnail, 0, 0);
                }
                else
                {
                    // Create analysis bitmap from PDF page image
                    analysisBitmap = CreateAnalysisBitmap(pdfPageImage, _thumbnailSize);
                }

                cancellationToken.ThrowIfCancellationRequested();

                var hash = ComputePerceptualHash(analysisBitmap);
                var histogram = new float[HistogramLength];
                var averageColor = ComputeHistogramAndAverage(analysisBitmap, histogram);

                return new ImageFeatureVector
                {
                    PerceptualHash = hash,
                    Histogram = histogram,
                    Width = pdfPageImage.Width,
                    Height = pdfPageImage.Height,
                    AverageColor = averageColor,
                    Sha256Hash = sha256,
                    LastModifiedUtc = info.LastWriteTimeUtc,
                    FileSizeBytes = info.Length
                };
            }
            finally
            {
                thumbnail?.Dispose();
                analysisBitmap?.Dispose();
            }
        }
        finally
        {
            pdfPageImage?.Dispose();
        }
    }

    private static ulong ComputePerceptualHash(Bitmap bitmap)
    {
        const int size = 32;
        using var resized = new Bitmap(size, size, PixelFormat.Format32bppArgb);
        using (var graphics = Graphics.FromImage(resized))
        {
            graphics.DrawImage(bitmap, new Rectangle(0, 0, size, size));
        }

        double total = 0;
        var gray = new double[size, size];
        for (var y = 0; y < size; y++)
        {
            for (var x = 0; x < size; x++)
            {
                var pixel = resized.GetPixel(x, y);
                var value = pixel.R * 0.299 + pixel.G * 0.587 + pixel.B * 0.114;
                gray[x, y] = value;
                total += value;
            }
        }

        var avg = total / (size * size);
        ulong hash = 0;
        var bitIndex = 0;
        for (var y = 0; y < size; y++)
        {
            for (var x = 0; x < size; x++)
            {
                if (gray[x, y] >= avg)
                {
                    hash |= 1UL << bitIndex;
                }
                bitIndex++;
                if (bitIndex == 64)
                {
                    return hash;
                }
            }
        }

        return hash;
    }

    private static Vector3 ComputeHistogramAndAverage(Bitmap bitmap, float[] histogram)
    {
        var rect = new Rectangle(0, 0, bitmap.Width, bitmap.Height);
        var data = bitmap.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);

        try
        {
            var stride = data.Stride;
            var height = data.Height;
            var width = data.Width;
            var bufferLength = stride * height;
            var buffer = new byte[bufferLength];
            Marshal.Copy(data.Scan0, buffer, 0, bufferLength);

            double totalR = 0;
            double totalG = 0;
            double totalB = 0;
            Array.Clear(histogram, 0, histogram.Length);

            for (var y = 0; y < height; y++)
            {
                var rowIndex = y * stride;
                for (var x = 0; x < width; x++)
                {
                    var pixelIndex = rowIndex + x * 3;
                    var blue = buffer[pixelIndex];
                    var green = buffer[pixelIndex + 1];
                    var red = buffer[pixelIndex + 2];

                    var rBin = red * HistogramBinsPerChannel / 256;
                    var gBin = green * HistogramBinsPerChannel / 256;
                    var bBin = blue * HistogramBinsPerChannel / 256;
                    var index = rBin * HistogramBinsPerChannel * HistogramBinsPerChannel + gBin * HistogramBinsPerChannel + bBin;
                    histogram[index]++;

                    totalR += red;
                    totalG += green;
                    totalB += blue;
                }
            }

            var totalPixels = width * height;
            if (totalPixels == 0)
            {
                return Vector3.Zero;
            }

            var invPixelCount = 1.0 / totalPixels;
            for (var i = 0; i < histogram.Length; i++)
            {
                histogram[i] = (float)(histogram[i] * invPixelCount);
            }

            var inv = 1.0 / (totalPixels * 255.0);
            return new Vector3((float)(totalR * inv), (float)(totalG * inv), (float)(totalB * inv));
        }
        finally
        {
            bitmap.UnlockBits(data);
        }
    }

    private static Bitmap CreateAnalysisBitmap(Image source, int maxEdge)
    {
        var target = new Bitmap(maxEdge, maxEdge, PixelFormat.Format24bppRgb);
        using var graphics = Graphics.FromImage(target);
        graphics.Clear(Color.Black);
        graphics.CompositingQuality = CompositingQuality.HighQuality;
        graphics.SmoothingMode = SmoothingMode.HighQuality;
        graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
        graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

        var scale = Math.Min((float)maxEdge / source.Width, (float)maxEdge / source.Height);
        var scaledWidth = Math.Max(1, (int)Math.Round(source.Width * scale));
        var scaledHeight = Math.Max(1, (int)Math.Round(source.Height * scale));
        var offsetX = (maxEdge - scaledWidth) / 2;
        var offsetY = (maxEdge - scaledHeight) / 2;

        graphics.DrawImage(source, new Rectangle(offsetX, offsetY, scaledWidth, scaledHeight));
        return target;
    }

    private static string ComputeSha256(Stream stream, CancellationToken cancellationToken)
    {
        using var sha256 = SHA256.Create();
        var buffer = new byte[81920];
        int bytesRead;
        while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) > 0)
        {
            cancellationToken.ThrowIfCancellationRequested();
            sha256.TransformBlock(buffer, 0, bytesRead, null, 0);
        }

        sha256.TransformFinalBlock(Array.Empty<byte>(), 0, 0);
        return Convert.ToHexString(sha256.Hash ?? Array.Empty<byte>());
    }
}

