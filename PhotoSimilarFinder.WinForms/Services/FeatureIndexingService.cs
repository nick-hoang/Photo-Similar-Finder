using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace PhotoSimilarFinder.WinForms.Services;

public sealed class FeatureIndexingService
{
    private readonly FeatureCacheService _cacheService;
    private readonly ImageFeatureExtractor _extractor;
    private readonly DirectoryInventoryService _inventoryService;

    public FeatureIndexingService(
        FeatureCacheService cacheService,
        ImageFeatureExtractor extractor,
        DirectoryInventoryService inventoryService)
    {
        _cacheService = cacheService;
        _extractor = extractor;
        _inventoryService = inventoryService;
    }

    public async Task IndexAsync(
        IEnumerable<string> directories,
        CancellationToken cancellationToken = default,
        IProgress<IndexerProgress>? progress = null)
    {
        var files = _inventoryService.GetFiles(directories, cancellationToken);
        await _cacheService.PrefetchAsync(files, _extractor, cancellationToken, progress).ConfigureAwait(false);
    }
}

