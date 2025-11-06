using System;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using PhotoSimilarFinder.WinForms.Models;

namespace PhotoSimilarFinder.WinForms.Services;

public class SettingsService : ISettingsService
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true,
        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    };

    private readonly string _configDirectory;
    private readonly string _configPath;

    public SettingsService()
    {
        // Use application folder instead of AppData
        var appFolder = AppDomain.CurrentDomain.BaseDirectory;
        _configDirectory = appFolder;
        _configPath = Path.Combine(_configDirectory, "config.json");
    }

    public async Task<AppSettings> LoadAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            if (!File.Exists(_configPath))
            {
                return AppSettings.CreateDefault();
            }

            await using var stream = File.OpenRead(_configPath);
            var settings = await JsonSerializer.DeserializeAsync<AppSettings>(stream, SerializerOptions, cancellationToken)
                           ?? AppSettings.CreateDefault();
            return settings;
        }
        catch (Exception)
        {
            // If config is corrupted, fallback to defaults but keep file for troubleshooting.
            return AppSettings.CreateDefault();
        }
    }

    public async Task SaveAsync(AppSettings settings, CancellationToken cancellationToken = default)
    {
        if (settings == null)
        {
            throw new ArgumentNullException(nameof(settings));
        }

        Directory.CreateDirectory(_configDirectory);
        var tempPath = _configPath + ".tmp";

        await using (var stream = new FileStream(tempPath, FileMode.Create, FileAccess.Write, FileShare.None))
        {
            await JsonSerializer.SerializeAsync(stream, settings, SerializerOptions, cancellationToken);
        }

        File.Copy(tempPath, _configPath, overwrite: true);
        File.Delete(tempPath);
    }
}

