using System.Collections.Generic;
using System.Linq;

namespace PhotoSimilarFinder.WinForms.Models;

public class AppSettings
{
    public List<FolderEntry> SourceFolders { get; set; } = new();

    /// <summary>
    /// Maximum number of results to return from a similarity search.
    /// </summary>
    public int MaxResults { get; set; } = 50;

    /// <summary>
    /// Maximum number of worker threads for similarity scoring (0 = auto).
    /// </summary>
    public int MaxParallelism { get; set; } = 0;

    /// <summary>
    /// Enables background prefetch indexer for feature computation.
    /// </summary>
    public bool EnablePrefetchIndexing { get; set; } = true;

    /// <summary>
    /// Override path for cache storage root (null uses default AppData location).
    /// </summary>
    public string? CacheRootPath { get; set; }

    /// <summary>
    /// Enables pre-filter checks during similarity scoring.
    /// </summary>
    public bool EnablePrefilter { get; set; } = true;

    /// <summary>
    /// Maximum size of the in-memory feature cache (in megabytes).
    /// </summary>
    public int CacheSizeLimitMb { get; set; } = 256;

    /// <summary>
    /// Tolerance for perceptual hash difference used in fast filtering (0-64).
    /// </summary>
    public int HashFilterTolerance { get; set; } = 12;

    /// <summary>
    /// Tolerance for average colour distance (0-1 range) used in fast filtering.
    /// </summary>
    public double ColorFilterTolerance { get; set; } = 0.25;

    /// <summary>
    /// Enables display of performance metrics (files/sec, cache hits).
    /// </summary>
    public bool ShowPerformanceMetrics { get; set; } = true;

    /// <summary>
    /// Maximum number of feature vectors to retain in memory (0 = auto based on cache size limit).
    /// </summary>
    public int MaxInMemoryFeatures { get; set; } = 0;

    /// <summary>
    /// Maximum edge size (in pixels) for thumbnails used in feature extraction (default: 512).
    /// </summary>
    public int FeatureExtractionThumbnailSize { get; set; } = 512;

    /// <summary>
    /// Enables PDF file support (extracts images from first page of PDF files).
    /// </summary>
    public bool EnablePdfSupport { get; set; } = true;

    public static AppSettings CreateDefault() => new();

    public IEnumerable<string> GetEnabledFolders()
        => SourceFolders.Where(folder => folder.IsEnabled).Select(folder => folder.Path);
}

