using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using PhotoSimilarFinder.WinForms.Features;

namespace PhotoSimilarFinder.WinForms.Services;

public sealed class FeatureCacheService
{
    private readonly ConcurrentDictionary<string, CacheEntry> _cache = new(StringComparer.OrdinalIgnoreCase);
    private readonly string _cachePath;
    private readonly SemaphoreSlim _saveLock = new(1, 1);
    private bool _isLoaded;

    public FeatureCacheService()
    {
        var root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "PhotoSimilarFinder", "cache");
        Directory.CreateDirectory(root);
        _cachePath = Path.Combine(root, "features.json");
    }

    public async Task LoadAsync(CancellationToken cancellationToken = default)
    {
        if (_isLoaded)
        {
            return;
        }

        if (!File.Exists(_cachePath))
        {
            _isLoaded = true;
            return;
        }

        try
        {
            await using var stream = new FileStream(_cachePath, FileMode.Open, FileAccess.Read, FileShare.Read);
            var document = await JsonSerializer.DeserializeAsync<CacheFile>(stream, cancellationToken: cancellationToken).ConfigureAwait(false);
            if (document?.Entries == null)
            {
                return;
            }

            foreach (var entry in document.Entries)
            {
                if (entry.Path == null || entry.Histogram == null)
                {
                    continue;
                }

                _cache[entry.Path] = new CacheEntry
                {
                    Vector = new ImageFeatureVector
                    {
                        PerceptualHash = entry.PerceptualHash,
                        Histogram = entry.Histogram,
                        Width = entry.Width,
                        Height = entry.Height,
                        LastModifiedUtc = entry.LastModifiedUtc,
                        FileSizeBytes = entry.FileSizeBytes
                    },
                    LastAccessUtc = DateTime.UtcNow
                };
            }
        }
        catch
        {
            // Ignore corrupted cache.
        }
        finally
        {
            _isLoaded = true;
        }
    }

    public async Task<ImageFeatureVector?> GetOrCreateAsync(
        string filePath,
        ImageFeatureExtractor extractor,
        CancellationToken cancellationToken = default)
    {
        var lastWrite = File.GetLastWriteTimeUtc(filePath);

        if (_cache.TryGetValue(filePath, out var entry) && entry.Vector.LastModifiedUtc == lastWrite)
        {
            entry.LastAccessUtc = DateTime.UtcNow;
            return entry.Vector;
        }

        var vector = await extractor.ExtractAsync(filePath, cancellationToken).ConfigureAwait(false);
        if (vector == null)
        {
            return null;
        }

        _cache[filePath] = new CacheEntry { Vector = vector, LastAccessUtc = DateTime.UtcNow };
        return vector;
    }

    public async Task SaveAsync(CancellationToken cancellationToken = default)
    {
        await _saveLock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            var entries = new List<CacheRecord>(_cache.Count);
            foreach (var pair in _cache)
            {
                entries.Add(new CacheRecord
                {
                    Path = pair.Key,
                    PerceptualHash = pair.Value.Vector.PerceptualHash,
                    Histogram = pair.Value.Vector.Histogram,
                    Width = pair.Value.Vector.Width,
                    Height = pair.Value.Vector.Height,
                    LastModifiedUtc = pair.Value.Vector.LastModifiedUtc,
                    FileSizeBytes = pair.Value.Vector.FileSizeBytes
                });
            }

            var doc = new CacheFile { Entries = entries };
            await using var stream = new FileStream(_cachePath, FileMode.Create, FileAccess.Write, FileShare.None);
            await JsonSerializer.SerializeAsync(stream, doc, new JsonSerializerOptions
            {
                WriteIndented = false
            }, cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            _saveLock.Release();
        }
    }

    private sealed record CacheEntry
    {
        public required ImageFeatureVector Vector { get; init; }

        public DateTime LastAccessUtc { get; set; }
    }

    private sealed class CacheFile
    {
        public List<CacheRecord>? Entries { get; set; }
    }

    private sealed class CacheRecord
    {
        public string? Path { get; set; }

        public ulong PerceptualHash { get; set; }

        public float[]? Histogram { get; set; }

        public int Width { get; set; }

        public int Height { get; set; }

        public DateTime LastModifiedUtc { get; set; }

        public long FileSizeBytes { get; set; }
    }
}

