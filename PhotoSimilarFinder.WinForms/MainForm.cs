using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using PhotoSimilarFinder.WinForms.Models;
using PhotoSimilarFinder.WinForms.Services;
using PhotoSimilarFinder.WinForms.Utilities;
using PhotoSimilarFinder.WinForms.ViewModels;

namespace PhotoSimilarFinder.WinForms;

public partial class MainForm : Form
{
    private const int ThumbnailSize = 160;

    private readonly BindingList<SimilarityResultViewModel> _results = new();
    private readonly ISettingsService _settingsService;
    private readonly FeatureCacheService _featureCache;
    private readonly FeatureIndexingService _indexingService;
    private readonly DirectoryInventoryService _inventoryService;
    private readonly ISimilaritySearchService _similaritySearchService;
    private readonly ThumbnailCacheService _thumbnailCache;
    private readonly StoragePaths _storagePaths;
    private readonly CacheMaintenanceService _cacheMaintenanceService;
    private readonly ImageFeatureExtractor _featureExtractor;

    private AppSettings _settings = AppSettings.CreateDefault();
    private string? _queryImagePath;
    private Image? _queryImage;
    private Image? _previewImage;
    private CancellationTokenSource? _searchCts;
    private CancellationTokenSource? _indexerCts;
    private readonly Stopwatch _searchStopwatch = new();
    private bool _isSearching;
    private int _lastProgressCount;
    private int _lastProgressTotal;

    public MainForm(
        ISettingsService settingsService,
        FeatureCacheService featureCache,
        FeatureIndexingService indexingService,
        DirectoryInventoryService inventoryService,
        ISimilaritySearchService similaritySearchService,
        ThumbnailCacheService thumbnailCache,
        StoragePaths storagePaths,
        ImageFeatureExtractor featureExtractor)
    {
        _settingsService = settingsService ?? throw new ArgumentNullException(nameof(settingsService));
        _featureCache = featureCache ?? throw new ArgumentNullException(nameof(featureCache));
        _indexingService = indexingService ?? throw new ArgumentNullException(nameof(indexingService));
        _inventoryService = inventoryService ?? throw new ArgumentNullException(nameof(inventoryService));
        _similaritySearchService = similaritySearchService ?? throw new ArgumentNullException(nameof(similaritySearchService));
        _thumbnailCache = thumbnailCache ?? throw new ArgumentNullException(nameof(thumbnailCache));
        _storagePaths = storagePaths ?? throw new ArgumentNullException(nameof(storagePaths));
        _featureExtractor = featureExtractor ?? throw new ArgumentNullException(nameof(featureExtractor));
        _cacheMaintenanceService = new CacheMaintenanceService(_featureCache, _storagePaths);

        InitializeComponent();

        resultsBindingSource.DataSource = _results;
        gridResults.DataError += GridResults_DataError;
        AllowDrop = true;
    }

    private async void MainForm_Load(object? sender, EventArgs e)
    {
        await LoadSettingsAsync();
        UpdateFolderSummary();
        ApplySettingsToServices();
        await RunCacheMaintenanceAsync();
        // Don't automatically start prefetch indexing on startup
        // It will run on-demand when needed (e.g., after adding folders, or when user enables it)
        // StartPrefetchIndexing();
    }

    private async Task LoadSettingsAsync()
    {
        try
        {
            _settings = await _settingsService.LoadAsync();
            if (!_settings.SourceFolders.Any())
            {
                await ShowManageFoldersDialog(initialLaunch: true);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Failed to load settings. Defaults will be used.\n{ex.Message}",
                Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _settings = AppSettings.CreateDefault();
        }
    }

    private async Task SaveSettingsAsync()
    {
        try
        {
            await _settingsService.SaveAsync(_settings);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Failed to save settings.\n{ex.Message}", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void ApplySettingsToServices()
    {
        _featureCache.UpdateOptions(new FeatureCacheOptions
        {
            CacheSizeLimitMb = _settings.CacheSizeLimitMb,
            MaxInMemoryEntries = _settings.MaxInMemoryFeatures,
            RootPath = _settings.CacheRootPath
        });

        metricsLabel.Visible = _settings.ShowPerformanceMetrics;
        if (!metricsLabel.Visible)
        {
            metricsLabel.Text = string.Empty;
        }
    }

    private async Task RunCacheMaintenanceAsync()
    {
        try
        {
            UpdateStatus("Maintaining cache...");
            var report = await _cacheMaintenanceService.RunMaintenanceAsync(_settings.CacheSizeLimitMb).ConfigureAwait(true);
            if (_settings.ShowPerformanceMetrics)
            {
                metricsLabel.Text = $"Cache ready · removed {report.RemovedEntries} · db {report.DatabaseMegabytes:F1} MB";
            }
        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Cache maintenance failed.\n{ex.Message}", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally
        {
            if (!_isSearching)
            {
                UpdateStatus("Ready");
            }
        }
    }

    private async Task RebuildCacheAsync()
    {
        try
        {
            UpdateStatus("Clearing caches... Note: Folder configuration is preserved.");
            await Task.Run(async () =>
            {
                // Clear feature cache (indexes)
                await _featureCache.ClearAllAsync().ConfigureAwait(false);

                // Clear thumbnail cache (memory + disk)
                _thumbnailCache.Clear();
                if (Directory.Exists(_storagePaths.ThumbnailsDirectory))
                {
                    var files = Directory.GetFiles(_storagePaths.ThumbnailsDirectory);
                    foreach (var file in files)
                    {
                        try
                        {
                            File.Delete(file);
                        }
                        catch
                        {
                            // Ignore individual file deletion errors
                        }
                    }
                }

                // Invalidate directory inventory cache to force refresh
                // This does NOT remove folders from settings, only clears the cache
                foreach (var folder in _settings.GetEnabledFolders())
                {
                    _inventoryService.Invalidate(folder);
                }
            }).ConfigureAwait(true);

            UpdateStatus("Cache cleared. Rebuilding indexes in background... (You can search while indexing)");
            
            // Start indexing in background - indexes will be available incrementally
            // The folder list is NOT affected - it's preserved in settings
            StartPrefetchIndexing();
            
            if (_settings.ShowPerformanceMetrics)
            {
                metricsLabel.Text = "Indexes rebuilding in background";
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Failed to rebuild indexes.\n{ex.Message}", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void StartPrefetchIndexing()
    {
        StopPrefetchIndexing();

        if (!_settings.EnablePrefetchIndexing)
        {
            return;
        }

        var folders = _settings.GetEnabledFolders().Where(Directory.Exists).ToList();
        if (folders.Count == 0)
        {
            return;
        }

        _indexerCts = new CancellationTokenSource();
        var token = _indexerCts.Token;
        var progress = new Progress<IndexerProgress>(OnIndexerProgress);

        _ = Task.Run(async () =>
        {
            try
            {
                OnIndexerStatus("Indexing features...");
                await _indexingService.IndexAsync(folders, token, progress).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                // ignore
            }
            finally
            {
                if (!token.IsCancellationRequested && !_isSearching)
                {
                    OnIndexerStatus("Ready");
                }
            }
        }, token);
    }

    private void StopPrefetchIndexing()
    {
        if (_indexerCts == null)
        {
            return;
        }

        _indexerCts.Cancel();
        _indexerCts.Dispose();
        _indexerCts = null;
    }

    private void OnIndexerProgress(IndexerProgress progress)
    {
        if (_isSearching || !_settings.EnablePrefetchIndexing)
        {
            return;
        }

        if (InvokeRequired)
        {
            BeginInvoke(new Action(() => OnIndexerProgress(progress)));
            return;
        }

        UpdateStatus($"Indexing features... {progress.Processed}/{progress.Total}");
    }

    private void OnIndexerStatus(string message)
    {
        if (_isSearching)
        {
            return;
        }

        if (InvokeRequired)
        {
            BeginInvoke(new Action(() => OnIndexerStatus(message)));
            return;
        }

        UpdateStatus(message);
    }

    private async void BtnBrowse_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Filter = "Image Files|*.png;*.jpg;*.jpeg;*.bmp;*.gif;*.tif;*.tiff|PDF Files|*.pdf|All Supported|*.png;*.jpg;*.jpeg;*.bmp;*.gif;*.tif;*.tiff;*.pdf|All Files|*.*",
            Title = "Select Query Image"
        };

        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            await SetQueryImageAsync(dialog.FileName).ConfigureAwait(false);
        }
    }

    private async void BtnClear_Click(object? sender, EventArgs e)
    {
        await SetQueryImageAsync(null).ConfigureAwait(false);
    }

    private async void BtnManageFolders_Click(object? sender, EventArgs e)
    {
        await ShowManageFoldersDialog().ConfigureAwait(false);
    }

    private async Task ShowManageFoldersDialog(bool initialLaunch = false)
    {
        using var dialog = new ManageFoldersForm(
            _settings.SourceFolders,
            _settings.MaxResults,
            _settings.MaxParallelism,
            _settings.EnablePrefetchIndexing,
            _settings.CacheSizeLimitMb,
            _settings.HashFilterTolerance,
            _settings.ColorFilterTolerance,
            _settings.ShowPerformanceMetrics,
            _settings.EnablePrefilter,
            _settings.EnablePdfSupport,
            _featureCache,
            _indexingService,
            _inventoryService,
            _thumbnailCache,
            _storagePaths,
            _featureExtractor);
        var result = dialog.ShowDialog(this);

        if (result == DialogResult.OK)
        {
            _settings.SourceFolders = dialog.ResultFolders.ToList();
            _settings.MaxResults = dialog.ResultMaxResults;
            _settings.MaxParallelism = dialog.ResultMaxParallelism;
            _settings.CacheSizeLimitMb = dialog.ResultCacheLimitMb;
            _settings.HashFilterTolerance = dialog.ResultHashTolerance;
            _settings.ColorFilterTolerance = dialog.ResultColorTolerance;
            _settings.EnablePrefetchIndexing = dialog.ResultPrefetchEnabled;
            _settings.ShowPerformanceMetrics = dialog.ResultShowMetrics;
            _settings.EnablePrefilter = dialog.ResultPrefilterEnabled;
            _settings.EnablePdfSupport = dialog.ResultPdfSupportEnabled;
            await SaveSettingsAsync().ConfigureAwait(false);
            UpdateFolderSummary();
            ApplySettingsToServices();
            
            // Update PDF support in services
            _featureExtractor.SetPdfSupportEnabled(_settings.EnablePdfSupport);
            _thumbnailCache.SetPdfSupportEnabled(_settings.EnablePdfSupport);
            _inventoryService.SetPdfSupportEnabled(_settings.EnablePdfSupport);

            // Rebuild was already handled in the dialog if ResultRebuildCache is true
            if (!dialog.ResultRebuildCache)
            {
                await RunCacheMaintenanceAsync().ConfigureAwait(false);
                // Start indexing for any new or changed folders
                StartPrefetchIndexing();
            }
            else
            {
                // Rebuild was completed in the dialog, but we should still start prefetch
                // for any newly added folders (though rebuild already indexed everything)
                StartPrefetchIndexing();
            }
        }
        else if (initialLaunch && !_settings.SourceFolders.Any())
        {
            Close();
        }
    }

    private async void BtnSearch_Click(object? sender, EventArgs e)
    {
        if (_isSearching)
        {
            CancelSearch();
            return;
        }

        await RunSearchAsync().ConfigureAwait(false);
    }

    private void CancelSearch()
    {
        _searchCts?.Cancel();
    }

    private async Task RunSearchAsync()
    {
        if (string.IsNullOrWhiteSpace(_queryImagePath) || !File.Exists(_queryImagePath))
        {
            MessageBox.Show(this, "Select an image before searching.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var enabledFolders = _settings.GetEnabledFolders().Where(Directory.Exists).ToList();
        if (!enabledFolders.Any())
        {
            MessageBox.Show(this, "Configure at least one valid source folder before searching.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        StopPrefetchIndexing();
        _featureCache.ResetMetrics();
        _searchStopwatch.Restart();
        metricsLabel.Text = string.Empty;

        _isSearching = true;
        ToggleSearchUi(true);
        ClearResults();
        UpdateStatus("Searching...");

        _searchCts = new CancellationTokenSource();
        var options = new SimilaritySearchOptions
        {
            MaxResults = Math.Max(1, _settings.MaxResults),
            MaxDegreeOfParallelism = _settings.MaxParallelism,
            EnablePrefilter = _settings.EnablePrefilter,
            HashFilterTolerance = _settings.HashFilterTolerance,
            ColorFilterTolerance = _settings.ColorFilterTolerance
        };
        var progress = new Progress<SearchProgress>(UpdateProgress);

        try
        {
            await foreach (var result in _similaritySearchService.FindSimilarAsync(
                               _queryImagePath!, enabledFolders, options, progress, _searchCts.Token)
                               .ConfigureAwait(true))
            {
                var viewModel = new SimilarityResultViewModel(result);
                _results.Add(viewModel);
                UpdateResultsCount();
                _ = LoadThumbnailAsync(viewModel, _searchCts.Token);
            }

            UpdateStatus("Search completed");
        }
        catch (OperationCanceledException)
        {
            UpdateStatus("Search cancelled");
        }
        catch (Exception ex)
        {
            UpdateStatus("Search failed");
            MessageBox.Show(this, $"Search failed: {ex.Message}", Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            _searchStopwatch.Stop();
            _searchCts?.Dispose();
            _searchCts = null;
            _isSearching = false;
            ToggleSearchUi(false);
            progressBar.Visible = false;
            progressBar.Style = ProgressBarStyle.Marquee;
            if (_settings.ShowPerformanceMetrics)
            {
                var metrics = _featureCache.GetMetrics();
                metricsLabel.Text = FormatMetrics(metrics, _searchStopwatch.Elapsed.TotalSeconds, _lastProgressCount, _lastProgressTotal);
            }
            StartPrefetchIndexing();
        }
    }

    private async Task LoadThumbnailAsync(SimilarityResultViewModel viewModel, CancellationToken cancellationToken)
    {
        try
        {
            var image = await _thumbnailCache.GetThumbnailAsync(viewModel.Result.FilePath, ThumbnailSize, cancellationToken).ConfigureAwait(false);
            if (cancellationToken.IsCancellationRequested)
            {
                image?.Dispose();
                return;
            }

            if (IsHandleCreated)
            {
                BeginInvoke(new Action(() => viewModel.UpdateThumbnail(image)));
            }
            else
            {
                image?.Dispose();
            }
        }
        catch (OperationCanceledException)
        {
            // Ignore cancellation.
        }
        catch
        {
            // Ignore thumbnail failures per item.
        }
    }

    private void ToggleSearchUi(bool searching)
    {
        btnSearch.Text = searching ? "Cancel" : "Search";
        btnBrowse.Enabled = !searching;
        btnClear.Enabled = !searching;
        btnManageFolders.Enabled = !searching;
        progressBar.Visible = searching;
        progressBar.Style = searching ? ProgressBarStyle.Marquee : ProgressBarStyle.Continuous;
    }

    private void ClearResults()
    {
        foreach (var item in _results)
        {
            item.UpdateThumbnail(null);
        }
        _results.Clear();
        UpdateResultsCount();
        SetPreview(null, null);
    }

    private Task SetQueryImageAsync(string? filePath)
    {
        _queryImagePath = filePath;

        if (_queryImage != null)
        {
            pictureQuery.Image = null;
            _queryImage.Dispose();
            _queryImage = null;
        }

        if (string.IsNullOrWhiteSpace(filePath))
        {
            lblQueryInfo.Text = "No image selected";
            return Task.CompletedTask;
        }

        var image = ImageLoader.LoadImage(filePath);
        if (image == null)
        {
            MessageBox.Show(this, "Unable to load the selected image.", Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            _queryImagePath = null;
            lblQueryInfo.Text = "No image selected";
            return Task.CompletedTask;
        }

        _queryImage = image;
        pictureQuery.Image = _queryImage;
        lblQueryInfo.Text = $"Selected: {Path.GetFileName(filePath)}";
        return Task.CompletedTask;
    }

    private void UpdateStatus(string text)
    {
        statusLabel.Text = text;
    }

    private void UpdateResultsCount()
    {
        resultsCountLabel.Text = $"Results: {_results.Count}";
    }

    private void UpdateProgress(SearchProgress progress)
    {
        if (InvokeRequired)
        {
            BeginInvoke(new Action(() => UpdateProgress(progress)));
            return;
        }

        progressBar.Style = ProgressBarStyle.Continuous;
        progressBar.Visible = true;

        if (progress.TotalCount > 0)
        {
            progressBar.Maximum = progress.TotalCount;
            progressBar.Value = Math.Min(progress.ProcessedCount, progress.TotalCount);
        }
        else
        {
            progressBar.Style = ProgressBarStyle.Marquee;
        }

        _lastProgressCount = progress.ProcessedCount;
        _lastProgressTotal = progress.TotalCount;

        if (_settings.ShowPerformanceMetrics)
        {
            var elapsed = Math.Max(_searchStopwatch.Elapsed.TotalSeconds, 0.001);
            var metrics = _featureCache.GetMetrics();
            metricsLabel.Text = FormatMetrics(metrics, elapsed, progress.ProcessedCount, progress.TotalCount);
        }
    }

    private void GridResults_SelectionChanged(object? sender, EventArgs e)
    {
        var selected = GetSelectedResult();
        if (selected == null)
        {
            SetPreview(null, null);
            return;
        }

        _ = LoadPreviewAsync(selected.Result.FilePath, selected.Result);
    }

    private void GridResults_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0)
        {
            return;
        }

        OpenSelectedImage();
    }

    private void GridResults_MouseDown(object? sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Right)
        {
            return;
        }

        var hit = gridResults.HitTest(e.X, e.Y);
        if (hit.RowIndex >= 0)
        {
            gridResults.ClearSelection();
            gridResults.Rows[hit.RowIndex].Selected = true;
        }
    }

    private async Task LoadPreviewAsync(string? filePath, SimilarityResult? result)
    {
        if (string.IsNullOrWhiteSpace(filePath) || result == null)
        {
            SetPreview(null, null);
            return;
        }

        var image = await Task.Run(() => ImageLoader.LoadImage(filePath));
        if (IsHandleCreated)
        {
            BeginInvoke(new Action(() => SetPreview(image, result)));
        }
        else
        {
            image?.Dispose();
        }
    }

    private void SetPreview(Image? image, SimilarityResult? result)
    {
        if (_previewImage != null)
        {
            picturePreview.Image = null;
            _previewImage.Dispose();
            _previewImage = null;
        }

        _previewImage = image;
        picturePreview.Image = _previewImage;

        if (result == null)
        {
            lblPreviewPath.Text = string.Empty;
            lblPreviewInfo.Text = "Select a result to preview";
            return;
        }

        lblPreviewPath.Text = result.FilePath;
        lblPreviewInfo.Text = $"Score: {result.Score:P1} | {result.Dimensions.Width}×{result.Dimensions.Height} | {FormatBytes(result.FileSizeBytes)}";
    }

    private void OpenImageToolStripMenuItem_Click(object? sender, EventArgs e) => OpenSelectedImage();

    private void RevealInExplorerToolStripMenuItem_Click(object? sender, EventArgs e) => RevealInExplorer();

    private void CopyPathToolStripMenuItem_Click(object? sender, EventArgs e) => CopySelectedPath();

    private void OpenSelectedImage()
    {
        var selected = GetSelectedResult();
        if (selected == null)
        {
            return;
        }

        TryShellExecute(selected.Result.FilePath);
    }

    private void RevealInExplorer()
    {
        var selected = GetSelectedResult();
        if (selected == null)
        {
            return;
        }

        var args = $"/select,\"{selected.Result.FilePath}\"";
        TryShellExecute("explorer.exe", args);
    }

    private void CopySelectedPath()
    {
        var selected = GetSelectedResult();
        if (selected == null)
        {
            return;
        }

        try
        {
            Clipboard.SetText(selected.Result.FilePath);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Failed to copy path: {ex.Message}", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void GridResults_DataError(object? sender, DataGridViewDataErrorEventArgs e)
    {
        e.Cancel = true;
        e.ThrowException = false;
    }

    private void PictureQuery_DragEnter(object? sender, DragEventArgs e)
    {
        if (e.Data?.GetDataPresent(DataFormats.FileDrop) == true)
        {
            e.Effect = DragDropEffects.Copy;
        }
    }

    private async void PictureQuery_DragDrop(object? sender, DragEventArgs e)
    {
        if (e.Data?.GetData(DataFormats.FileDrop) is string[] files && files.Length > 0)
        {
            await SetQueryImageAsync(files[0]).ConfigureAwait(false);
        }
    }

    private SimilarityResultViewModel? GetSelectedResult()
    {
        if (resultsBindingSource.Current is SimilarityResultViewModel current)
        {
            return current;
        }

        return gridResults.CurrentRow?.DataBoundItem as SimilarityResultViewModel;
    }

    private void UpdateFolderSummary()
    {
        var enabled = _settings.GetEnabledFolders().Count();
        var total = _settings.SourceFolders.Count;
        lblFoldersInfo.Text = total == 0
            ? "No folders configured"
            : $"Source folders: {enabled}/{total} · Max results {_settings.MaxResults} · Workers {(_settings.MaxParallelism <= 0 ? "Auto" : _settings.MaxParallelism)} · Cache {_settings.CacheSizeLimitMb} MB · Prefetch {(_settings.EnablePrefetchIndexing ? "On" : "Off")}";
    }

    private static string FormatBytes(long bytes)
    {
        string[] suffixes = { "B", "KB", "MB", "GB", "TB" };
        double value = bytes;
        int index = 0;
        while (value >= 1024 && index < suffixes.Length - 1)
        {
            value /= 1024;
            index++;
        }

        return $"{value:0.##} {suffixes[index]}";
    }

    private string FormatMetrics(FeatureCacheMetrics metrics, double elapsedSeconds, int processed, int total)
    {
        if (!_settings.ShowPerformanceMetrics)
        {
            return string.Empty;
        }

        var safeElapsed = Math.Max(elapsedSeconds, 0.001);
        var perSecond = processed > 0 ? processed / safeElapsed : 0.0;
        var totalDisplay = total > 0 ? total.ToString() : "?";
        return $"Processed {processed}/{totalDisplay} · {perSecond:F1}/s · Cache hit {metrics.HitRate:P0}";
    }

    private void TryShellExecute(string path, string? arguments = null)
    {
        try
        {
            ProcessStartInfo info = string.IsNullOrEmpty(arguments)
                ? new ProcessStartInfo(path) { UseShellExecute = true }
                : new ProcessStartInfo(path, arguments) { UseShellExecute = true };

            Process.Start(info);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Unable to open file. {ex.Message}", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        CancelSearch();
        StopPrefetchIndexing();
        _searchStopwatch.Stop();
        gridResults.DataSource = null;
        resultsBindingSource.DataSource = null;
        base.OnFormClosing(e);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        CancelSearch();
        StopPrefetchIndexing();
        base.OnFormClosed(e);
        _thumbnailCache.Clear();
        _queryImage?.Dispose();
        _previewImage?.Dispose();
    }
}

