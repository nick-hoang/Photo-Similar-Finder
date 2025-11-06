using PhotoSimilarFinder.WinForms.Services;

namespace PhotoSimilarFinder.WinForms;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        var settingsService = new SettingsService();
        var settings = settingsService.LoadAsync().GetAwaiter().GetResult() ?? Models.AppSettings.CreateDefault();
        var storagePaths = new StoragePaths(settings.CacheRootPath);
        
        using var thumbnailCache = new ThumbnailCacheService(storagePaths, enableDiskCache: true);
        var featureCache = new FeatureCacheService(storagePaths);
        var featureExtractor = new ImageFeatureExtractor(thumbnailCache, settings.FeatureExtractionThumbnailSize);
        var directoryInventory = new DirectoryInventoryService();
        var similarityService = new HybridSimilaritySearchService(featureCache, featureExtractor, directoryInventory);
        var indexingService = new FeatureIndexingService(featureCache, featureExtractor, directoryInventory);

        Application.Run(new MainForm(settingsService, featureCache, indexingService, directoryInventory, similarityService, thumbnailCache, storagePaths));
    }
}