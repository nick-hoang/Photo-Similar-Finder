using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using PhotoSimilarFinder.WinForms.Models;
using PhotoSimilarFinder.WinForms.Services;

namespace PhotoSimilarFinder.WinForms;

public partial class ManageFoldersForm : Form
{
    private readonly BindingList<FolderEntry> _folders;
    private readonly FeatureCacheService _featureCache;
    private readonly FeatureIndexingService _indexingService;
    private readonly DirectoryInventoryService _inventoryService;
    private readonly ThumbnailCacheService _thumbnailCache;
    private readonly StoragePaths _storagePaths;
    private readonly ImageFeatureExtractor _featureExtractor;
    private bool _suppressCheckedEvents;
    private CancellationTokenSource? _rebuildCts;

    public ManageFoldersForm(
        IEnumerable<FolderEntry>? folders,
        int maxResults,
        int maxParallelism,
        bool enablePrefetch,
        int cacheLimitMb,
        int hashTolerance,
        double colorTolerance,
        bool showMetrics,
        bool enablePrefilter,
        bool enablePdfSupport,
        FeatureCacheService? featureCache = null,
        FeatureIndexingService? indexingService = null,
        DirectoryInventoryService? inventoryService = null,
        ThumbnailCacheService? thumbnailCache = null,
        StoragePaths? storagePaths = null,
        ImageFeatureExtractor? featureExtractor = null)
    {
        InitializeComponent();

        _featureCache = featureCache ?? throw new ArgumentNullException(nameof(featureCache));
        _indexingService = indexingService ?? throw new ArgumentNullException(nameof(indexingService));
        _inventoryService = inventoryService ?? throw new ArgumentNullException(nameof(inventoryService));
        _thumbnailCache = thumbnailCache ?? throw new ArgumentNullException(nameof(thumbnailCache));
        _storagePaths = storagePaths ?? throw new ArgumentNullException(nameof(storagePaths));
        _featureExtractor = featureExtractor ?? throw new ArgumentNullException(nameof(featureExtractor));

        _folders = new BindingList<FolderEntry>(folders?.Select(f => new FolderEntry
        {
            Path = f.Path,
            IsEnabled = f.IsEnabled
        }).ToList() ?? new List<FolderEntry>());

        numericMaxResults.Value = ClampMaxResults(maxResults);
        numericParallelism.Value = ClampParallelism(maxParallelism);
        numericCacheLimit.Value = ClampCacheLimit(cacheLimitMb);
        numericHashTolerance.Value = ClampHashTolerance(hashTolerance);
        numericColorTolerance.Value = ClampColorTolerance(colorTolerance);
        chkPrefetch.Checked = enablePrefetch;
        chkPrefilter.Checked = enablePrefilter;
        chkShowMetrics.Checked = showMetrics;
        chkPdfSupport.Checked = enablePdfSupport;
        
        // Initialize progress UI
        progressBar.Visible = false;
        lblRebuildStatus.Visible = false;
        
        RefreshListView();
    }

    public IReadOnlyList<FolderEntry> ResultFolders { get; private set; } = Array.Empty<FolderEntry>();

    public int ResultMaxResults { get; private set; }
        = 50;

    public int ResultMaxParallelism { get; private set; }
        = 0;

    public int ResultCacheLimitMb { get; private set; }
        = 256;

    public int ResultHashTolerance { get; private set; }
        = 12;

    public double ResultColorTolerance { get; private set; }
        = 0.25;

    public bool ResultPrefetchEnabled { get; private set; }
        = true;

    public bool ResultShowMetrics { get; private set; }
        = true;

    public bool ResultPrefilterEnabled { get; private set; }
        = true;

    public bool ResultPdfSupportEnabled { get; private set; }
        = false;

    public bool ResultRebuildCache { get; private set; }

    private decimal ClampMaxResults(int value)
    {
        if (value < numericMaxResults.Minimum)
        {
            return numericMaxResults.Minimum;
        }

        if (value > numericMaxResults.Maximum)
        {
            return numericMaxResults.Maximum;
        }

        return value;
    }

    private decimal ClampParallelism(int value)
    {
        if (value < numericParallelism.Minimum)
        {
            return numericParallelism.Minimum;
        }

        if (value > numericParallelism.Maximum)
        {
            return numericParallelism.Maximum;
        }

        return value;
    }

    private decimal ClampCacheLimit(int value)
    {
        if (value < numericCacheLimit.Minimum)
        {
            return numericCacheLimit.Minimum;
        }

        if (value > numericCacheLimit.Maximum)
        {
            return numericCacheLimit.Maximum;
        }

        return value;
    }

    private decimal ClampHashTolerance(int value)
    {
        if (value < numericHashTolerance.Minimum)
        {
            return numericHashTolerance.Minimum;
        }

        if (value > numericHashTolerance.Maximum)
        {
            return numericHashTolerance.Maximum;
        }

        return value;
    }

    private decimal ClampColorTolerance(double value)
    {
        var percent = (decimal)Math.Clamp(value * 100d, 0d, 100d);
        if (percent < numericColorTolerance.Minimum)
        {
            return numericColorTolerance.Minimum;
        }

        if (percent > numericColorTolerance.Maximum)
        {
            return numericColorTolerance.Maximum;
        }

        return percent;
    }

    private void RefreshListView()
    {
        _suppressCheckedEvents = true;
        listViewFolders.BeginUpdate();
        listViewFolders.Items.Clear();

        foreach (var folder in _folders)
        {
            var item = new ListViewItem(folder.Path)
            {
                Checked = folder.IsEnabled,
                Tag = folder
            };
            item.SubItems.Add(folder.IsEnabled ? "Enabled" : "Disabled");
            listViewFolders.Items.Add(item);
        }

        listViewFolders.EndUpdate();
        _suppressCheckedEvents = false;
    }

    private void BtnAddFolder_Click(object? sender, EventArgs e)
    {
        using var dialog = new FolderBrowserDialog
        {
            Description = "Select an image source folder"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        var selectedPath = dialog.SelectedPath.Trim();
        if (string.IsNullOrWhiteSpace(selectedPath))
        {
            return;
        }

        if (!Directory.Exists(selectedPath))
        {
            MessageBox.Show(this, "Folder does not exist.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (_folders.Any(f => string.Equals(f.Path, selectedPath, StringComparison.OrdinalIgnoreCase)))
        {
            MessageBox.Show(this, "This folder is already configured.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        _folders.Add(new FolderEntry { Path = selectedPath, IsEnabled = true });
        RefreshListView();
    }

    private void BtnRemoveFolder_Click(object? sender, EventArgs e)
    {
        if (listViewFolders.SelectedItems.Count == 0)
        {
            return;
        }

        var toRemove = listViewFolders.SelectedItems[0];
        if (toRemove.Tag is FolderEntry folder)
        {
            _folders.Remove(folder);
            RefreshListView();
        }
    }

    private void BtnEnableAll_Click(object? sender, EventArgs e)
    {
        foreach (var folder in _folders)
        {
            folder.IsEnabled = true;
        }
        RefreshListView();
    }

    private void BtnDisableAll_Click(object? sender, EventArgs e)
    {
        foreach (var folder in _folders)
        {
            folder.IsEnabled = false;
        }
        RefreshListView();
    }

    private void BtnOk_Click(object? sender, EventArgs e)
    {
        ResultFolders = _folders.Select(folder => new FolderEntry
        {
            Path = folder.Path,
            IsEnabled = folder.IsEnabled
        }).ToList();

        ResultMaxResults = (int)numericMaxResults.Value;
        ResultMaxParallelism = (int)numericParallelism.Value;
        ResultCacheLimitMb = (int)numericCacheLimit.Value;
        ResultHashTolerance = (int)numericHashTolerance.Value;
        ResultColorTolerance = (double)numericColorTolerance.Value / 100d;
        ResultPrefetchEnabled = chkPrefetch.Checked;
        ResultShowMetrics = chkShowMetrics.Checked;
        ResultPrefilterEnabled = chkPrefilter.Checked;
        ResultPdfSupportEnabled = chkPdfSupport.Checked;

        DialogResult = DialogResult.OK;
        Close();
    }

    private void ListViewFolders_ItemChecked(object? sender, ItemCheckedEventArgs e)
    {
        if (_suppressCheckedEvents)
        {
            return;
        }

        if (e.Item.Tag is not FolderEntry folder)
        {
            return;
        }

        folder.IsEnabled = e.Item.Checked;
        e.Item.SubItems[1].Text = folder.IsEnabled ? "Enabled" : "Disabled";
    }

    private async void BtnRebuildCache_Click(object? sender, EventArgs e)
    {
        var result = MessageBox.Show(
            this,
            "This will rebuild the feature indexes and thumbnail cache.\n\n" +
            "- All feature caches will be cleared and rebuilt\n" +
            "- All thumbnail caches will be cleared and rebuilt\n" +
            "- Your folder configuration will NOT be changed\n" +
            "- Progress will be shown in this dialog\n\n" +
            "This operation may take a while depending on the number of images.\n\n" +
            "Continue?",
            "Rebuild Indexes",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2);

        if (result != DialogResult.Yes)
        {
            return;
        }

        // Cancel any existing rebuild
        _rebuildCts?.Cancel();
        _rebuildCts?.Dispose();
        _rebuildCts = new CancellationTokenSource();

        // Disable button during rebuild
        btnRebuildCache.Enabled = false;
        btnOk.Enabled = false;
        btnCancel.Enabled = false;

        // Show progress UI
        progressBar.Visible = true;
        progressBar.Style = ProgressBarStyle.Marquee;
        lblRebuildStatus.Visible = true;
        lblRebuildStatus.Text = "Clearing caches...";

        try
        {
            await RebuildCacheAsync(_rebuildCts.Token).ConfigureAwait(true);
            
            lblRebuildStatus.Text = "Rebuild completed successfully!";
            progressBar.Style = ProgressBarStyle.Continuous;
            progressBar.Value = 100;
            
            ResultRebuildCache = true;
        }
        catch (OperationCanceledException)
        {
            lblRebuildStatus.Text = "Rebuild cancelled.";
            progressBar.Visible = false;
        }
        catch (Exception ex)
        {
            lblRebuildStatus.Text = $"Rebuild failed: {ex.Message}";
            MessageBox.Show(this, $"Failed to rebuild indexes.\n{ex.Message}", Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            // Re-enable buttons
            btnRebuildCache.Enabled = true;
            btnOk.Enabled = true;
            btnCancel.Enabled = true;
            
            // Hide progress after a delay
            await Task.Delay(2000).ConfigureAwait(true);
            if (lblRebuildStatus.Visible)
            {
                progressBar.Visible = false;
                lblRebuildStatus.Visible = false;
            }
        }
    }

    private async Task RebuildCacheAsync(CancellationToken cancellationToken)
    {
        // Clear caches
        await Task.Run(async () =>
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => lblRebuildStatus.Text = "Clearing feature cache..."));
            }
            else
            {
                lblRebuildStatus.Text = "Clearing feature cache...";
            }

            await _featureCache.ClearAllAsync(cancellationToken).ConfigureAwait(false);

            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => lblRebuildStatus.Text = "Clearing thumbnail cache..."));
            }
            else
            {
                lblRebuildStatus.Text = "Clearing thumbnail cache...";
            }

            _thumbnailCache.Clear();
            if (Directory.Exists(_storagePaths.ThumbnailsDirectory))
            {
                var files = Directory.GetFiles(_storagePaths.ThumbnailsDirectory);
                foreach (var file in files)
                {
                    cancellationToken.ThrowIfCancellationRequested();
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

            // Invalidate directory inventory cache
            var enabledFolders = _folders.Where(f => f.IsEnabled && Directory.Exists(f.Path)).Select(f => f.Path).ToList();
            foreach (var folder in enabledFolders)
            {
                cancellationToken.ThrowIfCancellationRequested();
                _inventoryService.Invalidate(folder);
            }
        }, cancellationToken).ConfigureAwait(true);

        cancellationToken.ThrowIfCancellationRequested();

        // Rebuild indexes with progress
        var enabledFolders = _folders.Where(f => f.IsEnabled && Directory.Exists(f.Path)).Select(f => f.Path).ToList();
        if (enabledFolders.Count == 0)
        {
            return;
        }

        if (InvokeRequired)
        {
            BeginInvoke(new Action(() =>
            {
                progressBar.Style = ProgressBarStyle.Continuous;
                progressBar.Value = 0;
                lblRebuildStatus.Text = "Rebuilding indexes...";
            }));
        }
        else
        {
            progressBar.Style = ProgressBarStyle.Continuous;
            progressBar.Value = 0;
            lblRebuildStatus.Text = "Rebuilding indexes...";
        }

        var progress = new Progress<IndexerProgress>(p =>
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() =>
                {
                    progressBar.Maximum = p.Total;
                    progressBar.Value = p.Processed;
                    lblRebuildStatus.Text = $"Rebuilding indexes... {p.Processed}/{p.Total} ({p.Percentage:P0})";
                }));
            }
            else
            {
                progressBar.Maximum = p.Total;
                progressBar.Value = p.Processed;
                lblRebuildStatus.Text = $"Rebuilding indexes... {p.Processed}/{p.Total} ({p.Percentage:P0})";
            }
        });

        await _indexingService.IndexAsync(enabledFolders, cancellationToken, progress).ConfigureAwait(true);
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        _rebuildCts?.Cancel();
        _rebuildCts?.Dispose();
        base.OnFormClosing(e);
    }
}

