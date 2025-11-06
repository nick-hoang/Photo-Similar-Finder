using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using PhotoSimilarFinder.WinForms.Models;

namespace PhotoSimilarFinder.WinForms;

public partial class ManageFoldersForm : Form
{
    private readonly BindingList<FolderEntry> _folders;
    private bool _suppressCheckedEvents;

    public ManageFoldersForm(
        IEnumerable<FolderEntry>? folders,
        int maxResults,
        int maxParallelism,
        bool enablePrefetch,
        int cacheLimitMb,
        int hashTolerance,
        double colorTolerance,
        bool showMetrics,
        bool enablePrefilter)
    {
        InitializeComponent();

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

    private void BtnRebuildCache_Click(object? sender, EventArgs e)
    {
        var result = MessageBox.Show(
            this,
            "This will clear all feature cache and thumbnail cache, then rebuild the indexes.\n\n" +
            "This operation may take a while depending on the number of images.\n\n" +
            "Continue?",
            "Rebuild Indexes and Cache",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2);

        if (result != DialogResult.Yes)
        {
            return;
        }

        ResultRebuildCache = true;
        DialogResult = DialogResult.OK;
        Close();
    }
}

