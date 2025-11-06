using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Threading;
using System.Threading.Tasks;
using LiteDB;
using PhotoSimilarFinder.WinForms.Features;

namespace PhotoSimilarFinder.WinForms.Services;

public sealed class FeatureCacheService : IDisposable
{
    private const int EstimatedEntrySizeBytes = 1024;

    private readonly StoragePaths _paths;
    private readonly object _databaseLock = new();
    private readonly object _memoryLock = new();
    private readonly Dictionary<string, CacheEntry> _memoryCache = new(StringComparer.OrdinalIgnoreCase);
    private readonly LinkedList<string> _lru = new();

    private LiteDatabase? _database;
    private ILiteCollection<FeatureDocument>? _collection;
    private FeatureCacheOptions _options = FeatureCacheOptions.Default;
    private long _cacheHits;
    private long _cacheMisses;

    public FeatureCacheService(StoragePaths storagePaths)
    {
        _paths = storagePaths ?? throw new ArgumentNullException(nameof(storagePaths));
    }

    public FeatureCacheOptions Options => _options;

    public string DatabasePath => _paths.DatabasePath;

    private ILiteCollection<FeatureDocument> Collection
    {
        get
        {
            lock (_databaseLock)
            {
                EnsureDatabaseLocked();
                return _collection!;
            }
        }
    }

    public void UpdateOptions(FeatureCacheOptions options)
    {
        _options = options;
        if (_paths.UpdateRoot(options.RootPath))
        {
            ResetDatabase();
        }

        EnforceCapacity();
    }

    public FeatureCacheMetrics GetMetrics()
        => new(Interlocked.Read(ref _cacheHits), Interlocked.Read(ref _cacheMisses));

    public void ResetMetrics()
    {
        Interlocked.Exchange(ref _cacheHits, 0);
        Interlocked.Exchange(ref _cacheMisses, 0);
    }

    public async Task<ImageFeatureVector?> GetOrCreateAsync(
        string filePath,
        ImageFeatureExtractor extractor,
        CancellationToken cancellationToken = default,
        FileEntry? metadata = null)
    {
        // Normalize path to ensure consistent format
        var normalizedPath = Path.GetFullPath(filePath);
        var lastWrite = metadata?.LastModifiedUtc ?? File.GetLastWriteTimeUtc(normalizedPath);

        var cached = await TryGetAsync(normalizedPath, cancellationToken, metadata).ConfigureAwait(false);
        if (cached != null && cached.LastModifiedUtc == lastWrite)
        {
            return cached;
        }

        var vector = await extractor.ExtractAsync(normalizedPath, cancellationToken).ConfigureAwait(false);
        if (vector == null)
        {
            return null;
        }

        await StoreAsync(normalizedPath, vector, cancellationToken, metadata).ConfigureAwait(false);
        return vector;
    }

    public async Task<ImageFeatureVector?> TryGetAsync(
        string filePath,
        CancellationToken cancellationToken = default,
        FileEntry? metadata = null)
    {
        // Normalize path to ensure consistent format
        var normalizedPath = Path.GetFullPath(filePath);

        if (TryGetFromMemory(normalizedPath, out var vector))
        {
            if (metadata == null || vector!.LastModifiedUtc == metadata.LastModifiedUtc)
            {
                Interlocked.Increment(ref _cacheHits);
                return vector;
            }

            RemoveFromMemory(normalizedPath);
        }

        var doc = await Task.Run(() => Collection.FindById(normalizedPath), cancellationToken).ConfigureAwait(false);
        if (doc == null)
        {
            Interlocked.Increment(ref _cacheMisses);
            return null;
        }

        vector = Map(doc);
        AddToMemory(normalizedPath, vector);

        if (metadata != null && vector.LastModifiedUtc != metadata.LastModifiedUtc)
        {
            Interlocked.Increment(ref _cacheMisses);
            RemoveFromMemory(normalizedPath);
            return null;
        }

        Interlocked.Increment(ref _cacheHits);
        return vector;
    }

    public async Task StoreAsync(
        string filePath,
        ImageFeatureVector vector,
        CancellationToken cancellationToken = default,
        FileEntry? metadata = null)
    {
        // Normalize path to ensure consistent format
        var normalizedPath = Path.GetFullPath(filePath);

        AddToMemory(normalizedPath, vector);

        var doc = new FeatureDocument
        {
            Path = normalizedPath,
            PerceptualHash = vector.PerceptualHash,
            Histogram = vector.Histogram,
            Width = vector.Width,
            Height = vector.Height,
            AverageColor = new[] { vector.AverageColor.X, vector.AverageColor.Y, vector.AverageColor.Z },
            Sha256Hash = vector.Sha256Hash,
            LastModifiedUtc = metadata?.LastModifiedUtc ?? vector.LastModifiedUtc,
            FileSizeBytes = metadata?.FileSizeBytes ?? vector.FileSizeBytes
        };

        await Task.Run(() =>
        {
            try
            {
                Collection.Upsert(doc);
            }
            catch (LiteException ex) when (ex.Message.Contains("duplicate key") || ex.Message.Contains("unique index"))
            {
                // If Upsert fails due to unique index violation, delete and re-insert
                Collection.Delete(normalizedPath);
                Collection.Insert(doc);
            }
        }, cancellationToken).ConfigureAwait(false);
    }

    public async Task PrefetchAsync(
        IEnumerable<FileEntry> files,
        ImageFeatureExtractor extractor,
        CancellationToken cancellationToken = default,
        IProgress<IndexerProgress>? progress = null)
    {
        var list = files as ICollection<FileEntry> ?? files.ToList();
        var total = list.Count;
        if (total == 0)
        {
            return;
        }

        var processed = 0;
        foreach (var file in list)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var existing = await TryGetAsync(file.Path, cancellationToken, file).ConfigureAwait(false);
            if (existing == null)
            {
                var vector = await extractor.ExtractAsync(file.Path, cancellationToken).ConfigureAwait(false);
                if (vector != null)
                {
                    await StoreAsync(file.Path, vector, cancellationToken, file).ConfigureAwait(false);
                }
            }

            processed++;
            progress?.Report(new IndexerProgress(processed, total));
        }
    }

    public async Task<IReadOnlyList<CachedFeatureInfo>> ListEntriesAsync(CancellationToken cancellationToken = default)
    {
        return await Task.Run(() =>
        {
            return Collection.FindAll()
                .Select(doc => new CachedFeatureInfo(doc.Path, doc.Sha256Hash ?? string.Empty, doc.LastModifiedUtc, doc.FileSizeBytes))
                .ToList()
                .AsReadOnly();
        }, cancellationToken).ConfigureAwait(false);
    }

    public async Task RemoveAsync(IEnumerable<string> paths, CancellationToken cancellationToken = default)
    {
        var pathSet = new HashSet<string>(paths, StringComparer.OrdinalIgnoreCase);
        if (pathSet.Count == 0)
        {
            return;
        }

        await Task.Run(() =>
        {
            Collection.DeleteMany(doc => pathSet.Contains(doc.Path));
        }, cancellationToken).ConfigureAwait(false);

        foreach (var path in pathSet)
        {
            RemoveFromMemory(path);
        }
    }

    public async Task ClearAllAsync(CancellationToken cancellationToken = default)
    {
        await Task.Run(() =>
        {
            lock (_databaseLock)
            {
                EnsureDatabaseLocked();
                Collection.DeleteAll();
            }
        }, cancellationToken).ConfigureAwait(false);

        lock (_memoryLock)
        {
            _memoryCache.Clear();
            _lru.Clear();
        }
    }

    public Task ShrinkAsync(CancellationToken cancellationToken = default)
    {
        return Task.Run(() =>
        {
            lock (_databaseLock)
            {
                EnsureDatabaseLocked();
                _database?.Rebuild();
            }
        }, cancellationToken);
    }

    private void EnsureDatabaseLocked()
    {
        if (_database != null)
        {
            return;
        }

        var path = _paths.DatabasePath;
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        _database = new LiteDatabase(path);
        _collection = _database.GetCollection<FeatureDocument>("features");
        _collection.EnsureIndex(static x => x.Path, unique: true);
        _collection.EnsureIndex(static x => x.Sha256Hash, unique: false);
    }

    private void ResetDatabase()
    {
        lock (_databaseLock)
        {
            _database?.Dispose();
            _database = null;
            _collection = null;
        }
    }

    private bool TryGetFromMemory(string key, out ImageFeatureVector? vector)
    {
        lock (_memoryLock)
        {
            if (_memoryCache.TryGetValue(key, out var entry))
            {
                _lru.Remove(entry.Node);
                _lru.AddFirst(entry.Node);
                vector = entry.Vector;
                entry.LastAccessUtc = DateTime.UtcNow;
                return true;
            }
        }

        vector = null;
        return false;
    }

    private void AddToMemory(string key, ImageFeatureVector vector)
    {
        lock (_memoryLock)
        {
            if (_memoryCache.TryGetValue(key, out var existing))
            {
                existing.Vector = vector;
                existing.LastAccessUtc = DateTime.UtcNow;
                _lru.Remove(existing.Node);
                _lru.AddFirst(existing.Node);
                return;
            }

            var node = new LinkedListNode<string>(key);
            _lru.AddFirst(node);
            _memoryCache[key] = new CacheEntry
            {
                Vector = vector,
                Node = node,
                LastAccessUtc = DateTime.UtcNow
            };

            EnforceCapacity();
        }
    }

    private void RemoveFromMemory(string key)
    {
        lock (_memoryLock)
        {
            if (_memoryCache.Remove(key, out var entry))
            {
                _lru.Remove(entry.Node);
            }
        }
    }

    private void EnforceCapacity()
    {
        lock (_memoryLock)
        {
            var maxEntries = Math.Max(16, _options.MaxInMemoryEntries > 0
                ? _options.MaxInMemoryEntries
                : (_options.CacheSizeLimitMb * 1024 * 1024) / EstimatedEntrySizeBytes);

            while (_memoryCache.Count > maxEntries && _lru.Count > 0)
            {
                var lastNode = _lru.Last!;
                _lru.RemoveLast();
                _memoryCache.Remove(lastNode.Value);
            }
        }
    }

    private static ImageFeatureVector Map(FeatureDocument doc)
    {
        var avg = doc.AverageColor?.Length == 3
            ? new Vector3(doc.AverageColor[0], doc.AverageColor[1], doc.AverageColor[2])
            : Vector3.Zero;

        return new ImageFeatureVector
        {
            PerceptualHash = doc.PerceptualHash,
            Histogram = doc.Histogram ?? Array.Empty<float>(),
            Width = doc.Width,
            Height = doc.Height,
            AverageColor = avg,
            Sha256Hash = doc.Sha256Hash ?? string.Empty,
            LastModifiedUtc = doc.LastModifiedUtc,
            FileSizeBytes = doc.FileSizeBytes
        };
    }

    public void Dispose()
    {
        lock (_databaseLock)
        {
            _database?.Dispose();
            _database = null;
            _collection = null;
        }
    }

    private sealed class CacheEntry
    {
        public required ImageFeatureVector Vector { get; set; }

        public required LinkedListNode<string> Node { get; init; }

        public DateTime LastAccessUtc { get; set; }
    }

    private sealed class FeatureDocument
    {
        public string Path { get; set; } = string.Empty;

        public ulong PerceptualHash { get; set; }

        public float[]? Histogram { get; set; }

        public int Width { get; set; }

        public int Height { get; set; }

        public float[]? AverageColor { get; set; }

        public string? Sha256Hash { get; set; }

        public DateTime LastModifiedUtc { get; set; }

        public long FileSizeBytes { get; set; }
    }
}

public sealed record FeatureCacheOptions
{
    public static FeatureCacheOptions Default { get; } = new FeatureCacheOptions();

    public int CacheSizeLimitMb { get; init; } = 256;

    public int MaxInMemoryEntries { get; init; } = 0;

    public string? RootPath { get; init; }
}

public readonly record struct CachedFeatureInfo(string FilePath, string Sha256Hash, DateTime LastModifiedUtc, long FileSizeBytes);

public readonly record struct FeatureCacheMetrics(long Hits, long Misses)
{
    public double HitRate => Hits + Misses == 0 ? 1.0 : (double)Hits / (Hits + Misses);
}

public readonly record struct IndexerProgress(int Processed, int Total)
{
    public double Percentage => Total == 0 ? 0 : (double)Processed / Total;
}

