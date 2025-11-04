using PhotoSimilarFinder.WinForms.Models;

namespace PhotoSimilarFinder.WinForms.Services;

public interface IConfigurableSimilarityService
{
    void ApplySettings(AppSettings settings);
}

