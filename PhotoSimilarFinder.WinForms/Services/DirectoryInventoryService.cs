using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

namespace PhotoSimilarFinder.WinForms.Services;

public sealed class DirectoryInventoryService
{
    private readonly object _lock = new();
    private readonly Dictionary<string, DirectorySnapshot> _snapshots = new(StringComparer.OrdinalIgnoreCase);
    private bool _enablePdfSupport = true;

    public void SetPdfSupportEnabled(bool enabled)
    {
        lock (_lock)
        {
            if (_enablePdfSupport != enabled)
            {
                _enablePdfSupport = enabled;
                // Invalidate all snapshots to force rebuild with new setting
                _snapshots.Clear();
            }
        }
    }

    public IReadOnlyList<FileEntry> GetFiles(IEnumerable<string> directories, CancellationToken cancellationToken = default)
    {
        var result = new List<FileEntry>();
        foreach (var directory in directories)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (!Directory.Exists(directory))
            {
                continue;
            }

            var snapshot = GetOrCreateSnapshot(directory);
            result.AddRange(snapshot.Files);
        }

        return result;
    }

    public void Invalidate(string directory)
    {
        lock (_lock)
        {
            _snapshots.Remove(directory);
        }
    }

    private DirectorySnapshot GetOrCreateSnapshot(string directory)
    {
        lock (_lock)
        {
            if (_snapshots.TryGetValue(directory, out var snapshot))
            {
                var lastWrite = GetDirectoryLastWrite(directory);
                if (snapshot.DirectoryLastWriteUtc == lastWrite)
                {
                    return snapshot;
                }
            }

            var updated = BuildSnapshot(directory, _enablePdfSupport);
            _snapshots[directory] = updated;
            return updated;
        }
    }

    private static DirectorySnapshot BuildSnapshot(string directory, bool enablePdfSupport)
    {
        var files = new List<FileEntry>();
        foreach (var file in Directory.EnumerateFiles(directory, "*.*", SearchOption.AllDirectories))
        {
            try
            {
                // Filter by supported extensions for performance
                if (!SupportedFileExtensions.IsSupported(file, enablePdfSupport))
                {
                    continue;
                }

                var info = new FileInfo(file);
                files.Add(new FileEntry(file, info.Length, info.LastWriteTimeUtc));
            }
            catch
            {
                // Skip files we cannot access.
            }
        }

        return new DirectorySnapshot(files, GetDirectoryLastWrite(directory), DateTime.UtcNow);
    }

    private static DateTime GetDirectoryLastWrite(string directory)
    {
        try
        {
            return Directory.GetLastWriteTimeUtc(directory);
        }
        catch
        {
            return DateTime.MinValue;
        }
    }

    private sealed record DirectorySnapshot(IReadOnlyList<FileEntry> Files, DateTime DirectoryLastWriteUtc, DateTime ScannedUtc);
}

public sealed record FileEntry(string Path, long FileSizeBytes, DateTime LastModifiedUtc, string? Sha256Hash = null)
{
    public override string ToString() => Path;
}

