using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace PhotoSimilarFinder.WinForms.Services;

public sealed class CacheMaintenanceService
{
    private readonly FeatureCacheService _cacheService;
    private readonly StoragePaths _paths;

    public CacheMaintenanceService(FeatureCacheService cacheService, StoragePaths paths)
    {
        _cacheService = cacheService ?? throw new ArgumentNullException(nameof(cacheService));
        _paths = paths ?? throw new ArgumentNullException(nameof(paths));
    }

    public async Task<CacheMaintenanceReport> RunMaintenanceAsync(int cacheSizeLimitMb, CancellationToken cancellationToken = default)
    {
        var entries = await _cacheService.ListEntriesAsync(cancellationToken).ConfigureAwait(false);
        var missing = entries.Where(entry => !File.Exists(entry.FilePath)).Select(entry => entry.FilePath).ToList();

        if (missing.Count > 0)
        {
            await _cacheService.RemoveAsync(missing, cancellationToken).ConfigureAwait(false);
        }

        var removed = missing.Count;

        var limitBytes = cacheSizeLimitMb > 0
            ? (long)cacheSizeLimitMb * 1024 * 1024
            : long.MaxValue;

        var databaseBytes = _paths.GetDatabaseSize();
        var shrunk = false;

        if (databaseBytes > limitBytes)
        {
            await _cacheService.ShrinkAsync(cancellationToken).ConfigureAwait(false);
            databaseBytes = _paths.GetDatabaseSize();
            shrunk = true;
        }

        return new CacheMaintenanceReport(removed, shrunk, databaseBytes, limitBytes);
    }
}

public readonly record struct CacheMaintenanceReport(int RemovedEntries, bool ShrunkDatabase, long DatabaseBytes, long LimitBytes)
{
    public double DatabaseMegabytes => DatabaseBytes / (1024.0 * 1024.0);

    public double LimitMegabytes => LimitBytes == long.MaxValue ? double.PositiveInfinity : LimitBytes / (1024.0 * 1024.0);
}

