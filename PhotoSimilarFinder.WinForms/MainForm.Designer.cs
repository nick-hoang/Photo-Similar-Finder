namespace PhotoSimilarFinder.WinForms;

partial class MainForm
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <inheritdoc />
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        resultsBindingSource = new System.Windows.Forms.BindingSource(components);
        topPanel = new System.Windows.Forms.Panel();
        lblFoldersInfo = new System.Windows.Forms.Label();
        lblQueryInfo = new System.Windows.Forms.Label();
        flowButtons = new System.Windows.Forms.FlowLayoutPanel();
        btnBrowse = new System.Windows.Forms.Button();
        btnClear = new System.Windows.Forms.Button();
        btnSearch = new System.Windows.Forms.Button();
        btnManageFolders = new System.Windows.Forms.Button();
        pictureQuery = new System.Windows.Forms.PictureBox();
        splitContainer = new System.Windows.Forms.SplitContainer();
        gridResults = new System.Windows.Forms.DataGridView();
        colThumbnail = new System.Windows.Forms.DataGridViewImageColumn();
        colFileName = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colScore = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colDirectory = new System.Windows.Forms.DataGridViewTextBoxColumn();
        resultsContextMenu = new System.Windows.Forms.ContextMenuStrip(components);
        openImageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        revealInExplorerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        copyPathToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        previewPanel = new System.Windows.Forms.Panel();
        lblPreviewInfo = new System.Windows.Forms.Label();
        lblPreviewPath = new System.Windows.Forms.Label();
        picturePreview = new System.Windows.Forms.PictureBox();
        statusStrip = new System.Windows.Forms.StatusStrip();
        statusLabel = new System.Windows.Forms.ToolStripStatusLabel();
        resultsCountLabel = new System.Windows.Forms.ToolStripStatusLabel();
        metricsLabel = new System.Windows.Forms.ToolStripStatusLabel();
        progressBar = new System.Windows.Forms.ToolStripProgressBar();
        ((System.ComponentModel.ISupportInitialize)resultsBindingSource).BeginInit();
        topPanel.SuspendLayout();
        flowButtons.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)pictureQuery).BeginInit();
        ((System.ComponentModel.ISupportInitialize)splitContainer).BeginInit();
        splitContainer.Panel1.SuspendLayout();
        splitContainer.Panel2.SuspendLayout();
        splitContainer.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridResults).BeginInit();
        resultsContextMenu.SuspendLayout();
        previewPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picturePreview).BeginInit();
        statusStrip.SuspendLayout();
        SuspendLayout();
        // 
        // topPanel
        // 
        topPanel.Controls.Add(lblFoldersInfo);
        topPanel.Controls.Add(lblQueryInfo);
        topPanel.Controls.Add(flowButtons);
        topPanel.Controls.Add(pictureQuery);
        topPanel.Dock = System.Windows.Forms.DockStyle.Top;
        topPanel.Location = new System.Drawing.Point(0, 0);
        topPanel.Name = "topPanel";
        topPanel.Padding = new System.Windows.Forms.Padding(12);
        topPanel.Size = new System.Drawing.Size(1284, 180);
        topPanel.TabIndex = 0;
        // 
        // lblFoldersInfo
        // 
        lblFoldersInfo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        lblFoldersInfo.Location = new System.Drawing.Point(168, 132);
        lblFoldersInfo.Name = "lblFoldersInfo";
        lblFoldersInfo.Size = new System.Drawing.Size(1104, 32);
        lblFoldersInfo.TabIndex = 3;
        lblFoldersInfo.Text = "No folders configured";
        lblFoldersInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // lblQueryInfo
        // 
        lblQueryInfo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        lblQueryInfo.Location = new System.Drawing.Point(168, 92);
        lblQueryInfo.Name = "lblQueryInfo";
        lblQueryInfo.Size = new System.Drawing.Size(1104, 32);
        lblQueryInfo.TabIndex = 2;
        lblQueryInfo.Text = "No image selected";
        lblQueryInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // flowButtons
        // 
        flowButtons.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        flowButtons.AutoSize = true;
        flowButtons.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
        flowButtons.Controls.Add(btnBrowse);
        flowButtons.Controls.Add(btnClear);
        flowButtons.Controls.Add(btnSearch);
        flowButtons.Controls.Add(btnManageFolders);
        flowButtons.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
        flowButtons.Location = new System.Drawing.Point(168, 18);
        flowButtons.Name = "flowButtons";
        flowButtons.Size = new System.Drawing.Size(516, 64);
        flowButtons.TabIndex = 1;
        flowButtons.WrapContents = false;
        // 
        // btnBrowse
        // 
        btnBrowse.AutoSize = true;
        btnBrowse.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
        btnBrowse.Location = new System.Drawing.Point(3, 3);
        btnBrowse.Name = "btnBrowse";
        btnBrowse.Padding = new System.Windows.Forms.Padding(12, 6, 12, 6);
        btnBrowse.Size = new System.Drawing.Size(119, 58);
        btnBrowse.TabIndex = 0;
        btnBrowse.Text = "Browse Image";
        btnBrowse.UseVisualStyleBackColor = true;
        btnBrowse.Click += BtnBrowse_Click;
        // 
        // btnClear
        // 
        btnClear.AutoSize = true;
        btnClear.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
        btnClear.Location = new System.Drawing.Point(128, 3);
        btnClear.Name = "btnClear";
        btnClear.Padding = new System.Windows.Forms.Padding(12, 6, 12, 6);
        btnClear.Size = new System.Drawing.Size(99, 58);
        btnClear.TabIndex = 1;
        btnClear.Text = "Clear";
        btnClear.UseVisualStyleBackColor = true;
        btnClear.Click += BtnClear_Click;
        // 
        // btnSearch
        // 
        btnSearch.AutoSize = true;
        btnSearch.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
        btnSearch.Location = new System.Drawing.Point(233, 3);
        btnSearch.Name = "btnSearch";
        btnSearch.Padding = new System.Windows.Forms.Padding(12, 6, 12, 6);
        btnSearch.Size = new System.Drawing.Size(98, 58);
        btnSearch.TabIndex = 2;
        btnSearch.Text = "Search";
        btnSearch.UseVisualStyleBackColor = true;
        btnSearch.Click += BtnSearch_Click;
        // 
        // btnManageFolders
        // 
        btnManageFolders.AutoSize = true;
        btnManageFolders.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
        btnManageFolders.Location = new System.Drawing.Point(337, 3);
        btnManageFolders.Name = "btnManageFolders";
        btnManageFolders.Padding = new System.Windows.Forms.Padding(12, 6, 12, 6);
        btnManageFolders.Size = new System.Drawing.Size(176, 58);
        btnManageFolders.TabIndex = 3;
        btnManageFolders.Text = "Manage Folders";
        btnManageFolders.UseVisualStyleBackColor = true;
        btnManageFolders.Click += BtnManageFolders_Click;
        // 
        // pictureQuery
        // 
        pictureQuery.AllowDrop = true;
        pictureQuery.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
        pictureQuery.BackColor = System.Drawing.Color.White;
        pictureQuery.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        pictureQuery.Location = new System.Drawing.Point(16, 18);
        pictureQuery.Name = "pictureQuery";
        pictureQuery.Size = new System.Drawing.Size(136, 146);
        pictureQuery.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        pictureQuery.TabIndex = 0;
        pictureQuery.TabStop = false;
        pictureQuery.DragDrop += PictureQuery_DragDrop;
        pictureQuery.DragEnter += PictureQuery_DragEnter;
        // 
        // splitContainer
        // 
        splitContainer.Dock = System.Windows.Forms.DockStyle.Fill;
        splitContainer.Location = new System.Drawing.Point(0, 180);
        splitContainer.Name = "splitContainer";
        // 
        // splitContainer.Panel1
        // 
        splitContainer.Panel1.Controls.Add(gridResults);
        // 
        // splitContainer.Panel2
        // 
        splitContainer.Panel2.Controls.Add(previewPanel);
        splitContainer.Size = new System.Drawing.Size(1284, 641);
        splitContainer.SplitterDistance = 788;
        splitContainer.TabIndex = 1;
        // 
        // gridResults
        // 
        gridResults.AllowUserToAddRows = false;
        gridResults.AllowUserToDeleteRows = false;
        gridResults.AllowUserToResizeRows = false;
        gridResults.AutoGenerateColumns = false;
        gridResults.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        gridResults.BackgroundColor = System.Drawing.SystemColors.Window;
        gridResults.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridResults.Columns.AddRange(colThumbnail, colFileName, colScore, colDirectory);
        gridResults.ContextMenuStrip = resultsContextMenu;
        gridResults.DataSource = resultsBindingSource;
        gridResults.Dock = System.Windows.Forms.DockStyle.Fill;
        gridResults.Location = new System.Drawing.Point(0, 0);
        gridResults.MultiSelect = false;
        gridResults.Name = "gridResults";
        gridResults.ReadOnly = true;
        gridResults.RowHeadersVisible = false;
        gridResults.RowTemplate.Height = 120;
        gridResults.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        gridResults.ShowCellErrors = false;
        gridResults.ShowEditingIcon = false;
        gridResults.ShowRowErrors = false;
        gridResults.Size = new System.Drawing.Size(788, 641);
        gridResults.TabIndex = 0;
        gridResults.CellDoubleClick += GridResults_CellDoubleClick;
        gridResults.SelectionChanged += GridResults_SelectionChanged;
        gridResults.MouseDown += GridResults_MouseDown;
        // 
        // colThumbnail
        // 
        colThumbnail.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
        colThumbnail.DataPropertyName = "Thumbnail";
        colThumbnail.HeaderText = "Thumbnail";
        colThumbnail.ImageLayout = System.Windows.Forms.DataGridViewImageCellLayout.Zoom;
        colThumbnail.Name = "colThumbnail";
        colThumbnail.ReadOnly = true;
        colThumbnail.Resizable = System.Windows.Forms.DataGridViewTriState.False;
        colThumbnail.Width = 120;
        // 
        // colFileName
        // 
        colFileName.DataPropertyName = "FileName";
        colFileName.HeaderText = "File";
        colFileName.Name = "colFileName";
        colFileName.ReadOnly = true;
        // 
        // colScore
        // 
        colScore.DataPropertyName = "Score";
        colScore.HeaderText = "Score";
        colScore.Name = "colScore";
        colScore.ReadOnly = true;
        colScore.DefaultCellStyle.Format = "P1";
        colScore.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
        // 
        // colDirectory
        // 
        colDirectory.DataPropertyName = "Directory";
        colDirectory.HeaderText = "Folder";
        colDirectory.Name = "colDirectory";
        colDirectory.ReadOnly = true;
        // 
        // resultsContextMenu
        // 
        resultsContextMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { openImageToolStripMenuItem, revealInExplorerToolStripMenuItem, copyPathToolStripMenuItem });
        resultsContextMenu.Name = "resultsContextMenu";
        resultsContextMenu.Size = new System.Drawing.Size(185, 70);
        // 
        // openImageToolStripMenuItem
        // 
        openImageToolStripMenuItem.Name = "openImageToolStripMenuItem";
        openImageToolStripMenuItem.Size = new System.Drawing.Size(184, 22);
        openImageToolStripMenuItem.Text = "Open";
        openImageToolStripMenuItem.Click += OpenImageToolStripMenuItem_Click;
        // 
        // revealInExplorerToolStripMenuItem
        // 
        revealInExplorerToolStripMenuItem.Name = "revealInExplorerToolStripMenuItem";
        revealInExplorerToolStripMenuItem.Size = new System.Drawing.Size(184, 22);
        revealInExplorerToolStripMenuItem.Text = "Reveal in Explorer";
        revealInExplorerToolStripMenuItem.Click += RevealInExplorerToolStripMenuItem_Click;
        // 
        // copyPathToolStripMenuItem
        // 
        copyPathToolStripMenuItem.Name = "copyPathToolStripMenuItem";
        copyPathToolStripMenuItem.Size = new System.Drawing.Size(184, 22);
        copyPathToolStripMenuItem.Text = "Copy Path";
        copyPathToolStripMenuItem.Click += CopyPathToolStripMenuItem_Click;
        // 
        // previewPanel
        // 
        previewPanel.Controls.Add(lblPreviewInfo);
        previewPanel.Controls.Add(lblPreviewPath);
        previewPanel.Controls.Add(picturePreview);
        previewPanel.Dock = System.Windows.Forms.DockStyle.Fill;
        previewPanel.Location = new System.Drawing.Point(0, 0);
        previewPanel.Name = "previewPanel";
        previewPanel.Padding = new System.Windows.Forms.Padding(12);
        previewPanel.Size = new System.Drawing.Size(492, 641);
        previewPanel.TabIndex = 0;
        // 
        // lblPreviewInfo
        // 
        lblPreviewInfo.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        lblPreviewInfo.Location = new System.Drawing.Point(15, 578);
        lblPreviewInfo.Name = "lblPreviewInfo";
        lblPreviewInfo.Size = new System.Drawing.Size(462, 48);
        lblPreviewInfo.TabIndex = 2;
        lblPreviewInfo.Text = "Select a result to preview";
        // 
        // lblPreviewPath
        // 
        lblPreviewPath.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        lblPreviewPath.Location = new System.Drawing.Point(15, 540);
        lblPreviewPath.Name = "lblPreviewPath";
        lblPreviewPath.Size = new System.Drawing.Size(462, 32);
        lblPreviewPath.TabIndex = 1;
        // 
        // picturePreview
        // 
        picturePreview.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        picturePreview.BackColor = System.Drawing.Color.White;
        picturePreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        picturePreview.Location = new System.Drawing.Point(15, 15);
        picturePreview.Name = "picturePreview";
        picturePreview.Size = new System.Drawing.Size(462, 512);
        picturePreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        picturePreview.TabIndex = 0;
        picturePreview.TabStop = false;
        // 
        // statusStrip
        // 
        statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { statusLabel, resultsCountLabel, metricsLabel, progressBar });
        statusStrip.Location = new System.Drawing.Point(0, 821);
        statusStrip.Name = "statusStrip";
        statusStrip.Padding = new System.Windows.Forms.Padding(1, 0, 16, 0);
        statusStrip.Size = new System.Drawing.Size(1284, 22);
        statusStrip.SizingGrip = false;
        statusStrip.TabIndex = 2;
        statusStrip.Text = "statusStrip";
        // 
        // statusLabel
        // 
        statusLabel.Name = "statusLabel";
        statusLabel.Size = new System.Drawing.Size(39, 17);
        statusLabel.Text = "Ready";
        // 
        // resultsCountLabel
        // 
        resultsCountLabel.Margin = new System.Windows.Forms.Padding(50, 3, 0, 2);
        resultsCountLabel.Name = "resultsCountLabel";
        resultsCountLabel.Size = new System.Drawing.Size(79, 17);
        resultsCountLabel.Text = "Results: 0";
        // 
        // metricsLabel
        // 
        metricsLabel.Margin = new System.Windows.Forms.Padding(40, 3, 0, 2);
        metricsLabel.Name = "metricsLabel";
        metricsLabel.Size = new System.Drawing.Size(0, 17);
        // 
        // progressBar
        // 
        progressBar.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
        progressBar.AutoSize = false;
        progressBar.Margin = new System.Windows.Forms.Padding(10, 3, 1, 3);
        progressBar.Name = "progressBar";
        progressBar.Size = new System.Drawing.Size(180, 16);
        progressBar.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
        progressBar.Visible = false;
        // 
        // MainForm
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(1284, 843);
        Controls.Add(splitContainer);
        Controls.Add(statusStrip);
        Controls.Add(topPanel);
        MinimumSize = new System.Drawing.Size(1024, 720);
        Name = "MainForm";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        Text = "Photo Similar Finder";
        Load += MainForm_Load;
        ((System.ComponentModel.ISupportInitialize)resultsBindingSource).EndInit();
        topPanel.ResumeLayout(false);
        topPanel.PerformLayout();
        flowButtons.ResumeLayout(false);
        flowButtons.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)pictureQuery).EndInit();
        splitContainer.Panel1.ResumeLayout(false);
        splitContainer.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitContainer).EndInit();
        splitContainer.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridResults).EndInit();
        resultsContextMenu.ResumeLayout(false);
        previewPanel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)picturePreview).EndInit();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private System.Windows.Forms.BindingSource resultsBindingSource;
    private System.Windows.Forms.Panel topPanel;
    private System.Windows.Forms.PictureBox pictureQuery;
    private System.Windows.Forms.Label lblFoldersInfo;
    private System.Windows.Forms.Label lblQueryInfo;
    private System.Windows.Forms.FlowLayoutPanel flowButtons;
    private System.Windows.Forms.Button btnBrowse;
    private System.Windows.Forms.Button btnClear;
    private System.Windows.Forms.Button btnSearch;
    private System.Windows.Forms.Button btnManageFolders;
    private System.Windows.Forms.SplitContainer splitContainer;
    private System.Windows.Forms.DataGridView gridResults;
    private System.Windows.Forms.Panel previewPanel;
    private System.Windows.Forms.PictureBox picturePreview;
    private System.Windows.Forms.Label lblPreviewInfo;
    private System.Windows.Forms.Label lblPreviewPath;
    private System.Windows.Forms.StatusStrip statusStrip;
    private System.Windows.Forms.ToolStripStatusLabel statusLabel;
    private System.Windows.Forms.ToolStripStatusLabel resultsCountLabel;
    private System.Windows.Forms.ToolStripStatusLabel metricsLabel;
    private System.Windows.Forms.ToolStripProgressBar progressBar;
    private System.Windows.Forms.DataGridViewImageColumn colThumbnail;
    private System.Windows.Forms.DataGridViewTextBoxColumn colFileName;
    private System.Windows.Forms.DataGridViewTextBoxColumn colScore;
    private System.Windows.Forms.DataGridViewTextBoxColumn colDirectory;
    private System.Windows.Forms.ContextMenuStrip resultsContextMenu;
    private System.Windows.Forms.ToolStripMenuItem openImageToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem revealInExplorerToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem copyPathToolStripMenuItem;
}

