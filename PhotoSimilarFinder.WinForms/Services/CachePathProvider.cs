using System;
using System.IO;

namespace PhotoSimilarFinder.WinForms.Services;

public sealed class CachePathProvider
{
    private readonly object _sync = new();
    private string _rootPath;

    public CachePathProvider(string? initialRoot = null)
    {
        _rootPath = NormalizeRoot(initialRoot);
        EnsureDirectories();
    }

    public string RootPath
    {
        get
        {
            lock (_sync)
            {
                return _rootPath;
            }
        }
    }

    public string CacheDirectory => Path.Combine(RootPath, "cache");

    public string FeatureDatabasePath => Path.Combine(CacheDirectory, "features.db");

    public string ThumbnailDirectory => Path.Combine(CacheDirectory, "thumbnails");

    public string ArtifactDirectory => Path.Combine(CacheDirectory, "artifacts");

    public string StagingDirectory => Path.Combine(CacheDirectory, "staging");

    public void SetRootPath(string? newRoot)
    {
        var normalized = NormalizeRoot(newRoot);
        lock (_sync)
        {
            if (string.Equals(_rootPath, normalized, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            _rootPath = normalized;
            EnsureDirectories_NoLock();
        }
    }

    public string GetThumbnailPath(string key, int maxEdge)
    {
        var fileName = key + $"_{maxEdge}.png";
        return Path.Combine(ThumbnailDirectory, fileName);
    }

    private void EnsureDirectories()
    {
        lock (_sync)
        {
            EnsureDirectories_NoLock();
        }
    }

    private void EnsureDirectories_NoLock()
    {
        Directory.CreateDirectory(CacheDirectory);
        Directory.CreateDirectory(ThumbnailDirectory);
        Directory.CreateDirectory(ArtifactDirectory);
        Directory.CreateDirectory(StagingDirectory);
    }

    private static string NormalizeRoot(string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "PhotoSimilarFinder");
        }

        return Path.GetFullPath(path);
    }
}

