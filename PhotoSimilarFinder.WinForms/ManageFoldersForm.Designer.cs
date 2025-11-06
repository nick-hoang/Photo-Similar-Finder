namespace PhotoSimilarFinder.WinForms;

partial class ManageFoldersForm
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <inheritdoc />
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        listViewFolders = new System.Windows.Forms.ListView();
        columnHeaderPath = new System.Windows.Forms.ColumnHeader();
        columnHeaderStatus = new System.Windows.Forms.ColumnHeader();
        bottomPanel = new System.Windows.Forms.Panel();
        actionButtonsPanel = new System.Windows.Forms.FlowLayoutPanel();
        btnAddFolder = new System.Windows.Forms.Button();
        btnRemoveFolder = new System.Windows.Forms.Button();
        btnEnableAll = new System.Windows.Forms.Button();
        btnDisableAll = new System.Windows.Forms.Button();
        btnRebuildCache = new System.Windows.Forms.Button();
        progressBar = new System.Windows.Forms.ProgressBar();
        lblRebuildStatus = new System.Windows.Forms.Label();
        settingsPanel = new System.Windows.Forms.FlowLayoutPanel();
        lblMaxResults = new System.Windows.Forms.Label();
        numericMaxResults = new System.Windows.Forms.NumericUpDown();
        lblParallelism = new System.Windows.Forms.Label();
        numericParallelism = new System.Windows.Forms.NumericUpDown();
        lblCacheLimit = new System.Windows.Forms.Label();
        numericCacheLimit = new System.Windows.Forms.NumericUpDown();
        lblHashTolerance = new System.Windows.Forms.Label();
        numericHashTolerance = new System.Windows.Forms.NumericUpDown();
        lblColorTolerance = new System.Windows.Forms.Label();
        numericColorTolerance = new System.Windows.Forms.NumericUpDown();
        chkPrefetch = new System.Windows.Forms.CheckBox();
        chkPrefilter = new System.Windows.Forms.CheckBox();
        chkShowMetrics = new System.Windows.Forms.CheckBox();
        chkPdfSupport = new System.Windows.Forms.CheckBox();
        confirmPanel = new System.Windows.Forms.FlowLayoutPanel();
        btnOk = new System.Windows.Forms.Button();
        btnCancel = new System.Windows.Forms.Button();
        bottomPanel.SuspendLayout();
        actionButtonsPanel.SuspendLayout();
        settingsPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numericMaxResults).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numericParallelism).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numericCacheLimit).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numericHashTolerance).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numericColorTolerance).BeginInit();
        confirmPanel.SuspendLayout();
        SuspendLayout();
        // 
        // listViewFolders
        // 
        listViewFolders.CheckBoxes = true;
        listViewFolders.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { columnHeaderPath, columnHeaderStatus });
        listViewFolders.Dock = System.Windows.Forms.DockStyle.Fill;
        listViewFolders.FullRowSelect = true;
        listViewFolders.GridLines = true;
        listViewFolders.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
        listViewFolders.HideSelection = false;
        listViewFolders.Location = new System.Drawing.Point(0, 0);
        listViewFolders.MultiSelect = false;
        listViewFolders.Name = "listViewFolders";
        listViewFolders.Size = new System.Drawing.Size(784, 361);
        listViewFolders.TabIndex = 0;
        listViewFolders.UseCompatibleStateImageBehavior = false;
        listViewFolders.View = System.Windows.Forms.View.Details;
        listViewFolders.ItemChecked += ListViewFolders_ItemChecked;
        // 
        // columnHeaderPath
        // 
        columnHeaderPath.Text = "Folder Path";
        columnHeaderPath.Width = 580;
        // 
        // columnHeaderStatus
        // 
        columnHeaderStatus.Text = "Status";
        columnHeaderStatus.Width = 120;
        // 
        // bottomPanel
        // 
        bottomPanel.Controls.Add(lblRebuildStatus);
        bottomPanel.Controls.Add(progressBar);
        bottomPanel.Controls.Add(confirmPanel);
        bottomPanel.Controls.Add(settingsPanel);
        bottomPanel.Controls.Add(actionButtonsPanel);
        bottomPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
        bottomPanel.Location = new System.Drawing.Point(0, 381);
        bottomPanel.Name = "bottomPanel";
        bottomPanel.Padding = new System.Windows.Forms.Padding(12);
        bottomPanel.Size = new System.Drawing.Size(1024, 120);
        bottomPanel.TabIndex = 1;
        // 
        // actionButtonsPanel
        // 
        actionButtonsPanel.AutoSize = true;
        actionButtonsPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
        actionButtonsPanel.Controls.Add(btnAddFolder);
        actionButtonsPanel.Controls.Add(btnRemoveFolder);
        actionButtonsPanel.Controls.Add(btnEnableAll);
        actionButtonsPanel.Controls.Add(btnDisableAll);
        actionButtonsPanel.Controls.Add(btnRebuildCache);
        actionButtonsPanel.Location = new System.Drawing.Point(15, 15);
        actionButtonsPanel.Name = "actionButtonsPanel";
        actionButtonsPanel.Size = new System.Drawing.Size(396, 58);
        actionButtonsPanel.TabIndex = 0;
        // 
        // btnAddFolder
        // 
        btnAddFolder.AutoSize = true;
        btnAddFolder.Location = new System.Drawing.Point(3, 3);
        btnAddFolder.Name = "btnAddFolder";
        btnAddFolder.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);
        btnAddFolder.Size = new System.Drawing.Size(88, 50);
        btnAddFolder.TabIndex = 0;
        btnAddFolder.Text = "Add";
        btnAddFolder.UseVisualStyleBackColor = true;
        btnAddFolder.Click += BtnAddFolder_Click;
        // 
        // btnRemoveFolder
        // 
        btnRemoveFolder.AutoSize = true;
        btnRemoveFolder.Location = new System.Drawing.Point(97, 3);
        btnRemoveFolder.Name = "btnRemoveFolder";
        btnRemoveFolder.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);
        btnRemoveFolder.Size = new System.Drawing.Size(105, 50);
        btnRemoveFolder.TabIndex = 1;
        btnRemoveFolder.Text = "Remove";
        btnRemoveFolder.UseVisualStyleBackColor = true;
        btnRemoveFolder.Click += BtnRemoveFolder_Click;
        // 
        // btnEnableAll
        // 
        btnEnableAll.AutoSize = true;
        btnEnableAll.Location = new System.Drawing.Point(208, 3);
        btnEnableAll.Name = "btnEnableAll";
        btnEnableAll.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);
        btnEnableAll.Size = new System.Drawing.Size(85, 50);
        btnEnableAll.TabIndex = 2;
        btnEnableAll.Text = "Enable All";
        btnEnableAll.UseVisualStyleBackColor = true;
        btnEnableAll.Click += BtnEnableAll_Click;
        // 
        // btnDisableAll
        // 
        btnDisableAll.AutoSize = true;
        btnDisableAll.Location = new System.Drawing.Point(299, 3);
        btnDisableAll.Name = "btnDisableAll";
        btnDisableAll.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);
        btnDisableAll.Size = new System.Drawing.Size(94, 50);
        btnDisableAll.TabIndex = 3;
        btnDisableAll.Text = "Disable All";
        btnDisableAll.UseVisualStyleBackColor = true;
        btnDisableAll.Click += BtnDisableAll_Click;
        // 
        // btnRebuildCache
        // 
        btnRebuildCache.AutoSize = true;
        btnRebuildCache.Location = new System.Drawing.Point(399, 3);
        btnRebuildCache.Name = "btnRebuildCache";
        btnRebuildCache.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);
        btnRebuildCache.Size = new System.Drawing.Size(124, 50);
        btnRebuildCache.TabIndex = 4;
        btnRebuildCache.Text = "Rebuild Cache";
        btnRebuildCache.UseVisualStyleBackColor = true;
        btnRebuildCache.Click += BtnRebuildCache_Click;
        // 
        // progressBar
        // 
        progressBar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
        | System.Windows.Forms.AnchorStyles.Right)));
        progressBar.Location = new System.Drawing.Point(15, 85);
        progressBar.Name = "progressBar";
        progressBar.Size = new System.Drawing.Size(994, 23);
        progressBar.TabIndex = 5;
        // 
        // lblRebuildStatus
        // 
        lblRebuildStatus.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
        | System.Windows.Forms.AnchorStyles.Right)));
        lblRebuildStatus.AutoSize = true;
        lblRebuildStatus.Location = new System.Drawing.Point(15, 67);
        lblRebuildStatus.Name = "lblRebuildStatus";
        lblRebuildStatus.Size = new System.Drawing.Size(0, 15);
        lblRebuildStatus.TabIndex = 6;
        // 
        // settingsPanel
        // 
        settingsPanel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
        settingsPanel.AutoSize = true;
        settingsPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
        settingsPanel.Controls.Add(lblMaxResults);
        settingsPanel.Controls.Add(numericMaxResults);
        settingsPanel.Controls.Add(lblParallelism);
        settingsPanel.Controls.Add(numericParallelism);
        settingsPanel.Controls.Add(lblCacheLimit);
        settingsPanel.Controls.Add(numericCacheLimit);
        settingsPanel.Controls.Add(lblHashTolerance);
        settingsPanel.Controls.Add(numericHashTolerance);
        settingsPanel.Controls.Add(lblColorTolerance);
        settingsPanel.Controls.Add(numericColorTolerance);
        settingsPanel.Controls.Add(chkPrefetch);
        settingsPanel.Controls.Add(chkPrefilter);
        settingsPanel.Controls.Add(chkShowMetrics);
        settingsPanel.Controls.Add(chkPdfSupport);
        settingsPanel.Location = new System.Drawing.Point(430, 15);
        settingsPanel.MaximumSize = new System.Drawing.Size(560, 0);
        settingsPanel.Name = "settingsPanel";
        settingsPanel.Size = new System.Drawing.Size(560, 74);
        settingsPanel.TabIndex = 1;
        settingsPanel.WrapContents = true;
        // 
        // lblMaxResults
        // 
        lblMaxResults.Anchor = System.Windows.Forms.AnchorStyles.Left;
        lblMaxResults.AutoSize = true;
        lblMaxResults.Location = new System.Drawing.Point(3, 17);
        lblMaxResults.Name = "lblMaxResults";
        lblMaxResults.Size = new System.Drawing.Size(93, 15);
        lblMaxResults.TabIndex = 0;
        lblMaxResults.Text = "Max results:";
        // 
        // numericMaxResults
        // 
        numericMaxResults.Anchor = System.Windows.Forms.AnchorStyles.Left;
        numericMaxResults.Location = new System.Drawing.Point(102, 15);
        numericMaxResults.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
        numericMaxResults.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        numericMaxResults.Name = "numericMaxResults";
        numericMaxResults.Size = new System.Drawing.Size(77, 23);
        numericMaxResults.TabIndex = 1;
        numericMaxResults.Value = new decimal(new int[] { 50, 0, 0, 0 });
        // 
        // lblParallelism
        // 
        lblParallelism.Anchor = System.Windows.Forms.AnchorStyles.Left;
        lblParallelism.AutoSize = true;
        lblParallelism.Location = new System.Drawing.Point(185, 17);
        lblParallelism.Margin = new System.Windows.Forms.Padding(3, 0, 0, 0);
        lblParallelism.Name = "lblParallelism";
        lblParallelism.Size = new System.Drawing.Size(111, 15);
        lblParallelism.TabIndex = 2;
        lblParallelism.Text = "Parallel workers:";
        // 
        // numericParallelism
        // 
        numericParallelism.Anchor = System.Windows.Forms.AnchorStyles.Left;
        numericParallelism.Location = new System.Drawing.Point(296, 15);
        numericParallelism.Maximum = new decimal(new int[] { 64, 0, 0, 0 });
        numericParallelism.Name = "numericParallelism";
        numericParallelism.Size = new System.Drawing.Size(73, 23);
        numericParallelism.TabIndex = 3;
        // 
        // lblCacheLimit
        // 
        lblCacheLimit.Anchor = System.Windows.Forms.AnchorStyles.Left;
        lblCacheLimit.AutoSize = true;
        lblCacheLimit.Location = new System.Drawing.Point(372, 17);
        lblCacheLimit.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
        lblCacheLimit.Name = "lblCacheLimit";
        lblCacheLimit.Size = new System.Drawing.Size(97, 15);
        lblCacheLimit.TabIndex = 4;
        lblCacheLimit.Text = "Cache limit (MB):";
        // 
        // numericCacheLimit
        // 
        numericCacheLimit.Anchor = System.Windows.Forms.AnchorStyles.Left;
        numericCacheLimit.Increment = new decimal(new int[] { 64, 0, 0, 0 });
        numericCacheLimit.Location = new System.Drawing.Point(469, 15);
        numericCacheLimit.Maximum = new decimal(new int[] { 2048, 0, 0, 0 });
        numericCacheLimit.Minimum = new decimal(new int[] { 64, 0, 0, 0 });
        numericCacheLimit.Name = "numericCacheLimit";
        numericCacheLimit.Size = new System.Drawing.Size(72, 23);
        numericCacheLimit.TabIndex = 5;
        numericCacheLimit.Value = new decimal(new int[] { 256, 0, 0, 0 });
        // 
        // lblHashTolerance
        // 
        lblHashTolerance.Anchor = System.Windows.Forms.AnchorStyles.Left;
        lblHashTolerance.AutoSize = true;
        lblHashTolerance.Location = new System.Drawing.Point(544, 17);
        lblHashTolerance.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
        lblHashTolerance.Name = "lblHashTolerance";
        lblHashTolerance.Size = new System.Drawing.Size(97, 15);
        lblHashTolerance.TabIndex = 6;
        lblHashTolerance.Text = "Hash tolerance:";
        // 
        // numericHashTolerance
        // 
        numericHashTolerance.Anchor = System.Windows.Forms.AnchorStyles.Left;
        numericHashTolerance.Location = new System.Drawing.Point(641, 15);
        numericHashTolerance.Maximum = new decimal(new int[] { 64, 0, 0, 0 });
        numericHashTolerance.Name = "numericHashTolerance";
        numericHashTolerance.Size = new System.Drawing.Size(60, 23);
        numericHashTolerance.TabIndex = 7;
        numericHashTolerance.Value = new decimal(new int[] { 12, 0, 0, 0 });
        // 
        // lblColorTolerance
        // 
        lblColorTolerance.Anchor = System.Windows.Forms.AnchorStyles.Left;
        lblColorTolerance.AutoSize = true;
        lblColorTolerance.Location = new System.Drawing.Point(704, 17);
        lblColorTolerance.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
        lblColorTolerance.Name = "lblColorTolerance";
        lblColorTolerance.Size = new System.Drawing.Size(88, 15);
        lblColorTolerance.TabIndex = 8;
        lblColorTolerance.Text = "Colour tol. %:";
        // 
        // numericColorTolerance
        // 
        numericColorTolerance.Anchor = System.Windows.Forms.AnchorStyles.Left;
        numericColorTolerance.DecimalPlaces = 1;
        numericColorTolerance.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
        numericColorTolerance.Location = new System.Drawing.Point(792, 15);
        numericColorTolerance.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
        numericColorTolerance.Name = "numericColorTolerance";
        numericColorTolerance.Size = new System.Drawing.Size(68, 23);
        numericColorTolerance.TabIndex = 9;
        numericColorTolerance.Value = new decimal(new int[] { 25, 0, 0, 65536 });
        // 
        // chkPrefetch
        // 
        chkPrefetch.Anchor = System.Windows.Forms.AnchorStyles.Left;
        chkPrefetch.AutoSize = true;
        chkPrefetch.Location = new System.Drawing.Point(863, 17);
        chkPrefetch.Margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
        chkPrefetch.Name = "chkPrefetch";
        chkPrefetch.Size = new System.Drawing.Size(112, 19);
        chkPrefetch.TabIndex = 10;
        chkPrefetch.Text = "Prefetch index";
        chkPrefetch.UseVisualStyleBackColor = true;
        // 
        // chkPrefilter
        // 
        chkPrefilter.Anchor = System.Windows.Forms.AnchorStyles.Left;
        chkPrefilter.AutoSize = true;
        chkPrefilter.Location = new System.Drawing.Point(981, 17);
        chkPrefilter.Margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
        chkPrefilter.Name = "chkPrefilter";
        chkPrefilter.Size = new System.Drawing.Size(98, 19);
        chkPrefilter.TabIndex = 11;
        chkPrefilter.Text = "Enable filter";
        chkPrefilter.UseVisualStyleBackColor = true;
        // 
        // chkShowMetrics
        // 
        chkShowMetrics.Anchor = System.Windows.Forms.AnchorStyles.Left;
        chkShowMetrics.AutoSize = true;
        chkShowMetrics.Location = new System.Drawing.Point(1085, 17);
        chkShowMetrics.Margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
        chkShowMetrics.Name = "chkShowMetrics";
        chkShowMetrics.Size = new System.Drawing.Size(136, 19);
        chkShowMetrics.TabIndex = 12;
        chkShowMetrics.Text = "Show perf. metrics";
        chkShowMetrics.UseVisualStyleBackColor = true;
        // 
        // chkPdfSupport
        // 
        chkPdfSupport.Anchor = System.Windows.Forms.AnchorStyles.Left;
        chkPdfSupport.AutoSize = true;
        chkPdfSupport.Location = new System.Drawing.Point(1227, 17);
        chkPdfSupport.Margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
        chkPdfSupport.Name = "chkPdfSupport";
        chkPdfSupport.Size = new System.Drawing.Size(96, 19);
        chkPdfSupport.TabIndex = 13;
        chkPdfSupport.Text = "PDF support";
        chkPdfSupport.UseVisualStyleBackColor = true;
        // 
        // confirmPanel
        // 
        confirmPanel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
        confirmPanel.AutoSize = true;
        confirmPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
        confirmPanel.Controls.Add(btnOk);
        confirmPanel.Controls.Add(btnCancel);
        confirmPanel.Location = new System.Drawing.Point(815, 15);
        confirmPanel.Name = "confirmPanel";
        confirmPanel.Size = new System.Drawing.Size(141, 50);
        confirmPanel.TabIndex = 2;
        // 
        // btnOk
        // 
        btnOk.AutoSize = true;
        btnOk.Location = new System.Drawing.Point(3, 3);
        btnOk.Name = "btnOk";
        btnOk.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);
        btnOk.Size = new System.Drawing.Size(56, 50);
        btnOk.TabIndex = 0;
        btnOk.Text = "OK";
        btnOk.UseVisualStyleBackColor = true;
        btnOk.Click += BtnOk_Click;
        // 
        // btnCancel
        // 
        btnCancel.AutoSize = true;
        btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        btnCancel.Location = new System.Drawing.Point(65, 3);
        btnCancel.Name = "btnCancel";
        btnCancel.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);
        btnCancel.Size = new System.Drawing.Size(73, 50);
        btnCancel.TabIndex = 1;
        btnCancel.Text = "Cancel";
        btnCancel.UseVisualStyleBackColor = true;
        // 
        // ManageFoldersForm
        // 
        AcceptButton = btnOk;
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        CancelButton = btnCancel;
        ClientSize = new System.Drawing.Size(1024, 461);
        Controls.Add(listViewFolders);
        Controls.Add(bottomPanel);
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
        MaximizeBox = true;
        MinimizeBox = true;
        Name = "ManageFoldersForm";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        Text = "Manage Source Folders";
        bottomPanel.ResumeLayout(false);
        bottomPanel.PerformLayout();
        actionButtonsPanel.ResumeLayout(false);
        actionButtonsPanel.PerformLayout();
        settingsPanel.ResumeLayout(false);
        settingsPanel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numericMaxResults).EndInit();
        ((System.ComponentModel.ISupportInitialize)numericParallelism).EndInit();
        ((System.ComponentModel.ISupportInitialize)numericCacheLimit).EndInit();
        ((System.ComponentModel.ISupportInitialize)numericHashTolerance).EndInit();
        ((System.ComponentModel.ISupportInitialize)numericColorTolerance).EndInit();
        confirmPanel.ResumeLayout(false);
        confirmPanel.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.ListView listViewFolders;
    private System.Windows.Forms.ColumnHeader columnHeaderPath;
    private System.Windows.Forms.ColumnHeader columnHeaderStatus;
    private System.Windows.Forms.Panel bottomPanel;
    private System.Windows.Forms.FlowLayoutPanel actionButtonsPanel;
    private System.Windows.Forms.Button btnAddFolder;
    private System.Windows.Forms.Button btnRemoveFolder;
    private System.Windows.Forms.Button btnEnableAll;
    private System.Windows.Forms.Button btnDisableAll;
    private System.Windows.Forms.Button btnRebuildCache;
    private System.Windows.Forms.FlowLayoutPanel settingsPanel;
    private System.Windows.Forms.Label lblMaxResults;
    private System.Windows.Forms.NumericUpDown numericMaxResults;
    private System.Windows.Forms.Label lblParallelism;
    private System.Windows.Forms.NumericUpDown numericParallelism;
    private System.Windows.Forms.Label lblCacheLimit;
    private System.Windows.Forms.NumericUpDown numericCacheLimit;
    private System.Windows.Forms.Label lblHashTolerance;
    private System.Windows.Forms.NumericUpDown numericHashTolerance;
    private System.Windows.Forms.Label lblColorTolerance;
    private System.Windows.Forms.NumericUpDown numericColorTolerance;
    private System.Windows.Forms.CheckBox chkPrefetch;
    private System.Windows.Forms.CheckBox chkPrefilter;
    private System.Windows.Forms.CheckBox chkShowMetrics;
    private System.Windows.Forms.CheckBox chkPdfSupport;
    private System.Windows.Forms.FlowLayoutPanel confirmPanel;
    private System.Windows.Forms.Button btnOk;
    private System.Windows.Forms.Button btnCancel;
    private System.Windows.Forms.ProgressBar progressBar;
    private System.Windows.Forms.Label lblRebuildStatus;
}

