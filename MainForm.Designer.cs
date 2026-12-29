namespace IisSiteMigrator;

partial class MainForm
{
    /// <summary>
    /// 必需的 designer 变量。
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// 清理所有正在使用的资源。
    /// </summary>
    /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// 设计器支持所需的方法 - 不要使用代码编辑器修改此方法的内容。
    /// </summary>
    private void InitializeComponent()
    {
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
        statusPanel = new Panel();
        adminLabel = new Label();
        elevateButton = new Button();
        mainTabControl = new TabControl();
        backupTabPage = new TabPage();
        backupLayout = new TableLayoutPanel();
        backupTopGroup = new GroupBox();
        backupTopLayout = new TableLayoutPanel();
        backupDirLabel = new Label();
        backupDirTextBox = new TextBox();
        backupBrowseButton = new Button();
        backupPasswordLabel = new Label();
        backupPasswordTextBox = new TextBox();
        backupConfirmLabel = new Label();
        backupConfirmPasswordTextBox = new TextBox();
        backupOptionsGroup = new GroupBox();
        backupOptionsFlow = new FlowLayoutPanel();
        backupConfigCheckBox = new CheckBox();
        backupCertsCheckBox = new CheckBox();
        backupFilesCheckBox = new CheckBox();
        backupActionPanel = new Panel();
        backupStartButton = new Button();
        backupRefreshButton = new Button();
        backupSitesDataGridView = new DataGridView();
        siteNameColumn = new DataGridViewTextBoxColumn();
        sitePathColumn = new DataGridViewTextBoxColumn();
        appPoolColumn = new DataGridViewTextBoxColumn();
        bindingsColumn = new DataGridViewTextBoxColumn();
        certColumn = new DataGridViewTextBoxColumn();
        backupHintLabel = new Label();
        restoreTabPage = new TabPage();
        restoreLayout = new TableLayoutPanel();
        restoreTopGroup = new GroupBox();
        restoreTopLayout = new TableLayoutPanel();
        restoreDirLabel = new Label();
        restoreDirTextBox = new TextBox();
        restoreBrowseButton = new Button();
        restorePasswordLabel = new Label();
        restorePasswordTextBox = new TextBox();
        restoreOptionsGroup = new GroupBox();
        restoreOptionsFlow = new FlowLayoutPanel();
        restoreConfigCheckBox = new CheckBox();
        restoreCertsCheckBox = new CheckBox();
        restoreFilesCheckBox = new CheckBox();
        restoreRebindCheckBox = new CheckBox();
        pathMappingGroup = new GroupBox();
        pathMappingLayout = new TableLayoutPanel();
        oldPrefixLabel = new Label();
        oldPrefixTextBox = new TextBox();
        newPrefixLabel = new Label();
        newPrefixTextBox = new TextBox();
        addMappingButton = new Button();
        mappingDataGridView = new DataGridView();
        mappingOldColumn = new DataGridViewTextBoxColumn();
        mappingNewColumn = new DataGridViewTextBoxColumn();
        removeMappingButton = new Button();
        restoreActionPanel = new Panel();
        restoreStartButton = new Button();
        cleanupGroup = new GroupBox();
        cleanupLayout = new TableLayoutPanel();
        cleanupDataGridView = new DataGridView();
        cleanupTypeColumn = new DataGridViewTextBoxColumn();
        cleanupNameColumn = new DataGridViewTextBoxColumn();
        cleanupPathColumn = new DataGridViewTextBoxColumn();
        cleanupBindingsColumn = new DataGridViewTextBoxColumn();
        cleanupButtonPanel = new Panel();
        cleanupDeleteButton = new Button();
        cleanupSelectAllButton = new Button();
        cleanupRefreshButton = new Button();
        envTabPage = new TabPage();
        envLayout = new TableLayoutPanel();
        envTopGroup = new GroupBox();
        envTopLayout = new TableLayoutPanel();
        envDirLabel = new Label();
        envDirTextBox = new TextBox();
        envBrowseButton = new Button();
        envLoadButton = new Button();
        envActionPanel = new Panel();
        envSelectAllButton = new Button();
        envRestoreButton = new Button();
        envDataGridView = new DataGridView();
        envScopeColumn = new DataGridViewTextBoxColumn();
        envNameColumn = new DataGridViewTextBoxColumn();
        envBackupValueColumn = new DataGridViewTextBoxColumn();
        envCurrentValueColumn = new DataGridViewTextBoxColumn();
        envStatusColumn = new DataGridViewTextBoxColumn();
        envHintLabel = new Label();
        helpTabPage = new TabPage();
        helpTextBox = new TextBox();
        progressPanel = new Panel();
        progressLayout = new TableLayoutPanel();
        progressBar = new ProgressBar();
        statusLabel = new Label();
        logRichTextBox = new RichTextBox();
        logToolPanel = new Panel();
        cancelButton = new Button();
        clearLogButton = new Button();
        statusPanel.SuspendLayout();
        mainTabControl.SuspendLayout();
        backupTabPage.SuspendLayout();
        backupLayout.SuspendLayout();
        backupTopGroup.SuspendLayout();
        backupTopLayout.SuspendLayout();
        backupOptionsGroup.SuspendLayout();
        backupOptionsFlow.SuspendLayout();
        backupActionPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)backupSitesDataGridView).BeginInit();
        restoreTabPage.SuspendLayout();
        restoreLayout.SuspendLayout();
        restoreTopGroup.SuspendLayout();
        restoreTopLayout.SuspendLayout();
        restoreOptionsGroup.SuspendLayout();
        restoreOptionsFlow.SuspendLayout();
        pathMappingGroup.SuspendLayout();
        pathMappingLayout.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)mappingDataGridView).BeginInit();
        restoreActionPanel.SuspendLayout();
        cleanupGroup.SuspendLayout();
        cleanupLayout.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)cleanupDataGridView).BeginInit();
        cleanupButtonPanel.SuspendLayout();
        envTabPage.SuspendLayout();
        envLayout.SuspendLayout();
        envTopGroup.SuspendLayout();
        envTopLayout.SuspendLayout();
        envActionPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)envDataGridView).BeginInit();
        helpTabPage.SuspendLayout();
        progressPanel.SuspendLayout();
        progressLayout.SuspendLayout();
        logToolPanel.SuspendLayout();
        SuspendLayout();
        // 
        // statusPanel
        // 
        statusPanel.BackColor = SystemColors.Info;
        statusPanel.Controls.Add(adminLabel);
        statusPanel.Controls.Add(elevateButton);
        statusPanel.Dock = DockStyle.Top;
        statusPanel.Location = new Point(0, 0);
        statusPanel.Margin = new Padding(5, 4, 5, 4);
        statusPanel.Name = "statusPanel";
        statusPanel.Padding = new Padding(19, 8, 19, 8);
        statusPanel.Size = new Size(1535, 54);
        statusPanel.TabIndex = 0;
        // 
        // adminLabel
        // 
        adminLabel.AutoSize = true;
        adminLabel.Dock = DockStyle.Fill;
        adminLabel.Location = new Point(19, 8);
        adminLabel.Margin = new Padding(5, 0, 5, 0);
        adminLabel.Name = "adminLabel";
        adminLabel.Size = new Size(202, 24);
        adminLabel.TabIndex = 0;
        adminLabel.Text = "正在检测管理员权限……";
        adminLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // elevateButton
        // 
        elevateButton.Dock = DockStyle.Right;
        elevateButton.Location = new Point(1365, 8);
        elevateButton.Margin = new Padding(5, 4, 5, 4);
        elevateButton.Name = "elevateButton";
        elevateButton.Size = new Size(151, 38);
        elevateButton.TabIndex = 1;
        elevateButton.Text = "提权重启";
        elevateButton.UseVisualStyleBackColor = true;
        elevateButton.Visible = false;
        elevateButton.Click += ElevateButton_Click;
        // 
        // mainTabControl
        // 
        mainTabControl.Controls.Add(backupTabPage);
        mainTabControl.Controls.Add(restoreTabPage);
        mainTabControl.Controls.Add(envTabPage);
        mainTabControl.Controls.Add(helpTabPage);
        mainTabControl.Dock = DockStyle.Fill;
        mainTabControl.Location = new Point(0, 54);
        mainTabControl.Margin = new Padding(5, 4, 5, 4);
        mainTabControl.Name = "mainTabControl";
        mainTabControl.SelectedIndex = 0;
        mainTabControl.Size = new Size(1535, 773);
        mainTabControl.TabIndex = 1;
        // 
        // backupTabPage
        // 
        backupTabPage.Controls.Add(backupLayout);
        backupTabPage.Location = new Point(4, 33);
        backupTabPage.Margin = new Padding(5, 4, 5, 4);
        backupTabPage.Name = "backupTabPage";
        backupTabPage.Padding = new Padding(13, 11, 13, 11);
        backupTabPage.Size = new Size(1527, 736);
        backupTabPage.TabIndex = 0;
        backupTabPage.Text = "备份（重装前）";
        backupTabPage.UseVisualStyleBackColor = true;
        // 
        // backupLayout
        // 
        backupLayout.ColumnCount = 1;
        backupLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        backupLayout.Controls.Add(backupTopGroup, 0, 0);
        backupLayout.Controls.Add(backupOptionsGroup, 0, 1);
        backupLayout.Controls.Add(backupActionPanel, 0, 2);
        backupLayout.Controls.Add(backupSitesDataGridView, 0, 3);
        backupLayout.Controls.Add(backupHintLabel, 0, 4);
        backupLayout.Dock = DockStyle.Fill;
        backupLayout.Location = new Point(13, 11);
        backupLayout.Margin = new Padding(5, 4, 5, 4);
        backupLayout.Name = "backupLayout";
        backupLayout.RowCount = 5;
        backupLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 195F));
        backupLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 96F));
        backupLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
        backupLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        backupLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
        backupLayout.Size = new Size(1501, 714);
        backupLayout.TabIndex = 0;
        // 
        // backupTopGroup
        // 
        backupTopGroup.Controls.Add(backupTopLayout);
        backupTopGroup.Dock = DockStyle.Fill;
        backupTopGroup.Location = new Point(5, 4);
        backupTopGroup.Margin = new Padding(5, 4, 5, 4);
        backupTopGroup.Name = "backupTopGroup";
        backupTopGroup.Padding = new Padding(5, 4, 5, 4);
        backupTopGroup.Size = new Size(1491, 187);
        backupTopGroup.TabIndex = 0;
        backupTopGroup.TabStop = false;
        backupTopGroup.Text = "备份路径与证书密码";
        // 
        // backupTopLayout
        // 
        backupTopLayout.ColumnCount = 3;
        backupTopLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 163F));
        backupTopLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        backupTopLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 151F));
        backupTopLayout.Controls.Add(backupDirLabel, 0, 0);
        backupTopLayout.Controls.Add(backupDirTextBox, 1, 0);
        backupTopLayout.Controls.Add(backupBrowseButton, 2, 0);
        backupTopLayout.Controls.Add(backupPasswordLabel, 0, 1);
        backupTopLayout.Controls.Add(backupPasswordTextBox, 1, 1);
        backupTopLayout.Controls.Add(backupConfirmLabel, 0, 2);
        backupTopLayout.Controls.Add(backupConfirmPasswordTextBox, 1, 2);
        backupTopLayout.Dock = DockStyle.Fill;
        backupTopLayout.Location = new Point(5, 27);
        backupTopLayout.Margin = new Padding(5, 4, 5, 4);
        backupTopLayout.Name = "backupTopLayout";
        backupTopLayout.RowCount = 3;
        backupTopLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
        backupTopLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
        backupTopLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 33.34F));
        backupTopLayout.Size = new Size(1481, 156);
        backupTopLayout.TabIndex = 0;
        // 
        // backupDirLabel
        // 
        backupDirLabel.AutoSize = true;
        backupDirLabel.Dock = DockStyle.Fill;
        backupDirLabel.Location = new Point(5, 0);
        backupDirLabel.Margin = new Padding(5, 0, 5, 0);
        backupDirLabel.Name = "backupDirLabel";
        backupDirLabel.Size = new Size(153, 51);
        backupDirLabel.TabIndex = 0;
        backupDirLabel.Text = "备份目录：";
        backupDirLabel.TextAlign = ContentAlignment.MiddleRight;
        // 
        // backupDirTextBox
        // 
        backupDirTextBox.Dock = DockStyle.Fill;
        backupDirTextBox.Location = new Point(168, 4);
        backupDirTextBox.Margin = new Padding(5, 4, 5, 4);
        backupDirTextBox.Name = "backupDirTextBox";
        backupDirTextBox.Size = new Size(1157, 30);
        backupDirTextBox.TabIndex = 1;
        // 
        // backupBrowseButton
        // 
        backupBrowseButton.Dock = DockStyle.Fill;
        backupBrowseButton.Location = new Point(1335, 4);
        backupBrowseButton.Margin = new Padding(5, 4, 5, 4);
        backupBrowseButton.Name = "backupBrowseButton";
        backupBrowseButton.Size = new Size(141, 43);
        backupBrowseButton.TabIndex = 2;
        backupBrowseButton.Text = "浏览…";
        backupBrowseButton.UseVisualStyleBackColor = true;
        backupBrowseButton.Click += BackupBrowseButton_Click;
        // 
        // backupPasswordLabel
        // 
        backupPasswordLabel.AutoSize = true;
        backupPasswordLabel.Dock = DockStyle.Fill;
        backupPasswordLabel.Location = new Point(5, 51);
        backupPasswordLabel.Margin = new Padding(5, 0, 5, 0);
        backupPasswordLabel.Name = "backupPasswordLabel";
        backupPasswordLabel.Size = new Size(153, 51);
        backupPasswordLabel.TabIndex = 3;
        backupPasswordLabel.Text = "PFX 密码：";
        backupPasswordLabel.TextAlign = ContentAlignment.MiddleRight;
        // 
        // backupPasswordTextBox
        // 
        backupPasswordTextBox.Dock = DockStyle.Fill;
        backupPasswordTextBox.Location = new Point(168, 55);
        backupPasswordTextBox.Margin = new Padding(5, 4, 5, 4);
        backupPasswordTextBox.Name = "backupPasswordTextBox";
        backupPasswordTextBox.PasswordChar = '*';
        backupPasswordTextBox.Size = new Size(1157, 30);
        backupPasswordTextBox.TabIndex = 4;
        // 
        // backupConfirmLabel
        // 
        backupConfirmLabel.AutoSize = true;
        backupConfirmLabel.Dock = DockStyle.Fill;
        backupConfirmLabel.Location = new Point(5, 102);
        backupConfirmLabel.Margin = new Padding(5, 0, 5, 0);
        backupConfirmLabel.Name = "backupConfirmLabel";
        backupConfirmLabel.Size = new Size(153, 54);
        backupConfirmLabel.TabIndex = 5;
        backupConfirmLabel.Text = "确认密码：";
        backupConfirmLabel.TextAlign = ContentAlignment.MiddleRight;
        // 
        // backupConfirmPasswordTextBox
        // 
        backupConfirmPasswordTextBox.Dock = DockStyle.Fill;
        backupConfirmPasswordTextBox.Location = new Point(168, 106);
        backupConfirmPasswordTextBox.Margin = new Padding(5, 4, 5, 4);
        backupConfirmPasswordTextBox.Name = "backupConfirmPasswordTextBox";
        backupConfirmPasswordTextBox.PasswordChar = '*';
        backupConfirmPasswordTextBox.Size = new Size(1157, 30);
        backupConfirmPasswordTextBox.TabIndex = 6;
        // 
        // backupOptionsGroup
        // 
        backupOptionsGroup.Controls.Add(backupOptionsFlow);
        backupOptionsGroup.Dock = DockStyle.Fill;
        backupOptionsGroup.Location = new Point(5, 199);
        backupOptionsGroup.Margin = new Padding(5, 4, 5, 4);
        backupOptionsGroup.Name = "backupOptionsGroup";
        backupOptionsGroup.Padding = new Padding(5, 4, 5, 4);
        backupOptionsGroup.Size = new Size(1491, 88);
        backupOptionsGroup.TabIndex = 1;
        backupOptionsGroup.TabStop = false;
        backupOptionsGroup.Text = "备份内容";
        // 
        // backupOptionsFlow
        // 
        backupOptionsFlow.Controls.Add(backupConfigCheckBox);
        backupOptionsFlow.Controls.Add(backupCertsCheckBox);
        backupOptionsFlow.Controls.Add(backupFilesCheckBox);
        backupOptionsFlow.Dock = DockStyle.Fill;
        backupOptionsFlow.Location = new Point(5, 27);
        backupOptionsFlow.Margin = new Padding(5, 4, 5, 4);
        backupOptionsFlow.Name = "backupOptionsFlow";
        backupOptionsFlow.Padding = new Padding(13, 8, 13, 0);
        backupOptionsFlow.Size = new Size(1481, 57);
        backupOptionsFlow.TabIndex = 0;
        // 
        // backupConfigCheckBox
        // 
        backupConfigCheckBox.AutoSize = true;
        backupConfigCheckBox.Checked = true;
        backupConfigCheckBox.CheckState = CheckState.Checked;
        backupConfigCheckBox.Location = new Point(18, 12);
        backupConfigCheckBox.Margin = new Padding(5, 4, 5, 4);
        backupConfigCheckBox.Name = "backupConfigCheckBox";
        backupConfigCheckBox.Size = new Size(246, 28);
        backupConfigCheckBox.TabIndex = 0;
        backupConfigCheckBox.Text = "IIS 配置（appcmd 备份）";
        backupConfigCheckBox.UseVisualStyleBackColor = true;
        // 
        // backupCertsCheckBox
        // 
        backupCertsCheckBox.AutoSize = true;
        backupCertsCheckBox.Checked = true;
        backupCertsCheckBox.CheckState = CheckState.Checked;
        backupCertsCheckBox.Location = new Point(274, 12);
        backupCertsCheckBox.Margin = new Padding(5, 4, 5, 4);
        backupCertsCheckBox.Name = "backupCertsCheckBox";
        backupCertsCheckBox.Size = new Size(234, 28);
        backupCertsCheckBox.TabIndex = 1;
        backupCertsCheckBox.Text = "SSL 证书（含私钥 PFX）";
        backupCertsCheckBox.UseVisualStyleBackColor = true;
        // 
        // backupFilesCheckBox
        // 
        backupFilesCheckBox.AutoSize = true;
        backupFilesCheckBox.Checked = true;
        backupFilesCheckBox.CheckState = CheckState.Checked;
        backupFilesCheckBox.Location = new Point(518, 12);
        backupFilesCheckBox.Margin = new Padding(5, 4, 5, 4);
        backupFilesCheckBox.Name = "backupFilesCheckBox";
        backupFilesCheckBox.Size = new Size(144, 28);
        backupFilesCheckBox.TabIndex = 2;
        backupFilesCheckBox.Text = "站点物理文件";
        backupFilesCheckBox.UseVisualStyleBackColor = true;
        // 
        // backupActionPanel
        // 
        backupActionPanel.Controls.Add(backupStartButton);
        backupActionPanel.Controls.Add(backupRefreshButton);
        backupActionPanel.Dock = DockStyle.Fill;
        backupActionPanel.Location = new Point(5, 295);
        backupActionPanel.Margin = new Padding(5, 4, 5, 4);
        backupActionPanel.Name = "backupActionPanel";
        backupActionPanel.Size = new Size(1491, 54);
        backupActionPanel.TabIndex = 2;
        // 
        // backupStartButton
        // 
        backupStartButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        backupStartButton.Location = new Point(1296, 6);
        backupStartButton.Margin = new Padding(5, 4, 5, 4);
        backupStartButton.Name = "backupStartButton";
        backupStartButton.Size = new Size(195, 42);
        backupStartButton.TabIndex = 1;
        backupStartButton.Text = "开始备份";
        backupStartButton.UseVisualStyleBackColor = true;
        backupStartButton.Click += BackupStartButton_Click;
        // 
        // backupRefreshButton
        // 
        backupRefreshButton.Location = new Point(0, 6);
        backupRefreshButton.Margin = new Padding(5, 4, 5, 4);
        backupRefreshButton.Name = "backupRefreshButton";
        backupRefreshButton.Size = new Size(189, 42);
        backupRefreshButton.TabIndex = 0;
        backupRefreshButton.Text = "刷新站点列表";
        backupRefreshButton.UseVisualStyleBackColor = true;
        backupRefreshButton.Click += BackupRefreshButton_Click;
        // 
        // backupSitesDataGridView
        // 
        backupSitesDataGridView.AllowUserToAddRows = false;
        backupSitesDataGridView.AllowUserToDeleteRows = false;
        backupSitesDataGridView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        backupSitesDataGridView.ColumnHeadersHeight = 34;
        backupSitesDataGridView.Columns.AddRange(new DataGridViewColumn[] { siteNameColumn, sitePathColumn, appPoolColumn, bindingsColumn, certColumn });
        backupSitesDataGridView.Dock = DockStyle.Fill;
        backupSitesDataGridView.Location = new Point(5, 357);
        backupSitesDataGridView.Margin = new Padding(5, 4, 5, 4);
        backupSitesDataGridView.Name = "backupSitesDataGridView";
        backupSitesDataGridView.ReadOnly = true;
        backupSitesDataGridView.RowHeadersVisible = false;
        backupSitesDataGridView.RowHeadersWidth = 62;
        backupSitesDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        backupSitesDataGridView.Size = new Size(1491, 316);
        backupSitesDataGridView.TabIndex = 3;
        // 
        // siteNameColumn
        // 
        siteNameColumn.HeaderText = "站点名称";
        siteNameColumn.MinimumWidth = 8;
        siteNameColumn.Name = "siteNameColumn";
        siteNameColumn.ReadOnly = true;
        siteNameColumn.Width = 170;
        // 
        // sitePathColumn
        // 
        sitePathColumn.HeaderText = "物理路径";
        sitePathColumn.MinimumWidth = 8;
        sitePathColumn.Name = "sitePathColumn";
        sitePathColumn.ReadOnly = true;
        sitePathColumn.Width = 250;
        // 
        // appPoolColumn
        // 
        appPoolColumn.HeaderText = "应用程序池";
        appPoolColumn.MinimumWidth = 8;
        appPoolColumn.Name = "appPoolColumn";
        appPoolColumn.ReadOnly = true;
        appPoolColumn.Width = 140;
        // 
        // bindingsColumn
        // 
        bindingsColumn.HeaderText = "绑定信息";
        bindingsColumn.MinimumWidth = 8;
        bindingsColumn.Name = "bindingsColumn";
        bindingsColumn.ReadOnly = true;
        bindingsColumn.Width = 270;
        // 
        // certColumn
        // 
        certColumn.HeaderText = "HTTPS 证书指纹";
        certColumn.MinimumWidth = 8;
        certColumn.Name = "certColumn";
        certColumn.ReadOnly = true;
        certColumn.Width = 220;
        // 
        // backupHintLabel
        // 
        backupHintLabel.AutoSize = true;
        backupHintLabel.Dock = DockStyle.Fill;
        backupHintLabel.Location = new Point(5, 677);
        backupHintLabel.Margin = new Padding(5, 0, 5, 0);
        backupHintLabel.Name = "backupHintLabel";
        backupHintLabel.Size = new Size(1491, 37);
        backupHintLabel.TabIndex = 4;
        backupHintLabel.Text = "提示：备份目录请放在站点目录之外（例如 D:\\IISBackup）；PFX 密码在恢复时必须一致。";
        backupHintLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // restoreTabPage
        // 
        restoreTabPage.Controls.Add(restoreLayout);
        restoreTabPage.Location = new Point(4, 33);
        restoreTabPage.Margin = new Padding(5, 4, 5, 4);
        restoreTabPage.Name = "restoreTabPage";
        restoreTabPage.Padding = new Padding(13, 11, 13, 11);
        restoreTabPage.Size = new Size(1527, 736);
        restoreTabPage.TabIndex = 1;
        restoreTabPage.Text = "恢复（重装后）";
        restoreTabPage.UseVisualStyleBackColor = true;
        // 
        // restoreLayout
        // 
        restoreLayout.ColumnCount = 1;
        restoreLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        restoreLayout.Controls.Add(restoreTopGroup, 0, 0);
        restoreLayout.Controls.Add(restoreOptionsGroup, 0, 1);
        restoreLayout.Controls.Add(pathMappingGroup, 0, 2);
        restoreLayout.Controls.Add(restoreActionPanel, 0, 3);
        restoreLayout.Controls.Add(cleanupGroup, 0, 4);
        restoreLayout.Dock = DockStyle.Fill;
        restoreLayout.Location = new Point(13, 11);
        restoreLayout.Margin = new Padding(5, 4, 5, 4);
        restoreLayout.Name = "restoreLayout";
        restoreLayout.RowCount = 5;
        restoreLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 152F));
        restoreLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 96F));
        restoreLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 206F));
        restoreLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
        restoreLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        restoreLayout.Size = new Size(1501, 714);
        restoreLayout.TabIndex = 0;
        // 
        // restoreTopGroup
        // 
        restoreTopGroup.Controls.Add(restoreTopLayout);
        restoreTopGroup.Dock = DockStyle.Fill;
        restoreTopGroup.Location = new Point(5, 4);
        restoreTopGroup.Margin = new Padding(5, 4, 5, 4);
        restoreTopGroup.Name = "restoreTopGroup";
        restoreTopGroup.Padding = new Padding(5, 4, 5, 4);
        restoreTopGroup.Size = new Size(1491, 144);
        restoreTopGroup.TabIndex = 0;
        restoreTopGroup.TabStop = false;
        restoreTopGroup.Text = "备份目录与证书密码";
        // 
        // restoreTopLayout
        // 
        restoreTopLayout.ColumnCount = 3;
        restoreTopLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 163F));
        restoreTopLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        restoreTopLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 151F));
        restoreTopLayout.Controls.Add(restoreDirLabel, 0, 0);
        restoreTopLayout.Controls.Add(restoreDirTextBox, 1, 0);
        restoreTopLayout.Controls.Add(restoreBrowseButton, 2, 0);
        restoreTopLayout.Controls.Add(restorePasswordLabel, 0, 1);
        restoreTopLayout.Controls.Add(restorePasswordTextBox, 1, 1);
        restoreTopLayout.Dock = DockStyle.Fill;
        restoreTopLayout.Location = new Point(5, 27);
        restoreTopLayout.Margin = new Padding(5, 4, 5, 4);
        restoreTopLayout.Name = "restoreTopLayout";
        restoreTopLayout.RowCount = 2;
        restoreTopLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        restoreTopLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        restoreTopLayout.Size = new Size(1481, 113);
        restoreTopLayout.TabIndex = 0;
        // 
        // restoreDirLabel
        // 
        restoreDirLabel.AutoSize = true;
        restoreDirLabel.Dock = DockStyle.Fill;
        restoreDirLabel.Location = new Point(5, 0);
        restoreDirLabel.Margin = new Padding(5, 0, 5, 0);
        restoreDirLabel.Name = "restoreDirLabel";
        restoreDirLabel.Size = new Size(153, 56);
        restoreDirLabel.TabIndex = 0;
        restoreDirLabel.Text = "备份目录：";
        restoreDirLabel.TextAlign = ContentAlignment.MiddleRight;
        // 
        // restoreDirTextBox
        // 
        restoreDirTextBox.Dock = DockStyle.Fill;
        restoreDirTextBox.Location = new Point(168, 4);
        restoreDirTextBox.Margin = new Padding(5, 4, 5, 4);
        restoreDirTextBox.Name = "restoreDirTextBox";
        restoreDirTextBox.Size = new Size(1157, 30);
        restoreDirTextBox.TabIndex = 1;
        // 
        // restoreBrowseButton
        // 
        restoreBrowseButton.Dock = DockStyle.Fill;
        restoreBrowseButton.Location = new Point(1335, 4);
        restoreBrowseButton.Margin = new Padding(5, 4, 5, 4);
        restoreBrowseButton.Name = "restoreBrowseButton";
        restoreBrowseButton.Size = new Size(141, 48);
        restoreBrowseButton.TabIndex = 2;
        restoreBrowseButton.Text = "浏览…";
        restoreBrowseButton.UseVisualStyleBackColor = true;
        restoreBrowseButton.Click += RestoreBrowseButton_Click;
        // 
        // restorePasswordLabel
        // 
        restorePasswordLabel.AutoSize = true;
        restorePasswordLabel.Dock = DockStyle.Fill;
        restorePasswordLabel.Location = new Point(5, 56);
        restorePasswordLabel.Margin = new Padding(5, 0, 5, 0);
        restorePasswordLabel.Name = "restorePasswordLabel";
        restorePasswordLabel.Size = new Size(153, 57);
        restorePasswordLabel.TabIndex = 3;
        restorePasswordLabel.Text = "PFX 密码：";
        restorePasswordLabel.TextAlign = ContentAlignment.MiddleRight;
        // 
        // restorePasswordTextBox
        // 
        restorePasswordTextBox.Dock = DockStyle.Fill;
        restorePasswordTextBox.Location = new Point(168, 60);
        restorePasswordTextBox.Margin = new Padding(5, 4, 5, 4);
        restorePasswordTextBox.Name = "restorePasswordTextBox";
        restorePasswordTextBox.PasswordChar = '*';
        restorePasswordTextBox.Size = new Size(1157, 30);
        restorePasswordTextBox.TabIndex = 4;
        // 
        // restoreOptionsGroup
        // 
        restoreOptionsGroup.Controls.Add(restoreOptionsFlow);
        restoreOptionsGroup.Dock = DockStyle.Fill;
        restoreOptionsGroup.Location = new Point(5, 156);
        restoreOptionsGroup.Margin = new Padding(5, 4, 5, 4);
        restoreOptionsGroup.Name = "restoreOptionsGroup";
        restoreOptionsGroup.Padding = new Padding(5, 4, 5, 4);
        restoreOptionsGroup.Size = new Size(1491, 88);
        restoreOptionsGroup.TabIndex = 1;
        restoreOptionsGroup.TabStop = false;
        restoreOptionsGroup.Text = "恢复内容";
        // 
        // restoreOptionsFlow
        // 
        restoreOptionsFlow.Controls.Add(restoreConfigCheckBox);
        restoreOptionsFlow.Controls.Add(restoreCertsCheckBox);
        restoreOptionsFlow.Controls.Add(restoreFilesCheckBox);
        restoreOptionsFlow.Controls.Add(restoreRebindCheckBox);
        restoreOptionsFlow.Dock = DockStyle.Fill;
        restoreOptionsFlow.Location = new Point(5, 27);
        restoreOptionsFlow.Margin = new Padding(5, 4, 5, 4);
        restoreOptionsFlow.Name = "restoreOptionsFlow";
        restoreOptionsFlow.Padding = new Padding(13, 8, 13, 0);
        restoreOptionsFlow.Size = new Size(1481, 57);
        restoreOptionsFlow.TabIndex = 0;
        // 
        // restoreConfigCheckBox
        // 
        restoreConfigCheckBox.AutoSize = true;
        restoreConfigCheckBox.Location = new Point(18, 12);
        restoreConfigCheckBox.Margin = new Padding(5, 4, 5, 4);
        restoreConfigCheckBox.Name = "restoreConfigCheckBox";
        restoreConfigCheckBox.Size = new Size(318, 28);
        restoreConfigCheckBox.TabIndex = 0;
        restoreConfigCheckBox.Text = "全面还原 IIS 配置（覆盖现有站点）";
        restoreConfigCheckBox.UseVisualStyleBackColor = true;
        // 
        // restoreCertsCheckBox
        // 
        restoreCertsCheckBox.AutoSize = true;
        restoreCertsCheckBox.Checked = true;
        restoreCertsCheckBox.CheckState = CheckState.Checked;
        restoreCertsCheckBox.Location = new Point(346, 12);
        restoreCertsCheckBox.Margin = new Padding(5, 4, 5, 4);
        restoreCertsCheckBox.Name = "restoreCertsCheckBox";
        restoreCertsCheckBox.Size = new Size(147, 28);
        restoreCertsCheckBox.TabIndex = 1;
        restoreCertsCheckBox.Text = "导入 SSL 证书";
        restoreCertsCheckBox.UseVisualStyleBackColor = true;
        // 
        // restoreFilesCheckBox
        // 
        restoreFilesCheckBox.AutoSize = true;
        restoreFilesCheckBox.Checked = true;
        restoreFilesCheckBox.CheckState = CheckState.Checked;
        restoreFilesCheckBox.Location = new Point(503, 12);
        restoreFilesCheckBox.Margin = new Padding(5, 4, 5, 4);
        restoreFilesCheckBox.Name = "restoreFilesCheckBox";
        restoreFilesCheckBox.Size = new Size(144, 28);
        restoreFilesCheckBox.TabIndex = 2;
        restoreFilesCheckBox.Text = "还原站点文件";
        restoreFilesCheckBox.UseVisualStyleBackColor = true;
        // 
        // restoreRebindCheckBox
        // 
        restoreRebindCheckBox.AutoSize = true;
        restoreRebindCheckBox.Checked = true;
        restoreRebindCheckBox.CheckState = CheckState.Checked;
        restoreRebindCheckBox.Location = new Point(657, 12);
        restoreRebindCheckBox.Margin = new Padding(5, 4, 5, 4);
        restoreRebindCheckBox.Name = "restoreRebindCheckBox";
        restoreRebindCheckBox.Size = new Size(209, 28);
        restoreRebindCheckBox.TabIndex = 3;
        restoreRebindCheckBox.Text = "重新绑定 HTTPS 证书";
        restoreRebindCheckBox.UseVisualStyleBackColor = true;
        // 
        // pathMappingGroup
        // 
        pathMappingGroup.Controls.Add(pathMappingLayout);
        pathMappingGroup.Dock = DockStyle.Fill;
        pathMappingGroup.Location = new Point(5, 252);
        pathMappingGroup.Margin = new Padding(5, 4, 5, 4);
        pathMappingGroup.Name = "pathMappingGroup";
        pathMappingGroup.Padding = new Padding(5, 4, 5, 4);
        pathMappingGroup.Size = new Size(1491, 198);
        pathMappingGroup.TabIndex = 2;
        pathMappingGroup.TabStop = false;
        pathMappingGroup.Text = "物理路径前缀映射（仅在新旧服务器盘符或目录不同时填写）";
        // 
        // pathMappingLayout
        // 
        pathMappingLayout.ColumnCount = 5;
        pathMappingLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145F));
        pathMappingLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pathMappingLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145F));
        pathMappingLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pathMappingLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 159F));
        pathMappingLayout.Controls.Add(oldPrefixLabel, 0, 0);
        pathMappingLayout.Controls.Add(oldPrefixTextBox, 1, 0);
        pathMappingLayout.Controls.Add(newPrefixLabel, 2, 0);
        pathMappingLayout.Controls.Add(newPrefixTextBox, 3, 0);
        pathMappingLayout.Controls.Add(addMappingButton, 4, 0);
        pathMappingLayout.Controls.Add(mappingDataGridView, 0, 1);
        pathMappingLayout.Controls.Add(removeMappingButton, 4, 1);
        pathMappingLayout.Dock = DockStyle.Fill;
        pathMappingLayout.Location = new Point(5, 27);
        pathMappingLayout.Margin = new Padding(5, 4, 5, 4);
        pathMappingLayout.Name = "pathMappingLayout";
        pathMappingLayout.RowCount = 2;
        pathMappingLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        pathMappingLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        pathMappingLayout.Size = new Size(1481, 167);
        pathMappingLayout.TabIndex = 0;
        // 
        // oldPrefixLabel
        // 
        oldPrefixLabel.AutoSize = true;
        oldPrefixLabel.Dock = DockStyle.Fill;
        oldPrefixLabel.Location = new Point(5, 0);
        oldPrefixLabel.Margin = new Padding(5, 0, 5, 0);
        oldPrefixLabel.Name = "oldPrefixLabel";
        oldPrefixLabel.Size = new Size(135, 48);
        oldPrefixLabel.TabIndex = 0;
        oldPrefixLabel.Text = "原路径前缀：";
        oldPrefixLabel.TextAlign = ContentAlignment.MiddleRight;
        // 
        // oldPrefixTextBox
        // 
        oldPrefixTextBox.Dock = DockStyle.Fill;
        oldPrefixTextBox.Location = new Point(150, 4);
        oldPrefixTextBox.Margin = new Padding(5, 4, 5, 4);
        oldPrefixTextBox.Name = "oldPrefixTextBox";
        oldPrefixTextBox.Size = new Size(506, 30);
        oldPrefixTextBox.TabIndex = 1;
        // 
        // newPrefixLabel
        // 
        newPrefixLabel.AutoSize = true;
        newPrefixLabel.Dock = DockStyle.Fill;
        newPrefixLabel.Location = new Point(666, 0);
        newPrefixLabel.Margin = new Padding(5, 0, 5, 0);
        newPrefixLabel.Name = "newPrefixLabel";
        newPrefixLabel.Size = new Size(135, 48);
        newPrefixLabel.TabIndex = 2;
        newPrefixLabel.Text = "新路径前缀：";
        newPrefixLabel.TextAlign = ContentAlignment.MiddleRight;
        // 
        // newPrefixTextBox
        // 
        newPrefixTextBox.Dock = DockStyle.Fill;
        newPrefixTextBox.Location = new Point(811, 4);
        newPrefixTextBox.Margin = new Padding(5, 4, 5, 4);
        newPrefixTextBox.Name = "newPrefixTextBox";
        newPrefixTextBox.Size = new Size(506, 30);
        newPrefixTextBox.TabIndex = 3;
        // 
        // addMappingButton
        // 
        addMappingButton.Dock = DockStyle.Fill;
        addMappingButton.Location = new Point(1327, 4);
        addMappingButton.Margin = new Padding(5, 4, 5, 4);
        addMappingButton.Name = "addMappingButton";
        addMappingButton.Size = new Size(149, 40);
        addMappingButton.TabIndex = 4;
        addMappingButton.Text = "添加映射";
        addMappingButton.UseVisualStyleBackColor = true;
        addMappingButton.Click += AddMappingButton_Click;
        // 
        // mappingDataGridView
        // 
        mappingDataGridView.AllowUserToAddRows = false;
        mappingDataGridView.AllowUserToDeleteRows = false;
        mappingDataGridView.ColumnHeadersHeight = 34;
        mappingDataGridView.Columns.AddRange(new DataGridViewColumn[] { mappingOldColumn, mappingNewColumn });
        pathMappingLayout.SetColumnSpan(mappingDataGridView, 4);
        mappingDataGridView.Dock = DockStyle.Fill;
        mappingDataGridView.Location = new Point(5, 52);
        mappingDataGridView.Margin = new Padding(5, 4, 5, 4);
        mappingDataGridView.Name = "mappingDataGridView";
        mappingDataGridView.ReadOnly = true;
        mappingDataGridView.RowHeadersVisible = false;
        mappingDataGridView.RowHeadersWidth = 62;
        mappingDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        mappingDataGridView.Size = new Size(1312, 111);
        mappingDataGridView.TabIndex = 5;
        // 
        // mappingOldColumn
        // 
        mappingOldColumn.HeaderText = "原路径前缀";
        mappingOldColumn.MinimumWidth = 8;
        mappingOldColumn.Name = "mappingOldColumn";
        mappingOldColumn.ReadOnly = true;
        mappingOldColumn.Width = 450;
        // 
        // mappingNewColumn
        // 
        mappingNewColumn.HeaderText = "新路径前缀";
        mappingNewColumn.MinimumWidth = 8;
        mappingNewColumn.Name = "mappingNewColumn";
        mappingNewColumn.ReadOnly = true;
        mappingNewColumn.Width = 450;
        // 
        // removeMappingButton
        // 
        removeMappingButton.Dock = DockStyle.Fill;
        removeMappingButton.Location = new Point(1327, 52);
        removeMappingButton.Margin = new Padding(5, 4, 5, 4);
        removeMappingButton.Name = "removeMappingButton";
        removeMappingButton.Size = new Size(149, 111);
        removeMappingButton.TabIndex = 6;
        removeMappingButton.Text = "删除选中";
        removeMappingButton.UseVisualStyleBackColor = true;
        removeMappingButton.Click += RemoveMappingButton_Click;
        // 
        // restoreActionPanel
        // 
        restoreActionPanel.Controls.Add(restoreStartButton);
        restoreActionPanel.Dock = DockStyle.Fill;
        restoreActionPanel.Location = new Point(5, 458);
        restoreActionPanel.Margin = new Padding(5, 4, 5, 4);
        restoreActionPanel.Name = "restoreActionPanel";
        restoreActionPanel.Size = new Size(1491, 54);
        restoreActionPanel.TabIndex = 3;
        // 
        // restoreStartButton
        // 
        restoreStartButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        restoreStartButton.Location = new Point(1296, 6);
        restoreStartButton.Margin = new Padding(5, 4, 5, 4);
        restoreStartButton.Name = "restoreStartButton";
        restoreStartButton.Size = new Size(195, 42);
        restoreStartButton.TabIndex = 0;
        restoreStartButton.Text = "开始恢复";
        restoreStartButton.UseVisualStyleBackColor = true;
        restoreStartButton.Click += RestoreStartButton_Click;
        // 
        // cleanupGroup
        // 
        cleanupGroup.Controls.Add(cleanupLayout);
        cleanupGroup.Dock = DockStyle.Fill;
        cleanupGroup.Location = new Point(5, 520);
        cleanupGroup.Margin = new Padding(5, 4, 5, 4);
        cleanupGroup.Name = "cleanupGroup";
        cleanupGroup.Padding = new Padding(5, 4, 5, 4);
        cleanupGroup.Size = new Size(1491, 190);
        cleanupGroup.TabIndex = 4;
        cleanupGroup.TabStop = false;
        cleanupGroup.Text = "清理 IIS 站点与应用程序池（仅删除 IIS 配置，不删除网站文件）";
        // 
        // cleanupLayout
        // 
        cleanupLayout.ColumnCount = 1;
        cleanupLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        cleanupLayout.Controls.Add(cleanupDataGridView, 0, 0);
        cleanupLayout.Controls.Add(cleanupButtonPanel, 0, 1);
        cleanupLayout.Dock = DockStyle.Fill;
        cleanupLayout.Location = new Point(5, 27);
        cleanupLayout.Margin = new Padding(5, 4, 5, 4);
        cleanupLayout.Name = "cleanupLayout";
        cleanupLayout.RowCount = 2;
        cleanupLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        cleanupLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        cleanupLayout.Size = new Size(1481, 159);
        cleanupLayout.TabIndex = 0;
        // 
        // cleanupDataGridView
        // 
        cleanupDataGridView.AllowUserToAddRows = false;
        cleanupDataGridView.AllowUserToDeleteRows = false;
        cleanupDataGridView.ColumnHeadersHeight = 34;
        cleanupDataGridView.Columns.AddRange(new DataGridViewColumn[] { cleanupTypeColumn, cleanupNameColumn, cleanupPathColumn, cleanupBindingsColumn });
        cleanupDataGridView.Dock = DockStyle.Fill;
        cleanupDataGridView.Location = new Point(5, 4);
        cleanupDataGridView.Margin = new Padding(5, 4, 5, 4);
        cleanupDataGridView.Name = "cleanupDataGridView";
        cleanupDataGridView.ReadOnly = true;
        cleanupDataGridView.RowHeadersVisible = false;
        cleanupDataGridView.RowHeadersWidth = 62;
        cleanupDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        cleanupDataGridView.Size = new Size(1471, 103);
        cleanupDataGridView.TabIndex = 0;
        // 
        // cleanupTypeColumn
        // 
        cleanupTypeColumn.HeaderText = "类型";
        cleanupTypeColumn.MinimumWidth = 8;
        cleanupTypeColumn.Name = "cleanupTypeColumn";
        cleanupTypeColumn.ReadOnly = true;
        cleanupTypeColumn.Width = 150;
        // 
        // cleanupNameColumn
        // 
        cleanupNameColumn.HeaderText = "名称";
        cleanupNameColumn.MinimumWidth = 8;
        cleanupNameColumn.Name = "cleanupNameColumn";
        cleanupNameColumn.ReadOnly = true;
        cleanupNameColumn.Width = 190;
        // 
        // cleanupPathColumn
        // 
        cleanupPathColumn.HeaderText = "物理路径 / 说明";
        cleanupPathColumn.MinimumWidth = 8;
        cleanupPathColumn.Name = "cleanupPathColumn";
        cleanupPathColumn.ReadOnly = true;
        cleanupPathColumn.Width = 280;
        // 
        // cleanupBindingsColumn
        // 
        cleanupBindingsColumn.HeaderText = "绑定信息";
        cleanupBindingsColumn.MinimumWidth = 8;
        cleanupBindingsColumn.Name = "cleanupBindingsColumn";
        cleanupBindingsColumn.ReadOnly = true;
        cleanupBindingsColumn.Width = 300;
        // 
        // cleanupButtonPanel
        // 
        cleanupButtonPanel.Controls.Add(cleanupDeleteButton);
        cleanupButtonPanel.Controls.Add(cleanupSelectAllButton);
        cleanupButtonPanel.Controls.Add(cleanupRefreshButton);
        cleanupButtonPanel.Dock = DockStyle.Fill;
        cleanupButtonPanel.Location = new Point(5, 115);
        cleanupButtonPanel.Margin = new Padding(5, 4, 5, 4);
        cleanupButtonPanel.Name = "cleanupButtonPanel";
        cleanupButtonPanel.Size = new Size(1471, 40);
        cleanupButtonPanel.TabIndex = 1;
        // 
        // cleanupDeleteButton
        // 
        cleanupDeleteButton.Location = new Point(1293, 0);
        cleanupDeleteButton.Margin = new Padding(5, 4, 5, 4);
        cleanupDeleteButton.Name = "cleanupDeleteButton";
        cleanupDeleteButton.Size = new Size(176, 40);
        cleanupDeleteButton.TabIndex = 2;
        cleanupDeleteButton.Text = "删除选中项";
        cleanupDeleteButton.UseVisualStyleBackColor = true;
        cleanupDeleteButton.Click += CleanupDeleteButton_Click;
        // 
        // cleanupSelectAllButton
        // 
        cleanupSelectAllButton.Location = new Point(160, 0);
        cleanupSelectAllButton.Margin = new Padding(5, 4, 5, 4);
        cleanupSelectAllButton.Name = "cleanupSelectAllButton";
        cleanupSelectAllButton.Size = new Size(151, 40);
        cleanupSelectAllButton.TabIndex = 1;
        cleanupSelectAllButton.Text = "全选";
        cleanupSelectAllButton.UseVisualStyleBackColor = true;
        cleanupSelectAllButton.Click += CleanupSelectAllButton_Click;
        // 
        // cleanupRefreshButton
        // 
        cleanupRefreshButton.Location = new Point(0, 0);
        cleanupRefreshButton.Margin = new Padding(5, 4, 5, 4);
        cleanupRefreshButton.Name = "cleanupRefreshButton";
        cleanupRefreshButton.Size = new Size(151, 40);
        cleanupRefreshButton.TabIndex = 0;
        cleanupRefreshButton.Text = "刷新列表";
        cleanupRefreshButton.UseVisualStyleBackColor = true;
        cleanupRefreshButton.Click += CleanupRefreshButton_Click;
        // 
        // envTabPage
        // 
        envTabPage.Controls.Add(envLayout);
        envTabPage.Location = new Point(4, 33);
        envTabPage.Margin = new Padding(5, 4, 5, 4);
        envTabPage.Name = "envTabPage";
        envTabPage.Padding = new Padding(13, 11, 13, 11);
        envTabPage.Size = new Size(1527, 736);
        envTabPage.TabIndex = 2;
        envTabPage.Text = "环境变量";
        envTabPage.UseVisualStyleBackColor = true;
        // 
        // envLayout
        // 
        envLayout.ColumnCount = 1;
        envLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        envLayout.Controls.Add(envTopGroup, 0, 0);
        envLayout.Controls.Add(envActionPanel, 0, 1);
        envLayout.Controls.Add(envDataGridView, 0, 2);
        envLayout.Controls.Add(envHintLabel, 0, 3);
        envLayout.Dock = DockStyle.Fill;
        envLayout.Location = new Point(13, 11);
        envLayout.Margin = new Padding(0);
        envLayout.Name = "envLayout";
        envLayout.RowCount = 4;
        envLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 126F));
        envLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
        envLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        envLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
        envLayout.Size = new Size(1501, 714);
        envLayout.TabIndex = 0;
        // 
        // envTopGroup
        // 
        envTopGroup.Controls.Add(envTopLayout);
        envTopGroup.Dock = DockStyle.Fill;
        envTopGroup.Location = new Point(5, 4);
        envTopGroup.Margin = new Padding(5, 4, 5, 4);
        envTopGroup.Name = "envTopGroup";
        envTopGroup.Padding = new Padding(5, 4, 5, 4);
        envTopGroup.Size = new Size(1491, 118);
        envTopGroup.TabIndex = 0;
        envTopGroup.TabStop = false;
        envTopGroup.Text = "从备份目录的 env.txt 读取环境变量";
        // 
        // envTopLayout
        // 
        envTopLayout.ColumnCount = 3;
        envTopLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 163F));
        envTopLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        envTopLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 151F));
        envTopLayout.Controls.Add(envDirLabel, 0, 0);
        envTopLayout.Controls.Add(envDirTextBox, 1, 0);
        envTopLayout.Controls.Add(envBrowseButton, 2, 0);
        envTopLayout.Controls.Add(envLoadButton, 2, 1);
        envTopLayout.Dock = DockStyle.Fill;
        envTopLayout.Location = new Point(5, 27);
        envTopLayout.Margin = new Padding(5, 4, 5, 4);
        envTopLayout.Name = "envTopLayout";
        envTopLayout.RowCount = 2;
        envTopLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        envTopLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        envTopLayout.Size = new Size(1481, 87);
        envTopLayout.TabIndex = 0;
        // 
        // envDirLabel
        // 
        envDirLabel.AutoSize = true;
        envDirLabel.Dock = DockStyle.Fill;
        envDirLabel.Location = new Point(5, 0);
        envDirLabel.Margin = new Padding(5, 0, 5, 0);
        envDirLabel.Name = "envDirLabel";
        envDirLabel.Size = new Size(153, 43);
        envDirLabel.TabIndex = 0;
        envDirLabel.Text = "备份目录：";
        envDirLabel.TextAlign = ContentAlignment.MiddleRight;
        // 
        // envDirTextBox
        // 
        envDirTextBox.Dock = DockStyle.Fill;
        envDirTextBox.Location = new Point(168, 4);
        envDirTextBox.Margin = new Padding(5, 4, 5, 4);
        envDirTextBox.Name = "envDirTextBox";
        envDirTextBox.Size = new Size(1157, 30);
        envDirTextBox.TabIndex = 1;
        // 
        // envBrowseButton
        // 
        envBrowseButton.Dock = DockStyle.Fill;
        envBrowseButton.Location = new Point(1335, 4);
        envBrowseButton.Margin = new Padding(5, 4, 5, 4);
        envBrowseButton.Name = "envBrowseButton";
        envBrowseButton.Size = new Size(141, 35);
        envBrowseButton.TabIndex = 2;
        envBrowseButton.Text = "浏览…";
        envBrowseButton.UseVisualStyleBackColor = true;
        envBrowseButton.Click += EnvBrowseButton_Click;
        // 
        // envLoadButton
        // 
        envLoadButton.Dock = DockStyle.Fill;
        envLoadButton.Location = new Point(1335, 47);
        envLoadButton.Margin = new Padding(5, 4, 5, 4);
        envLoadButton.Name = "envLoadButton";
        envLoadButton.Size = new Size(141, 36);
        envLoadButton.TabIndex = 3;
        envLoadButton.Text = "读取列表";
        envLoadButton.UseVisualStyleBackColor = true;
        envLoadButton.Click += EnvLoadButton_Click;
        // 
        // envActionPanel
        // 
        envActionPanel.Controls.Add(envSelectAllButton);
        envActionPanel.Controls.Add(envRestoreButton);
        envActionPanel.Dock = DockStyle.Fill;
        envActionPanel.Location = new Point(5, 130);
        envActionPanel.Margin = new Padding(5, 4, 5, 4);
        envActionPanel.Name = "envActionPanel";
        envActionPanel.Size = new Size(1491, 54);
        envActionPanel.TabIndex = 1;
        // 
        // envSelectAllButton
        // 
        envSelectAllButton.Location = new Point(0, 6);
        envSelectAllButton.Margin = new Padding(5, 4, 5, 4);
        envSelectAllButton.Name = "envSelectAllButton";
        envSelectAllButton.Size = new Size(151, 40);
        envSelectAllButton.TabIndex = 0;
        envSelectAllButton.Text = "全选";
        envSelectAllButton.UseVisualStyleBackColor = true;
        envSelectAllButton.Click += EnvSelectAllButton_Click;
        // 
        // envRestoreButton
        // 
        envRestoreButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        envRestoreButton.Location = new Point(1321, 6);
        envRestoreButton.Margin = new Padding(5, 4, 5, 4);
        envRestoreButton.Name = "envRestoreButton";
        envRestoreButton.Size = new Size(170, 40);
        envRestoreButton.TabIndex = 1;
        envRestoreButton.Text = "恢复选中项";
        envRestoreButton.UseVisualStyleBackColor = true;
        envRestoreButton.Click += EnvRestoreButton_Click;
        // 
        // envDataGridView
        // 
        envDataGridView.AllowUserToAddRows = false;
        envDataGridView.AllowUserToDeleteRows = false;
        envDataGridView.ColumnHeadersHeight = 34;
        envDataGridView.Columns.AddRange(new DataGridViewColumn[] { envScopeColumn, envNameColumn, envBackupValueColumn, envCurrentValueColumn, envStatusColumn });
        envDataGridView.Dock = DockStyle.Fill;
        envDataGridView.Location = new Point(5, 192);
        envDataGridView.Margin = new Padding(5, 4, 5, 4);
        envDataGridView.Name = "envDataGridView";
        envDataGridView.ReadOnly = true;
        envDataGridView.RowHeadersVisible = false;
        envDataGridView.RowHeadersWidth = 62;
        envDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        envDataGridView.Size = new Size(1491, 481);
        envDataGridView.TabIndex = 2;
        // 
        // envScopeColumn
        // 
        envScopeColumn.HeaderText = "范围";
        envScopeColumn.MinimumWidth = 8;
        envScopeColumn.Name = "envScopeColumn";
        envScopeColumn.ReadOnly = true;
        envScopeColumn.Width = 130;
        // 
        // envNameColumn
        // 
        envNameColumn.HeaderText = "变量名";
        envNameColumn.MinimumWidth = 8;
        envNameColumn.Name = "envNameColumn";
        envNameColumn.ReadOnly = true;
        envNameColumn.Width = 340;
        // 
        // envBackupValueColumn
        // 
        envBackupValueColumn.HeaderText = "备份值";
        envBackupValueColumn.MinimumWidth = 8;
        envBackupValueColumn.Name = "envBackupValueColumn";
        envBackupValueColumn.ReadOnly = true;
        envBackupValueColumn.Width = 440;
        // 
        // envCurrentValueColumn
        // 
        envCurrentValueColumn.HeaderText = "本机当前值";
        envCurrentValueColumn.MinimumWidth = 8;
        envCurrentValueColumn.Name = "envCurrentValueColumn";
        envCurrentValueColumn.ReadOnly = true;
        envCurrentValueColumn.Width = 440;
        // 
        // envStatusColumn
        // 
        envStatusColumn.HeaderText = "状态";
        envStatusColumn.MinimumWidth = 8;
        envStatusColumn.Name = "envStatusColumn";
        envStatusColumn.ReadOnly = true;
        envStatusColumn.Width = 120;
        // 
        // envHintLabel
        // 
        envHintLabel.AutoSize = true;
        envHintLabel.Dock = DockStyle.Fill;
        envHintLabel.Location = new Point(5, 677);
        envHintLabel.Margin = new Padding(5, 0, 5, 0);
        envHintLabel.Name = "envHintLabel";
        envHintLabel.Size = new Size(1491, 37);
        envHintLabel.TabIndex = 3;
        envHintLabel.Text = "提示：只恢复选中的环境变量，不覆盖也不删除未选中的变量；写入系统变量需要管理员权限，恢复后新开的程序生效。";
        envHintLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // helpTabPage
        // 
        helpTabPage.Controls.Add(helpTextBox);
        helpTabPage.Location = new Point(4, 33);
        helpTabPage.Margin = new Padding(5, 4, 5, 4);
        helpTabPage.Name = "helpTabPage";
        helpTabPage.Padding = new Padding(13, 11, 13, 11);
        helpTabPage.Size = new Size(1527, 736);
        helpTabPage.TabIndex = 3;
        helpTabPage.Text = "使用说明";
        helpTabPage.UseVisualStyleBackColor = true;
        // 
        // helpTextBox
        // 
        helpTextBox.BackColor = SystemColors.Window;
        helpTextBox.BorderStyle = BorderStyle.None;
        helpTextBox.Dock = DockStyle.Fill;
        helpTextBox.Location = new Point(13, 11);
        helpTextBox.Margin = new Padding(5, 4, 5, 4);
        helpTextBox.Multiline = true;
        helpTextBox.Name = "helpTextBox";
        helpTextBox.ReadOnly = true;
        helpTextBox.ScrollBars = ScrollBars.Vertical;
        helpTextBox.Size = new Size(1501, 714);
        helpTextBox.TabIndex = 0;
        helpTextBox.Text = resources.GetString("helpTextBox.Text");
        // 
        // progressPanel
        // 
        progressPanel.Controls.Add(progressLayout);
        progressPanel.Dock = DockStyle.Bottom;
        progressPanel.Location = new Point(0, 827);
        progressPanel.Margin = new Padding(5, 4, 5, 4);
        progressPanel.Name = "progressPanel";
        progressPanel.Padding = new Padding(13, 8, 13, 11);
        progressPanel.Size = new Size(1535, 226);
        progressPanel.TabIndex = 2;
        // 
        // progressLayout
        // 
        progressLayout.ColumnCount = 1;
        progressLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        progressLayout.Controls.Add(progressBar, 0, 0);
        progressLayout.Controls.Add(statusLabel, 0, 1);
        progressLayout.Controls.Add(logRichTextBox, 0, 2);
        progressLayout.Controls.Add(logToolPanel, 0, 3);
        progressLayout.Dock = DockStyle.Fill;
        progressLayout.Location = new Point(13, 8);
        progressLayout.Margin = new Padding(5, 4, 5, 4);
        progressLayout.Name = "progressLayout";
        progressLayout.RowCount = 4;
        progressLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 23F));
        progressLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 31F));
        progressLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        progressLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 61F));
        progressLayout.Size = new Size(1509, 207);
        progressLayout.TabIndex = 0;
        // 
        // progressBar
        // 
        progressBar.Dock = DockStyle.Fill;
        progressBar.Location = new Point(5, 4);
        progressBar.Margin = new Padding(5, 4, 5, 4);
        progressBar.Name = "progressBar";
        progressBar.Size = new Size(1499, 15);
        progressBar.TabIndex = 0;
        // 
        // statusLabel
        // 
        statusLabel.AutoSize = true;
        statusLabel.Dock = DockStyle.Fill;
        statusLabel.Location = new Point(5, 23);
        statusLabel.Margin = new Padding(5, 0, 5, 0);
        statusLabel.Name = "statusLabel";
        statusLabel.Size = new Size(1499, 31);
        statusLabel.TabIndex = 1;
        statusLabel.Text = "就绪";
        statusLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // logRichTextBox
        // 
        logRichTextBox.BackColor = SystemColors.Window;
        logRichTextBox.Dock = DockStyle.Fill;
        logRichTextBox.Location = new Point(5, 58);
        logRichTextBox.Margin = new Padding(5, 4, 5, 4);
        logRichTextBox.Name = "logRichTextBox";
        logRichTextBox.ReadOnly = true;
        logRichTextBox.ScrollBars = RichTextBoxScrollBars.Vertical;
        logRichTextBox.Size = new Size(1499, 84);
        logRichTextBox.TabIndex = 2;
        logRichTextBox.Text = "";
        logRichTextBox.WordWrap = false;
        // 
        // logToolPanel
        // 
        logToolPanel.Controls.Add(cancelButton);
        logToolPanel.Controls.Add(clearLogButton);
        logToolPanel.Dock = DockStyle.Fill;
        logToolPanel.Location = new Point(5, 150);
        logToolPanel.Margin = new Padding(5, 4, 5, 4);
        logToolPanel.Name = "logToolPanel";
        logToolPanel.Size = new Size(1499, 53);
        logToolPanel.TabIndex = 3;
        // 
        // cancelButton
        // 
        cancelButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        cancelButton.Location = new Point(1360, 4);
        cancelButton.Margin = new Padding(5, 4, 5, 4);
        cancelButton.Name = "cancelButton";
        cancelButton.Size = new Size(138, 40);
        cancelButton.TabIndex = 1;
        cancelButton.Text = "取消任务";
        cancelButton.UseVisualStyleBackColor = true;
        cancelButton.Click += CancelButton_Click;
        // 
        // clearLogButton
        // 
        clearLogButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        clearLogButton.Location = new Point(1213, 4);
        clearLogButton.Margin = new Padding(5, 4, 5, 4);
        clearLogButton.Name = "clearLogButton";
        clearLogButton.Size = new Size(138, 40);
        clearLogButton.TabIndex = 0;
        clearLogButton.Text = "清空日志";
        clearLogButton.UseVisualStyleBackColor = true;
        clearLogButton.Click += ClearLogButton_Click;
        // 
        // MainForm
        // 
        AutoScaleDimensions = new SizeF(11F, 24F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1535, 1053);
        Controls.Add(mainTabControl);
        Controls.Add(statusPanel);
        Controls.Add(progressPanel);
        Margin = new Padding(5, 4, 5, 4);
        MinimumSize = new Size(1527, 1057);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "IIS 站点一键备份与恢复工具";
        FormClosing += MainForm_FormClosing;
        Load += MainForm_Load;
        statusPanel.ResumeLayout(false);
        statusPanel.PerformLayout();
        mainTabControl.ResumeLayout(false);
        backupTabPage.ResumeLayout(false);
        backupLayout.ResumeLayout(false);
        backupLayout.PerformLayout();
        backupTopGroup.ResumeLayout(false);
        backupTopLayout.ResumeLayout(false);
        backupTopLayout.PerformLayout();
        backupOptionsGroup.ResumeLayout(false);
        backupOptionsFlow.ResumeLayout(false);
        backupOptionsFlow.PerformLayout();
        backupActionPanel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)backupSitesDataGridView).EndInit();
        restoreTabPage.ResumeLayout(false);
        restoreLayout.ResumeLayout(false);
        restoreTopGroup.ResumeLayout(false);
        restoreTopLayout.ResumeLayout(false);
        restoreTopLayout.PerformLayout();
        restoreOptionsGroup.ResumeLayout(false);
        restoreOptionsFlow.ResumeLayout(false);
        restoreOptionsFlow.PerformLayout();
        pathMappingGroup.ResumeLayout(false);
        pathMappingLayout.ResumeLayout(false);
        pathMappingLayout.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)mappingDataGridView).EndInit();
        restoreActionPanel.ResumeLayout(false);
        cleanupGroup.ResumeLayout(false);
        cleanupLayout.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)cleanupDataGridView).EndInit();
        cleanupButtonPanel.ResumeLayout(false);
        envTabPage.ResumeLayout(false);
        envLayout.ResumeLayout(false);
        envLayout.PerformLayout();
        envTopGroup.ResumeLayout(false);
        envTopLayout.ResumeLayout(false);
        envTopLayout.PerformLayout();
        envActionPanel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)envDataGridView).EndInit();
        helpTabPage.ResumeLayout(false);
        helpTabPage.PerformLayout();
        progressPanel.ResumeLayout(false);
        progressLayout.ResumeLayout(false);
        progressLayout.PerformLayout();
        logToolPanel.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.Panel statusPanel;
    private System.Windows.Forms.Label adminLabel;
    private System.Windows.Forms.Button elevateButton;
    private System.Windows.Forms.TabControl mainTabControl;
    private System.Windows.Forms.TabPage backupTabPage;
    private System.Windows.Forms.TableLayoutPanel backupLayout;
    private System.Windows.Forms.GroupBox backupTopGroup;
    private System.Windows.Forms.TableLayoutPanel backupTopLayout;
    private System.Windows.Forms.Label backupDirLabel;
    private System.Windows.Forms.TextBox backupDirTextBox;
    private System.Windows.Forms.Button backupBrowseButton;
    private System.Windows.Forms.Label backupPasswordLabel;
    private System.Windows.Forms.TextBox backupPasswordTextBox;
    private System.Windows.Forms.Label backupConfirmLabel;
    private System.Windows.Forms.TextBox backupConfirmPasswordTextBox;
    private System.Windows.Forms.GroupBox backupOptionsGroup;
    private System.Windows.Forms.FlowLayoutPanel backupOptionsFlow;
    private System.Windows.Forms.CheckBox backupConfigCheckBox;
    private System.Windows.Forms.CheckBox backupCertsCheckBox;
    private System.Windows.Forms.CheckBox backupFilesCheckBox;
    private System.Windows.Forms.Panel backupActionPanel;
    private System.Windows.Forms.Button backupRefreshButton;
    private System.Windows.Forms.Button backupStartButton;
    private System.Windows.Forms.DataGridView backupSitesDataGridView;
    private System.Windows.Forms.Label backupHintLabel;
    private System.Windows.Forms.TabPage restoreTabPage;
    private System.Windows.Forms.TableLayoutPanel restoreLayout;
    private System.Windows.Forms.GroupBox restoreTopGroup;
    private System.Windows.Forms.TableLayoutPanel restoreTopLayout;
    private System.Windows.Forms.Label restoreDirLabel;
    private System.Windows.Forms.TextBox restoreDirTextBox;
    private System.Windows.Forms.Button restoreBrowseButton;
    private System.Windows.Forms.Label restorePasswordLabel;
    private System.Windows.Forms.TextBox restorePasswordTextBox;
    private System.Windows.Forms.GroupBox restoreOptionsGroup;
    private System.Windows.Forms.FlowLayoutPanel restoreOptionsFlow;
    private System.Windows.Forms.CheckBox restoreConfigCheckBox;
    private System.Windows.Forms.CheckBox restoreCertsCheckBox;
    private System.Windows.Forms.CheckBox restoreFilesCheckBox;
    private System.Windows.Forms.CheckBox restoreRebindCheckBox;
    private System.Windows.Forms.GroupBox pathMappingGroup;
    private System.Windows.Forms.TableLayoutPanel pathMappingLayout;
    private System.Windows.Forms.Label oldPrefixLabel;
    private System.Windows.Forms.TextBox oldPrefixTextBox;
    private System.Windows.Forms.Label newPrefixLabel;
    private System.Windows.Forms.TextBox newPrefixTextBox;
    private System.Windows.Forms.Button addMappingButton;
    private System.Windows.Forms.DataGridView mappingDataGridView;
    private System.Windows.Forms.Button removeMappingButton;
    private System.Windows.Forms.Panel restoreActionPanel;
    private System.Windows.Forms.Button restoreStartButton;
    private System.Windows.Forms.GroupBox cleanupGroup;
    private System.Windows.Forms.TableLayoutPanel cleanupLayout;
    private System.Windows.Forms.DataGridView cleanupDataGridView;
    private System.Windows.Forms.DataGridViewTextBoxColumn cleanupTypeColumn;
    private System.Windows.Forms.DataGridViewTextBoxColumn cleanupNameColumn;
    private System.Windows.Forms.DataGridViewTextBoxColumn cleanupPathColumn;
    private System.Windows.Forms.DataGridViewTextBoxColumn cleanupBindingsColumn;
    private System.Windows.Forms.Panel cleanupButtonPanel;
    private System.Windows.Forms.Button cleanupSelectAllButton;
    private System.Windows.Forms.Button cleanupRefreshButton;
    private System.Windows.Forms.Button cleanupDeleteButton;
    private System.Windows.Forms.TabPage envTabPage;
    private System.Windows.Forms.TableLayoutPanel envLayout;
    private System.Windows.Forms.GroupBox envTopGroup;
    private System.Windows.Forms.TableLayoutPanel envTopLayout;
    private System.Windows.Forms.Label envDirLabel;
    private System.Windows.Forms.TextBox envDirTextBox;
    private System.Windows.Forms.Button envBrowseButton;
    private System.Windows.Forms.Button envLoadButton;
    private System.Windows.Forms.Panel envActionPanel;
    private System.Windows.Forms.Button envSelectAllButton;
    private System.Windows.Forms.Button envRestoreButton;
    private System.Windows.Forms.DataGridView envDataGridView;
    private System.Windows.Forms.DataGridViewTextBoxColumn envScopeColumn;
    private System.Windows.Forms.DataGridViewTextBoxColumn envNameColumn;
    private System.Windows.Forms.DataGridViewTextBoxColumn envBackupValueColumn;
    private System.Windows.Forms.DataGridViewTextBoxColumn envCurrentValueColumn;
    private System.Windows.Forms.DataGridViewTextBoxColumn envStatusColumn;
    private System.Windows.Forms.Label envHintLabel;
    private System.Windows.Forms.TabPage helpTabPage;
    private System.Windows.Forms.TextBox helpTextBox;
    private System.Windows.Forms.Panel progressPanel;
    private System.Windows.Forms.TableLayoutPanel progressLayout;
    private System.Windows.Forms.ProgressBar progressBar;
    private System.Windows.Forms.Label statusLabel;
    private System.Windows.Forms.RichTextBox logRichTextBox;
    private System.Windows.Forms.Panel logToolPanel;
    private System.Windows.Forms.Button clearLogButton;
    private System.Windows.Forms.Button cancelButton;
    private System.Windows.Forms.DataGridViewTextBoxColumn siteNameColumn;
    private System.Windows.Forms.DataGridViewTextBoxColumn sitePathColumn;
    private System.Windows.Forms.DataGridViewTextBoxColumn appPoolColumn;
    private System.Windows.Forms.DataGridViewTextBoxColumn bindingsColumn;
    private System.Windows.Forms.DataGridViewTextBoxColumn certColumn;
    private System.Windows.Forms.DataGridViewTextBoxColumn mappingOldColumn;
    private System.Windows.Forms.DataGridViewTextBoxColumn mappingNewColumn;
}
