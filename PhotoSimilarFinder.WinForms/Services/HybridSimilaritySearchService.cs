using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Threading;
using System.Threading.Tasks;
using PhotoSimilarFinder.WinForms.Features;
using PhotoSimilarFinder.WinForms.Models;

namespace PhotoSimilarFinder.WinForms.Services;

public sealed class HybridSimilaritySearchService : ISimilaritySearchService
{
    private readonly FeatureCacheService _cacheService;
    private readonly ImageFeatureExtractor _featureExtractor;
    private readonly DirectoryInventoryService _inventoryService;

    private static readonly string[] SupportedExtensions =
    {
        ".jpg", ".jpeg", ".png", ".bmp", ".gif", ".tif", ".tiff"
    };

    public HybridSimilaritySearchService(
        FeatureCacheService cacheService,
        ImageFeatureExtractor featureExtractor,
        DirectoryInventoryService inventoryService)
    {
        _cacheService = cacheService;
        _featureExtractor = featureExtractor;
        _inventoryService = inventoryService;
    }

    public async IAsyncEnumerable<SimilarityResult> FindSimilarAsync(
        string queryImagePath,
        IEnumerable<string> sourceFolders,
        SimilaritySearchOptions options,
        IProgress<SearchProgress>? progress = null,
        [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(queryImagePath))
        {
            throw new ArgumentException("Query image path cannot be empty", nameof(queryImagePath));
        }

        if (!File.Exists(queryImagePath))
        {
            throw new FileNotFoundException("Query image was not found", queryImagePath);
        }

        var folders = sourceFolders?.Where(Directory.Exists).Distinct(StringComparer.OrdinalIgnoreCase).ToList()
                      ?? new List<string>();

        if (folders.Count == 0)
        {
            yield break;
        }

        var queryVector = await _featureExtractor.ExtractAsync(queryImagePath, cancellationToken).ConfigureAwait(false);
        if (queryVector == null)
        {
            yield break;
        }

        var fileEntries = _inventoryService.GetFiles(folders, cancellationToken)
            .Where(entry => IsSupportedImage(entry.Path))
            .ToList();

        var totalCount = fileEntries.Count;

        if (totalCount == 0)
        {
            yield break;
        }

        var processed = 0;
        var maxQueueSize = Math.Max(Math.Max(options.MaxResults, 1), 64);
        var topBuffer = new TopBuffer(maxQueueSize);

        var degree = options.MaxDegreeOfParallelism > 0
            ? options.MaxDegreeOfParallelism
            : Environment.ProcessorCount;

        var parallelOptions = new ParallelOptions
        {
            MaxDegreeOfParallelism = Math.Max(1, degree),
            CancellationToken = cancellationToken
        };

        await Parallel.ForEachAsync(fileEntries, parallelOptions, async (entry, ct) =>
        {
            var vector = await _cacheService.GetOrCreateAsync(entry.Path, _featureExtractor, ct, entry).ConfigureAwait(false);

            if (vector != null)
            {
                if (options.EnablePrefilter && !PassesPrefilter(queryVector, vector, options))
                {
                    Interlocked.Increment(ref processed);
                    progress?.Report(new SearchProgress(processed, totalCount));
                    return;
                }

                var score = ComputeSimilarity(queryVector, vector);

                if (!options.MinimumScore.HasValue || score >= options.MinimumScore.Value)
                {
                    topBuffer.TryAdd(new ScoredResult
                    {
                        Score = score,
                        FilePath = entry.Path,
                        Vector = vector
                    });
                }
            }

            var current = Interlocked.Increment(ref processed);
            progress?.Report(new SearchProgress(current, totalCount));
        }).ConfigureAwait(false);

        foreach (var result in topBuffer
                     .DrainDescending()
                     .Take(Math.Max(1, options.MaxResults)))
        {
            var info = new FileInfo(result.FilePath);
            yield return new SimilarityResult
            {
                FilePath = result.FilePath,
                Score = result.Score,
                Dimensions = new Size(result.Vector.Width, result.Vector.Height),
                FileSizeBytes = info.Exists ? info.Length : result.Vector.FileSizeBytes,
                LastModifiedUtc = info.Exists ? info.LastWriteTimeUtc : result.Vector.LastModifiedUtc
            };
        }
    }

    private static bool IsSupportedImage(string filePath)
    {
        var extension = Path.GetExtension(filePath);
        return !string.IsNullOrWhiteSpace(extension) && SupportedExtensions.Contains(extension, StringComparer.OrdinalIgnoreCase);
    }

    private static bool PassesPrefilter(ImageFeatureVector query, ImageFeatureVector candidate, SimilaritySearchOptions options)
    {
        if (!options.EnablePrefilter)
        {
            return true;
        }

        if (options.HashFilterTolerance > 0)
        {
            var distance = HammingDistance(query.PerceptualHash, candidate.PerceptualHash);
            if (distance > options.HashFilterTolerance)
            {
                return false;
            }
        }

        if (options.ColorFilterTolerance > 0)
        {
            var distance = Vector3.Distance(query.AverageColor, candidate.AverageColor);
            if (distance > options.ColorFilterTolerance)
            {
                return false;
            }
        }

        return true;
    }

    private static double ComputeSimilarity(ImageFeatureVector query, ImageFeatureVector candidate)
    {
        var hamming = HammingDistance(query.PerceptualHash, candidate.PerceptualHash) / 64.0;
        var hashScore = 1.0 - hamming;

        var colorScore = CosineSimilaritySimd(query.Histogram, candidate.Histogram);

        const double hashWeight = 0.6;
        const double colorWeight = 0.4;

        var combined = hashWeight * hashScore + colorWeight * colorScore;
        return Math.Clamp(combined, 0, 1);
    }

    private static double CosineSimilaritySimd(float[] a, float[] b)
    {
        if (a.Length != b.Length || a.Length == 0)
        {
            return 0;
        }

        var length = a.Length;
        var vectorSize = Vector<float>.Count;

        var dotVector = Vector<float>.Zero;
        var normAVector = Vector<float>.Zero;
        var normBVector = Vector<float>.Zero;

        var i = 0;
        for (; i <= length - vectorSize; i += vectorSize)
        {
            var va = new Vector<float>(a, i);
            var vb = new Vector<float>(b, i);
            dotVector += va * vb;
            normAVector += va * va;
            normBVector += vb * vb;
        }

        var dot = Vector.Sum(dotVector);
        var normA = Vector.Sum(normAVector);
        var normB = Vector.Sum(normBVector);

        for (; i < length; i++)
        {
            dot += a[i] * b[i];
            normA += a[i] * a[i];
            normB += b[i] * b[i];
        }

        if (normA <= 0 || normB <= 0)
        {
            return 0;
        }

        return dot / (Math.Sqrt(normA) * Math.Sqrt(normB));
    }

    private static int HammingDistance(ulong x, ulong y)
    {
        var value = x ^ y;
        var count = 0;
        while (value != 0)
        {
            value &= value - 1;
            count++;
        }
        return count;
    }

    private sealed class ScoredResult
    {
        public required string FilePath { get; init; }

        public required ImageFeatureVector Vector { get; init; }

        public required double Score { get; init; }
    }

    private sealed class TopBuffer
    {
        private readonly object _sync = new();
        private readonly PriorityQueue<ScoredResult, double> _queue = new();
        private readonly int _capacity;

        public TopBuffer(int capacity)
        {
            _capacity = capacity;
        }

        public void TryAdd(ScoredResult result)
        {
            lock (_sync)
            {
                if (_queue.Count < _capacity)
                {
                    _queue.Enqueue(result, result.Score);
                    return;
                }

                if (_queue.TryPeek(out _, out var minScore) && result.Score > minScore)
                {
                    _queue.Dequeue();
                    _queue.Enqueue(result, result.Score);
                }
            }
        }

        public IReadOnlyList<ScoredResult> DrainDescending()
        {
            var list = new List<ScoredResult>(_queue.Count);
            while (_queue.TryDequeue(out var element, out _))
            {
                list.Add(element);
            }

            list.Sort(static (a, b) => b.Score.CompareTo(a.Score));
            return list;
        }
    }
}

