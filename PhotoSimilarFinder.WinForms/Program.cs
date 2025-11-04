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
        var featureCache = new FeatureCacheService();
        var featureExtractor = new ImageFeatureExtractor();
        var similarityService = new HybridSimilaritySearchService(featureCache, featureExtractor);

        Application.Run(new MainForm(settingsService, similarityService, thumbnailCache));
    }
}