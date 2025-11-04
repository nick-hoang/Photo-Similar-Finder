using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using PhotoSimilarFinder.WinForms.Models;

namespace PhotoSimilarFinder.WinForms.Services;

public class MockSimilaritySearchService : ISimilaritySearchService
{
    private static readonly string[] SupportedExtensions =
    {
        ".jpg", ".jpeg", ".png", ".bmp", ".gif", ".tif", ".tiff"
    };

    private readonly Random _random = new();

    public IAsyncEnumerable<SimilarityResult> FindSimilarAsync(
        string queryImagePath,
        IEnumerable<string> sourceFolders,
        SimilaritySearchOptions options,
        IProgress<SearchProgress>? progress = null,
        CancellationToken cancellationToken = default)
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
            return EmptyAsyncEnumerable();
        }

        var channel = Channel.CreateUnbounded<SimilarityResult>();

        _ = Task.Run(async () =>
        {
            try
            {
                var files = EnumerateImageFiles(folders);
                var totalCount = files.Count;
                var processed = 0;
                var written = 0;

                foreach (var file in files)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    processed++;

                    var score = Math.Round(0.5 + _random.NextDouble() * 0.5, 4);
                    if (options.MinimumScore.HasValue && score < options.MinimumScore.Value)
                    {
                        progress?.Report(new SearchProgress(processed, totalCount));
                        continue;
                    }

                    SimilarityResult? result = null;

                    try
                    {
                        result = await CreateResultAsync(file, score, cancellationToken).ConfigureAwait(false);
                    }
                    catch
                    {
                        // Skip files that cannot be processed; continue loop.
                    }

                    if (result != null)
                    {
                        await channel.Writer.WriteAsync(result, cancellationToken).ConfigureAwait(false);
                        written++;
                    }

                    progress?.Report(new SearchProgress(processed, totalCount));

                    if (written >= options.MaxResults)
                    {
                        break;
                    }
                }
            }
            catch (OperationCanceledException)
            {
                channel.Writer.TryComplete();
                return;
            }
            catch (Exception ex)
            {
                channel.Writer.TryComplete(ex);
                return;
            }

            channel.Writer.TryComplete();
        }, cancellationToken);

        return ReadAllAsync(channel.Reader, options.MaxResults, cancellationToken);
    }

    private static async IAsyncEnumerable<SimilarityResult> ReadAllAsync(
        ChannelReader<SimilarityResult> reader,
        int maxResults,
        [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var yielded = 0;
        while (await reader.WaitToReadAsync(cancellationToken).ConfigureAwait(false))
        {
            while (reader.TryRead(out var result))
            {
                yield return result;
                yielded++;

                if (yielded >= maxResults)
                {
                    yield break;
                }
            }
        }
    }

    private static List<string> EnumerateImageFiles(IEnumerable<string> folders)
    {
        var results = new List<string>();

        foreach (var folder in folders)
        {
            try
            {
                var files = Directory.EnumerateFiles(folder, "*.*", SearchOption.AllDirectories)
                    .Where(IsSupportedImage);
                results.AddRange(files);
            }
            catch
            {
                // Ignore folders we cannot enumerate.
            }
        }

        return results;
    }

    private static async Task<SimilarityResult> CreateResultAsync(string file, double score, CancellationToken cancellationToken)
    {
        // Simulate heavier work.
        await Task.Delay(TimeSpan.FromMilliseconds(40), cancellationToken).ConfigureAwait(false);

        using var stream = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.Read);
        using var image = Image.FromStream(stream, useEmbeddedColorManagement: false, validateImageData: false);

        var info = new FileInfo(file);
        return new SimilarityResult
        {
            FilePath = file,
            Score = score,
            Dimensions = new Size(image.Width, image.Height),
            FileSizeBytes = info.Length,
            LastModifiedUtc = info.LastWriteTimeUtc
        };
    }

    private static bool IsSupportedImage(string filePath)
    {
        var extension = Path.GetExtension(filePath);
        return !string.IsNullOrWhiteSpace(extension) && SupportedExtensions.Contains(extension, StringComparer.OrdinalIgnoreCase);
    }

    private static async IAsyncEnumerable<SimilarityResult> EmptyAsyncEnumerable()
    {
        await Task.CompletedTask;
        yield break;
    }
}

