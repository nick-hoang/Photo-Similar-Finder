using System;
using System.IO;

namespace PhotoSimilarFinder.WinForms.Services;

public sealed class StoragePaths
{
    private readonly object _sync = new();
    private string _root;

    public StoragePaths(string? rootOverride = null)
    {
        _root = ResolveRoot(rootOverride);
        EnsureDirectories();
    }

    public string Root
    {
        get
        {
            lock (_sync)
            {
                return _root;
            }
        }
    }

    public string DataDirectory => Path.Combine(Root, "data");

    public string DatabasePath => Path.Combine(DataDirectory, "features.db");

    public string ThumbnailsDirectory => Path.Combine(Root, "thumbnails");

    public string LogsDirectory => Path.Combine(Root, "logs");

    public bool UpdateRoot(string? newRoot)
    {
        var resolved = ResolveRoot(newRoot);
        lock (_sync)
        {
            if (string.Equals(_root, resolved, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            _root = resolved;
            EnsureDirectories();
            return true;
        }
    }

    public long GetDatabaseSize()
    {
        var path = DatabasePath;
        return File.Exists(path) ? new FileInfo(path).Length : 0;
    }

    private static string ResolveRoot(string? candidate)
    {
        if (!string.IsNullOrWhiteSpace(candidate))
        {
            return Path.GetFullPath(Environment.ExpandEnvironmentVariables(candidate));
        }

        // Use application folder instead of AppData
        var appFolder = AppDomain.CurrentDomain.BaseDirectory;
        var defaultRoot = Path.Combine(appFolder, "data");
        return defaultRoot;
    }

    private void EnsureDirectories()
    {
        Directory.CreateDirectory(DataDirectory);
        Directory.CreateDirectory(ThumbnailsDirectory);
        Directory.CreateDirectory(LogsDirectory);
    }
}

