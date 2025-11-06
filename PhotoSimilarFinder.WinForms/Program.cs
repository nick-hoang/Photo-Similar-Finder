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

        using var thumbnailCache = new ThumbnailCacheService();
        var settingsService = new SettingsService();
        var storagePaths = new StoragePaths();
        var featureCache = new FeatureCacheService(storagePaths);
        var featureExtractor = new ImageFeatureExtractor();
        var directoryInventory = new DirectoryInventoryService();
        var similarityService = new HybridSimilaritySearchService(featureCache, featureExtractor, directoryInventory);
        var indexingService = new FeatureIndexingService(featureCache, featureExtractor, directoryInventory);

        Application.Run(new MainForm(settingsService, featureCache, indexingService, directoryInventory, similarityService, thumbnailCache, storagePaths));
    }
}