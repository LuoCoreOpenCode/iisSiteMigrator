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
        statusPanel.Name = "statusPanel";
        statusPanel.Padding = new Padding(12, 6, 12, 6);
        statusPanel.Size = new Size(977, 38);
        statusPanel.TabIndex = 0;
        // 
        // adminLabel
        // 
        adminLabel.AutoSize = true;
        adminLabel.Dock = DockStyle.Fill;
        adminLabel.Location = new Point(12, 6);
        adminLabel.Name = "adminLabel";
        adminLabel.Size = new Size(136, 17);
        adminLabel.TabIndex = 0;
        adminLabel.Text = "正在检测管理员权限……";
        adminLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // elevateButton
        // 
        elevateButton.Dock = DockStyle.Right;
        elevateButton.Location = new Point(869, 6);
        elevateButton.Name = "elevateButton";
        elevateButton.Size = new Size(96, 26);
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
        mainTabControl.Location = new Point(0, 38);
        mainTabControl.Name = "mainTabControl";
        mainTabControl.SelectedIndex = 0;
        mainTabControl.Size = new Size(977, 548);
        mainTabControl.TabIndex = 1;
        // 
        // backupTabPage
        // 
        backupTabPage.Controls.Add(backupLayout);
        backupTabPage.Location = new Point(4, 26);
        backupTabPage.Name = "backupTabPage";
        backupTabPage.Padding = new Padding(8, 8, 8, 8);
        backupTabPage.Size = new Size(969, 518);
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
        backupLayout.Location = new Point(8, 8);
        backupLayout.Name = "backupLayout";
        backupLayout.RowCount = 5;
        backupLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 138F));
        backupLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 68F));
        backupLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        backupLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        backupLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
        backupLayout.Size = new Size(953, 502);
        backupLayout.TabIndex = 0;
        // 
        // backupTopGroup
        // 
        backupTopGroup.Controls.Add(backupTopLayout);
        backupTopGroup.Dock = DockStyle.Fill;
        backupTopGroup.Location = new Point(3, 3);
        backupTopGroup.Name = "backupTopGroup";
        backupTopGroup.Size = new Size(947, 132);
        backupTopGroup.TabIndex = 0;
        backupTopGroup.TabStop = false;
        backupTopGroup.Text = "备份路径与证书密码";
        // 
        // backupTopLayout
        // 
        backupTopLayout.ColumnCount = 3;
        backupTopLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 104F));
        backupTopLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        backupTopLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 96F));
        backupTopLayout.Controls.Add(backupDirLabel, 0, 0);
        backupTopLayout.Controls.Add(backupDirTextBox, 1, 0);
        backupTopLayout.Controls.Add(backupBrowseButton, 2, 0);
        backupTopLayout.Controls.Add(backupPasswordLabel, 0, 1);
        backupTopLayout.Controls.Add(backupPasswordTextBox, 1, 1);
        backupTopLayout.Controls.Add(backupConfirmLabel, 0, 2);
        backupTopLayout.Controls.Add(backupConfirmPasswordTextBox, 1, 2);
        backupTopLayout.Dock = DockStyle.Fill;
        backupTopLayout.Location = new Point(3, 19);
        backupTopLayout.Name = "backupTopLayout";
        backupTopLayout.RowCount = 3;
        backupTopLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
        backupTopLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
        backupTopLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 33.34F));
        backupTopLayout.Size = new Size(941, 110);
        backupTopLayout.TabIndex = 0;
        // 
        // backupDirLabel
        // 
        backupDirLabel.AutoSize = true;
        backupDirLabel.Dock = DockStyle.Fill;
        backupDirLabel.Location = new Point(3, 0);
        backupDirLabel.Name = "backupDirLabel";
        backupDirLabel.Size = new Size(98, 36);
        backupDirLabel.TabIndex = 0;
        backupDirLabel.Text = "备份目录：";
        backupDirLabel.TextAlign = ContentAlignment.MiddleRight;
        // 
        // backupDirTextBox
        // 
        backupDirTextBox.Dock = DockStyle.Fill;
        backupDirTextBox.Location = new Point(107, 3);
        backupDirTextBox.Name = "backupDirTextBox";
        backupDirTextBox.Size = new Size(735, 23);
        backupDirTextBox.TabIndex = 1;
        // 
        // backupBrowseButton
        // 
        backupBrowseButton.Dock = DockStyle.Fill;
        backupBrowseButton.Location = new Point(848, 3);
        backupBrowseButton.Name = "backupBrowseButton";
        backupBrowseButton.Size = new Size(90, 30);
        backupBrowseButton.TabIndex = 2;
        backupBrowseButton.Text = "浏览…";
        backupBrowseButton.UseVisualStyleBackColor = true;
        backupBrowseButton.Click += BackupBrowseButton_Click;
        // 
        // backupPasswordLabel
        // 
        backupPasswordLabel.AutoSize = true;
        backupPasswordLabel.Dock = DockStyle.Fill;
        backupPasswordLabel.Location = new Point(3, 36);
        backupPasswordLabel.Name = "backupPasswordLabel";
        backupPasswordLabel.Size = new Size(98, 36);
        backupPasswordLabel.TabIndex = 3;
        backupPasswordLabel.Text = "PFX 密码：";
        backupPasswordLabel.TextAlign = ContentAlignment.MiddleRight;
        // 
        // backupPasswordTextBox
        // 
        backupPasswordTextBox.Dock = DockStyle.Fill;
        backupPasswordTextBox.Location = new Point(107, 39);
        backupPasswordTextBox.Name = "backupPasswordTextBox";
        backupPasswordTextBox.PasswordChar = '*';
        backupPasswordTextBox.Size = new Size(735, 23);
        backupPasswordTextBox.TabIndex = 4;
        // 
        // backupConfirmLabel
        // 
        backupConfirmLabel.AutoSize = true;
        backupConfirmLabel.Dock = DockStyle.Fill;
        backupConfirmLabel.Location = new Point(3, 72);
        backupConfirmLabel.Name = "backupConfirmLabel";
        backupConfirmLabel.Size = new Size(98, 38);
        backupConfirmLabel.TabIndex = 5;
        backupConfirmLabel.Text = "确认密码：";
        backupConfirmLabel.TextAlign = ContentAlignment.MiddleRight;
        // 
        // backupConfirmPasswordTextBox
        // 
        backupConfirmPasswordTextBox.Dock = DockStyle.Fill;
        backupConfirmPasswordTextBox.Location = new Point(107, 75);
        backupConfirmPasswordTextBox.Name = "backupConfirmPasswordTextBox";
        backupConfirmPasswordTextBox.PasswordChar = '*';
        backupConfirmPasswordTextBox.Size = new Size(735, 23);
        backupConfirmPasswordTextBox.TabIndex = 6;
        // 
        // backupOptionsGroup
        // 
        backupOptionsGroup.Controls.Add(backupOptionsFlow);
        backupOptionsGroup.Dock = DockStyle.Fill;
        backupOptionsGroup.Location = new Point(3, 141);
        backupOptionsGroup.Name = "backupOptionsGroup";
        backupOptionsGroup.Size = new Size(947, 62);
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
        backupOptionsFlow.Location = new Point(3, 19);
        backupOptionsFlow.Name = "backupOptionsFlow";
        backupOptionsFlow.Padding = new Padding(8, 6, 8, 0);
        backupOptionsFlow.Size = new Size(941, 40);
        backupOptionsFlow.TabIndex = 0;
        // 
        // backupConfigCheckBox
        // 
        backupConfigCheckBox.AutoSize = true;
        backupConfigCheckBox.Checked = true;
        backupConfigCheckBox.CheckState = CheckState.Checked;
        backupConfigCheckBox.Location = new Point(11, 9);
        backupConfigCheckBox.Name = "backupConfigCheckBox";
        backupConfigCheckBox.Size = new Size(170, 21);
        backupConfigCheckBox.TabIndex = 0;
        backupConfigCheckBox.Text = "IIS 配置（appcmd 备份）";
        backupConfigCheckBox.UseVisualStyleBackColor = true;
        // 
        // backupCertsCheckBox
        // 
        backupCertsCheckBox.AutoSize = true;
        backupCertsCheckBox.Checked = true;
        backupCertsCheckBox.CheckState = CheckState.Checked;
        backupCertsCheckBox.Location = new Point(187, 9);
        backupCertsCheckBox.Name = "backupCertsCheckBox";
        backupCertsCheckBox.Size = new Size(160, 21);
        backupCertsCheckBox.TabIndex = 1;
        backupCertsCheckBox.Text = "SSL 证书（含私钥 PFX）";
        backupCertsCheckBox.UseVisualStyleBackColor = true;
        // 
        // backupFilesCheckBox
        // 
        backupFilesCheckBox.AutoSize = true;
        backupFilesCheckBox.Checked = true;
        backupFilesCheckBox.CheckState = CheckState.Checked;
        backupFilesCheckBox.Location = new Point(353, 9);
        backupFilesCheckBox.Name = "backupFilesCheckBox";
        backupFilesCheckBox.Size = new Size(99, 21);
        backupFilesCheckBox.TabIndex = 2;
        backupFilesCheckBox.Text = "站点物理文件";
        backupFilesCheckBox.UseVisualStyleBackColor = true;
        // 
        // backupActionPanel
        // 
        backupActionPanel.Controls.Add(backupStartButton);
        backupActionPanel.Controls.Add(backupRefreshButton);
        backupActionPanel.Dock = DockStyle.Fill;
        backupActionPanel.Location = new Point(3, 209);
        backupActionPanel.Name = "backupActionPanel";
        backupActionPanel.Size = new Size(947, 38);
        backupActionPanel.TabIndex = 2;
        // 
        // backupStartButton
        // 
        backupStartButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        backupStartButton.Location = new Point(823, 4);
        backupStartButton.Name = "backupStartButton";
        backupStartButton.Size = new Size(124, 30);
        backupStartButton.TabIndex = 1;
        backupStartButton.Text = "开始备份";
        backupStartButton.UseVisualStyleBackColor = true;
        backupStartButton.Click += BackupStartButton_Click;
        // 
        // backupRefreshButton
        // 
        backupRefreshButton.Location = new Point(0, 4);
        backupRefreshButton.Name = "backupRefreshButton";
        backupRefreshButton.Size = new Size(120, 30);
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
        backupSitesDataGridView.Location = new Point(3, 253);
        backupSitesDataGridView.Name = "backupSitesDataGridView";
        backupSitesDataGridView.ReadOnly = true;
        backupSitesDataGridView.RowHeadersVisible = false;
        backupSitesDataGridView.RowHeadersWidth = 62;
        backupSitesDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        backupSitesDataGridView.Size = new Size(947, 220);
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
        backupHintLabel.Location = new Point(3, 476);
        backupHintLabel.Name = "backupHintLabel";
        backupHintLabel.Size = new Size(947, 26);
        backupHintLabel.TabIndex = 4;
        backupHintLabel.Text = "提示：备份目录请放在站点目录之外（例如 D:\\IISBackup）；PFX 密码在恢复时必须一致。";
        backupHintLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // restoreTabPage
        // 
        restoreTabPage.Controls.Add(restoreLayout);
        restoreTabPage.Location = new Point(4, 26);
        restoreTabPage.Name = "restoreTabPage";
        restoreTabPage.Padding = new Padding(8, 8, 8, 8);
        restoreTabPage.Size = new Size(969, 518);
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
        restoreLayout.Location = new Point(8, 8);
        restoreLayout.Name = "restoreLayout";
        restoreLayout.RowCount = 5;
        restoreLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 108F));
        restoreLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 68F));
        restoreLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 146F));
        restoreLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        restoreLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        restoreLayout.Size = new Size(953, 502);
        restoreLayout.TabIndex = 0;
        // 
        // restoreTopGroup
        // 
        restoreTopGroup.Controls.Add(restoreTopLayout);
        restoreTopGroup.Dock = DockStyle.Fill;
        restoreTopGroup.Location = new Point(3, 3);
        restoreTopGroup.Name = "restoreTopGroup";
        restoreTopGroup.Size = new Size(947, 102);
        restoreTopGroup.TabIndex = 0;
        restoreTopGroup.TabStop = false;
        restoreTopGroup.Text = "备份目录与证书密码";
        // 
        // restoreTopLayout
        // 
        restoreTopLayout.ColumnCount = 3;
        restoreTopLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 104F));
        restoreTopLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        restoreTopLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 96F));
        restoreTopLayout.Controls.Add(restoreDirLabel, 0, 0);
        restoreTopLayout.Controls.Add(restoreDirTextBox, 1, 0);
        restoreTopLayout.Controls.Add(restoreBrowseButton, 2, 0);
        restoreTopLayout.Controls.Add(restorePasswordLabel, 0, 1);
        restoreTopLayout.Controls.Add(restorePasswordTextBox, 1, 1);
        restoreTopLayout.Dock = DockStyle.Fill;
        restoreTopLayout.Location = new Point(3, 19);
        restoreTopLayout.Name = "restoreTopLayout";
        restoreTopLayout.RowCount = 2;
        restoreTopLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        restoreTopLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        restoreTopLayout.Size = new Size(941, 80);
        restoreTopLayout.TabIndex = 0;
        // 
        // restoreDirLabel
        // 
        restoreDirLabel.AutoSize = true;
        restoreDirLabel.Dock = DockStyle.Fill;
        restoreDirLabel.Location = new Point(3, 0);
        restoreDirLabel.Name = "restoreDirLabel";
        restoreDirLabel.Size = new Size(98, 40);
        restoreDirLabel.TabIndex = 0;
        restoreDirLabel.Text = "备份目录：";
        restoreDirLabel.TextAlign = ContentAlignment.MiddleRight;
        // 
        // restoreDirTextBox
        // 
        restoreDirTextBox.Dock = DockStyle.Fill;
        restoreDirTextBox.Location = new Point(107, 3);
        restoreDirTextBox.Name = "restoreDirTextBox";
        restoreDirTextBox.Size = new Size(735, 23);
        restoreDirTextBox.TabIndex = 1;
        // 
        // restoreBrowseButton
        // 
        restoreBrowseButton.Dock = DockStyle.Fill;
        restoreBrowseButton.Location = new Point(848, 3);
        restoreBrowseButton.Name = "restoreBrowseButton";
        restoreBrowseButton.Size = new Size(90, 34);
        restoreBrowseButton.TabIndex = 2;
        restoreBrowseButton.Text = "浏览…";
        restoreBrowseButton.UseVisualStyleBackColor = true;
        restoreBrowseButton.Click += RestoreBrowseButton_Click;
        // 
        // restorePasswordLabel
        // 
        restorePasswordLabel.AutoSize = true;
        restorePasswordLabel.Dock = DockStyle.Fill;
        restorePasswordLabel.Location = new Point(3, 40);
        restorePasswordLabel.Name = "restorePasswordLabel";
        restorePasswordLabel.Size = new Size(98, 40);
        restorePasswordLabel.TabIndex = 3;
        restorePasswordLabel.Text = "PFX 密码：";
        restorePasswordLabel.TextAlign = ContentAlignment.MiddleRight;
        // 
        // restorePasswordTextBox
        // 
        restorePasswordTextBox.Dock = DockStyle.Fill;
        restorePasswordTextBox.Location = new Point(107, 43);
        restorePasswordTextBox.Name = "restorePasswordTextBox";
        restorePasswordTextBox.PasswordChar = '*';
        restorePasswordTextBox.Size = new Size(735, 23);
        restorePasswordTextBox.TabIndex = 4;
        // 
        // restoreOptionsGroup
        // 
        restoreOptionsGroup.Controls.Add(restoreOptionsFlow);
        restoreOptionsGroup.Dock = DockStyle.Fill;
        restoreOptionsGroup.Location = new Point(3, 111);
        restoreOptionsGroup.Name = "restoreOptionsGroup";
        restoreOptionsGroup.Size = new Size(947, 62);
        restoreOptionsGroup.TabIndex = 1;
        restoreOptionsGroup.TabStop = false;
        restoreOptionsGroup.Text = "恢复内容";
        // 
        // restoreOptionsFlow
        // 
        restoreOptionsFlow.Controls.Add(restoreCertsCheckBox);
        restoreOptionsFlow.Controls.Add(restoreFilesCheckBox);
        restoreOptionsFlow.Controls.Add(restoreRebindCheckBox);
        restoreOptionsFlow.Dock = DockStyle.Fill;
        restoreOptionsFlow.Location = new Point(3, 19);
        restoreOptionsFlow.Name = "restoreOptionsFlow";
        restoreOptionsFlow.Padding = new Padding(8, 6, 8, 0);
        restoreOptionsFlow.Size = new Size(941, 40);
        restoreOptionsFlow.TabIndex = 0;
        // 
        // restoreCertsCheckBox
        // 
        restoreCertsCheckBox.AutoSize = true;
        restoreCertsCheckBox.Checked = true;
        restoreCertsCheckBox.CheckState = CheckState.Checked;
        restoreCertsCheckBox.Location = new Point(11, 9);
        restoreCertsCheckBox.Name = "restoreCertsCheckBox";
        restoreCertsCheckBox.Size = new Size(103, 21);
        restoreCertsCheckBox.TabIndex = 0;
        restoreCertsCheckBox.Text = "导入 SSL 证书";
        restoreCertsCheckBox.UseVisualStyleBackColor = true;
        // 
        // restoreFilesCheckBox
        // 
        restoreFilesCheckBox.AutoSize = true;
        restoreFilesCheckBox.Checked = true;
        restoreFilesCheckBox.CheckState = CheckState.Checked;
        restoreFilesCheckBox.Location = new Point(344, 9);
        restoreFilesCheckBox.Name = "restoreFilesCheckBox";
        restoreFilesCheckBox.Size = new Size(99, 21);
        restoreFilesCheckBox.TabIndex = 2;
        restoreFilesCheckBox.Text = "还原站点文件";
        restoreFilesCheckBox.UseVisualStyleBackColor = true;
        // 
        // restoreRebindCheckBox
        // 
        restoreRebindCheckBox.AutoSize = true;
        restoreRebindCheckBox.Checked = true;
        restoreRebindCheckBox.CheckState = CheckState.Checked;
        restoreRebindCheckBox.Location = new Point(449, 9);
        restoreRebindCheckBox.Name = "restoreRebindCheckBox";
        restoreRebindCheckBox.Size = new Size(144, 21);
        restoreRebindCheckBox.TabIndex = 3;
        restoreRebindCheckBox.Text = "重新绑定 HTTPS 证书";
        restoreRebindCheckBox.UseVisualStyleBackColor = true;
        // 
        // pathMappingGroup
        // 
        pathMappingGroup.Controls.Add(pathMappingLayout);
        pathMappingGroup.Dock = DockStyle.Fill;
        pathMappingGroup.Location = new Point(3, 179);
        pathMappingGroup.Name = "pathMappingGroup";
        pathMappingGroup.Size = new Size(947, 140);
        pathMappingGroup.TabIndex = 2;
        pathMappingGroup.TabStop = false;
        pathMappingGroup.Text = "物理路径前缀映射（仅在新旧服务器盘符或目录不同时填写）";
        // 
        // pathMappingLayout
        // 
        pathMappingLayout.ColumnCount = 5;
        pathMappingLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 92F));
        pathMappingLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pathMappingLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 92F));
        pathMappingLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pathMappingLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 101F));
        pathMappingLayout.Controls.Add(oldPrefixLabel, 0, 0);
        pathMappingLayout.Controls.Add(oldPrefixTextBox, 1, 0);
        pathMappingLayout.Controls.Add(newPrefixLabel, 2, 0);
        pathMappingLayout.Controls.Add(newPrefixTextBox, 3, 0);
        pathMappingLayout.Controls.Add(addMappingButton, 4, 0);
        pathMappingLayout.Controls.Add(mappingDataGridView, 0, 1);
        pathMappingLayout.Controls.Add(removeMappingButton, 4, 1);
        pathMappingLayout.Dock = DockStyle.Fill;
        pathMappingLayout.Location = new Point(3, 19);
        pathMappingLayout.Name = "pathMappingLayout";
        pathMappingLayout.RowCount = 2;
        pathMappingLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        pathMappingLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        pathMappingLayout.Size = new Size(941, 118);
        pathMappingLayout.TabIndex = 0;
        // 
        // oldPrefixLabel
        // 
        oldPrefixLabel.AutoSize = true;
        oldPrefixLabel.Dock = DockStyle.Fill;
        oldPrefixLabel.Location = new Point(3, 0);
        oldPrefixLabel.Name = "oldPrefixLabel";
        oldPrefixLabel.Size = new Size(86, 34);
        oldPrefixLabel.TabIndex = 0;
        oldPrefixLabel.Text = "原路径前缀：";
        oldPrefixLabel.TextAlign = ContentAlignment.MiddleRight;
        // 
        // oldPrefixTextBox
        // 
        oldPrefixTextBox.Dock = DockStyle.Fill;
        oldPrefixTextBox.Location = new Point(95, 3);
        oldPrefixTextBox.Name = "oldPrefixTextBox";
        oldPrefixTextBox.Size = new Size(322, 23);
        oldPrefixTextBox.TabIndex = 1;
        // 
        // newPrefixLabel
        // 
        newPrefixLabel.AutoSize = true;
        newPrefixLabel.Dock = DockStyle.Fill;
        newPrefixLabel.Location = new Point(423, 0);
        newPrefixLabel.Name = "newPrefixLabel";
        newPrefixLabel.Size = new Size(86, 34);
        newPrefixLabel.TabIndex = 2;
        newPrefixLabel.Text = "新路径前缀：";
        newPrefixLabel.TextAlign = ContentAlignment.MiddleRight;
        // 
        // newPrefixTextBox
        // 
        newPrefixTextBox.Dock = DockStyle.Fill;
        newPrefixTextBox.Location = new Point(515, 3);
        newPrefixTextBox.Name = "newPrefixTextBox";
        newPrefixTextBox.Size = new Size(322, 23);
        newPrefixTextBox.TabIndex = 3;
        // 
        // addMappingButton
        // 
        addMappingButton.Dock = DockStyle.Fill;
        addMappingButton.Location = new Point(843, 3);
        addMappingButton.Name = "addMappingButton";
        addMappingButton.Size = new Size(95, 28);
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
        mappingDataGridView.Location = new Point(3, 37);
        mappingDataGridView.Name = "mappingDataGridView";
        mappingDataGridView.ReadOnly = true;
        mappingDataGridView.RowHeadersVisible = false;
        mappingDataGridView.RowHeadersWidth = 62;
        mappingDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        mappingDataGridView.Size = new Size(834, 78);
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
        removeMappingButton.Location = new Point(843, 37);
        removeMappingButton.Name = "removeMappingButton";
        removeMappingButton.Size = new Size(95, 78);
        removeMappingButton.TabIndex = 6;
        removeMappingButton.Text = "删除选中";
        removeMappingButton.UseVisualStyleBackColor = true;
        removeMappingButton.Click += RemoveMappingButton_Click;
        // 
        // restoreActionPanel
        // 
        restoreActionPanel.Controls.Add(restoreStartButton);
        restoreActionPanel.Dock = DockStyle.Fill;
        restoreActionPanel.Location = new Point(3, 325);
        restoreActionPanel.Name = "restoreActionPanel";
        restoreActionPanel.Size = new Size(947, 38);
        restoreActionPanel.TabIndex = 3;
        // 
        // restoreStartButton
        // 
        restoreStartButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        restoreStartButton.Location = new Point(823, 4);
        restoreStartButton.Name = "restoreStartButton";
        restoreStartButton.Size = new Size(124, 30);
        restoreStartButton.TabIndex = 0;
        restoreStartButton.Text = "开始恢复";
        restoreStartButton.UseVisualStyleBackColor = true;
        restoreStartButton.Click += RestoreStartButton_Click;
        // 
        // cleanupGroup
        // 
        cleanupGroup.Controls.Add(cleanupLayout);
        cleanupGroup.Dock = DockStyle.Fill;
        cleanupGroup.Location = new Point(3, 369);
        cleanupGroup.Name = "cleanupGroup";
        cleanupGroup.Size = new Size(947, 130);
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
        cleanupLayout.Location = new Point(3, 19);
        cleanupLayout.Name = "cleanupLayout";
        cleanupLayout.RowCount = 2;
        cleanupLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        cleanupLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        cleanupLayout.Size = new Size(941, 108);
        cleanupLayout.TabIndex = 0;
        // 
        // cleanupDataGridView
        // 
        cleanupDataGridView.AllowUserToAddRows = false;
        cleanupDataGridView.AllowUserToDeleteRows = false;
        cleanupDataGridView.ColumnHeadersHeight = 34;
        cleanupDataGridView.Columns.AddRange(new DataGridViewColumn[] { cleanupTypeColumn, cleanupNameColumn, cleanupPathColumn, cleanupBindingsColumn });
        cleanupDataGridView.Dock = DockStyle.Fill;
        cleanupDataGridView.Location = new Point(3, 3);
        cleanupDataGridView.Name = "cleanupDataGridView";
        cleanupDataGridView.ReadOnly = true;
        cleanupDataGridView.RowHeadersVisible = false;
        cleanupDataGridView.RowHeadersWidth = 62;
        cleanupDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        cleanupDataGridView.Size = new Size(935, 68);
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
        cleanupButtonPanel.Location = new Point(3, 77);
        cleanupButtonPanel.Name = "cleanupButtonPanel";
        cleanupButtonPanel.Size = new Size(935, 28);
        cleanupButtonPanel.TabIndex = 1;
        // 
        // cleanupDeleteButton
        // 
        cleanupDeleteButton.Location = new Point(823, 0);
        cleanupDeleteButton.Name = "cleanupDeleteButton";
        cleanupDeleteButton.Size = new Size(112, 28);
        cleanupDeleteButton.TabIndex = 2;
        cleanupDeleteButton.Text = "删除选中项";
        cleanupDeleteButton.UseVisualStyleBackColor = true;
        cleanupDeleteButton.Click += CleanupDeleteButton_Click;
        // 
        // cleanupSelectAllButton
        // 
        cleanupSelectAllButton.Location = new Point(102, 0);
        cleanupSelectAllButton.Name = "cleanupSelectAllButton";
        cleanupSelectAllButton.Size = new Size(96, 28);
        cleanupSelectAllButton.TabIndex = 1;
        cleanupSelectAllButton.Text = "全选";
        cleanupSelectAllButton.UseVisualStyleBackColor = true;
        cleanupSelectAllButton.Click += CleanupSelectAllButton_Click;
        // 
        // cleanupRefreshButton
        // 
        cleanupRefreshButton.Location = new Point(0, 0);
        cleanupRefreshButton.Name = "cleanupRefreshButton";
        cleanupRefreshButton.Size = new Size(96, 28);
        cleanupRefreshButton.TabIndex = 0;
        cleanupRefreshButton.Text = "刷新列表";
        cleanupRefreshButton.UseVisualStyleBackColor = true;
        cleanupRefreshButton.Click += CleanupRefreshButton_Click;
        // 
        // envTabPage
        // 
        envTabPage.Controls.Add(envLayout);
        envTabPage.Location = new Point(4, 26);
        envTabPage.Name = "envTabPage";
        envTabPage.Padding = new Padding(8, 8, 8, 8);
        envTabPage.Size = new Size(969, 518);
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
        envLayout.Location = new Point(8, 8);
        envLayout.Margin = new Padding(0);
        envLayout.Name = "envLayout";
        envLayout.RowCount = 4;
        envLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 89F));
        envLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        envLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        envLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
        envLayout.Size = new Size(953, 502);
        envLayout.TabIndex = 0;
        // 
        // envTopGroup
        // 
        envTopGroup.Controls.Add(envTopLayout);
        envTopGroup.Dock = DockStyle.Fill;
        envTopGroup.Location = new Point(3, 3);
        envTopGroup.Name = "envTopGroup";
        envTopGroup.Size = new Size(947, 83);
        envTopGroup.TabIndex = 0;
        envTopGroup.TabStop = false;
        envTopGroup.Text = "从备份目录的 env.txt 读取环境变量";
        // 
        // envTopLayout
        // 
        envTopLayout.ColumnCount = 3;
        envTopLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 104F));
        envTopLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        envTopLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 96F));
        envTopLayout.Controls.Add(envDirLabel, 0, 0);
        envTopLayout.Controls.Add(envDirTextBox, 1, 0);
        envTopLayout.Controls.Add(envBrowseButton, 2, 0);
        envTopLayout.Controls.Add(envLoadButton, 2, 1);
        envTopLayout.Dock = DockStyle.Fill;
        envTopLayout.Location = new Point(3, 19);
        envTopLayout.Name = "envTopLayout";
        envTopLayout.RowCount = 2;
        envTopLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        envTopLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        envTopLayout.Size = new Size(941, 61);
        envTopLayout.TabIndex = 0;
        // 
        // envDirLabel
        // 
        envDirLabel.AutoSize = true;
        envDirLabel.Dock = DockStyle.Fill;
        envDirLabel.Location = new Point(3, 0);
        envDirLabel.Name = "envDirLabel";
        envDirLabel.Size = new Size(98, 30);
        envDirLabel.TabIndex = 0;
        envDirLabel.Text = "备份目录：";
        envDirLabel.TextAlign = ContentAlignment.MiddleRight;
        // 
        // envDirTextBox
        // 
        envDirTextBox.Dock = DockStyle.Fill;
        envDirTextBox.Location = new Point(107, 3);
        envDirTextBox.Name = "envDirTextBox";
        envDirTextBox.Size = new Size(735, 23);
        envDirTextBox.TabIndex = 1;
        // 
        // envBrowseButton
        // 
        envBrowseButton.Dock = DockStyle.Fill;
        envBrowseButton.Location = new Point(848, 3);
        envBrowseButton.Name = "envBrowseButton";
        envBrowseButton.Size = new Size(90, 24);
        envBrowseButton.TabIndex = 2;
        envBrowseButton.Text = "浏览…";
        envBrowseButton.UseVisualStyleBackColor = true;
        envBrowseButton.Click += EnvBrowseButton_Click;
        // 
        // envLoadButton
        // 
        envLoadButton.Dock = DockStyle.Fill;
        envLoadButton.Location = new Point(848, 33);
        envLoadButton.Name = "envLoadButton";
        envLoadButton.Size = new Size(90, 25);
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
        envActionPanel.Location = new Point(3, 92);
        envActionPanel.Name = "envActionPanel";
        envActionPanel.Size = new Size(947, 38);
        envActionPanel.TabIndex = 1;
        // 
        // envSelectAllButton
        // 
        envSelectAllButton.Location = new Point(0, 4);
        envSelectAllButton.Name = "envSelectAllButton";
        envSelectAllButton.Size = new Size(96, 28);
        envSelectAllButton.TabIndex = 0;
        envSelectAllButton.Text = "全选";
        envSelectAllButton.UseVisualStyleBackColor = true;
        envSelectAllButton.Click += EnvSelectAllButton_Click;
        // 
        // envRestoreButton
        // 
        envRestoreButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        envRestoreButton.Location = new Point(839, 4);
        envRestoreButton.Name = "envRestoreButton";
        envRestoreButton.Size = new Size(108, 28);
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
        envDataGridView.Location = new Point(3, 136);
        envDataGridView.Name = "envDataGridView";
        envDataGridView.ReadOnly = true;
        envDataGridView.RowHeadersVisible = false;
        envDataGridView.RowHeadersWidth = 62;
        envDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        envDataGridView.Size = new Size(947, 337);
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
        envHintLabel.Location = new Point(3, 476);
        envHintLabel.Name = "envHintLabel";
        envHintLabel.Size = new Size(947, 26);
        envHintLabel.TabIndex = 3;
        envHintLabel.Text = "提示：只恢复选中的环境变量，不覆盖也不删除未选中的变量；写入系统变量需要管理员权限，恢复后新开的程序生效。";
        envHintLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // helpTabPage
        // 
        helpTabPage.Controls.Add(helpTextBox);
        helpTabPage.Location = new Point(4, 26);
        helpTabPage.Name = "helpTabPage";
        helpTabPage.Padding = new Padding(8, 8, 8, 8);
        helpTabPage.Size = new Size(969, 518);
        helpTabPage.TabIndex = 3;
        helpTabPage.Text = "使用说明";
        helpTabPage.UseVisualStyleBackColor = true;
        // 
        // helpTextBox
        // 
        helpTextBox.BackColor = SystemColors.Window;
        helpTextBox.BorderStyle = BorderStyle.None;
        helpTextBox.Dock = DockStyle.Fill;
        helpTextBox.Location = new Point(8, 8);
        helpTextBox.Multiline = true;
        helpTextBox.Name = "helpTextBox";
        helpTextBox.ReadOnly = true;
        helpTextBox.ScrollBars = ScrollBars.Vertical;
        helpTextBox.Size = new Size(953, 502);
        helpTextBox.TabIndex = 0;
        helpTextBox.Text = resources.GetString("helpTextBox.Text");
        // 
        // progressPanel
        // 
        progressPanel.Controls.Add(progressLayout);
        progressPanel.Dock = DockStyle.Bottom;
        progressPanel.Location = new Point(0, 586);
        progressPanel.Name = "progressPanel";
        progressPanel.Padding = new Padding(8, 6, 8, 8);
        progressPanel.Size = new Size(977, 160);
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
        progressLayout.Location = new Point(8, 6);
        progressLayout.Name = "progressLayout";
        progressLayout.RowCount = 4;
        progressLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 16F));
        progressLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
        progressLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        progressLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 43F));
        progressLayout.Size = new Size(961, 146);
        progressLayout.TabIndex = 0;
        // 
        // progressBar
        // 
        progressBar.Dock = DockStyle.Fill;
        progressBar.Location = new Point(3, 3);
        progressBar.Name = "progressBar";
        progressBar.Size = new Size(955, 10);
        progressBar.TabIndex = 0;
        // 
        // statusLabel
        // 
        statusLabel.AutoSize = true;
        statusLabel.Dock = DockStyle.Fill;
        statusLabel.Location = new Point(3, 16);
        statusLabel.Name = "statusLabel";
        statusLabel.Size = new Size(955, 22);
        statusLabel.TabIndex = 1;
        statusLabel.Text = "就绪";
        statusLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // logRichTextBox
        // 
        logRichTextBox.BackColor = SystemColors.Window;
        logRichTextBox.Dock = DockStyle.Fill;
        logRichTextBox.Location = new Point(3, 41);
        logRichTextBox.Name = "logRichTextBox";
        logRichTextBox.ReadOnly = true;
        logRichTextBox.ScrollBars = RichTextBoxScrollBars.Vertical;
        logRichTextBox.Size = new Size(955, 59);
        logRichTextBox.TabIndex = 2;
        logRichTextBox.Text = "";
        logRichTextBox.WordWrap = false;
        // 
        // logToolPanel
        // 
        logToolPanel.Controls.Add(cancelButton);
        logToolPanel.Controls.Add(clearLogButton);
        logToolPanel.Dock = DockStyle.Fill;
        logToolPanel.Location = new Point(3, 106);
        logToolPanel.Name = "logToolPanel";
        logToolPanel.Size = new Size(955, 37);
        logToolPanel.TabIndex = 3;
        // 
        // cancelButton
        // 
        cancelButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        cancelButton.Location = new Point(866, 3);
        cancelButton.Name = "cancelButton";
        cancelButton.Size = new Size(88, 28);
        cancelButton.TabIndex = 1;
        cancelButton.Text = "取消任务";
        cancelButton.UseVisualStyleBackColor = true;
        cancelButton.Click += CancelButton_Click;
        // 
        // clearLogButton
        // 
        clearLogButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        clearLogButton.Location = new Point(773, 3);
        clearLogButton.Name = "clearLogButton";
        clearLogButton.Size = new Size(88, 28);
        clearLogButton.TabIndex = 0;
        clearLogButton.Text = "清空日志";
        clearLogButton.UseVisualStyleBackColor = true;
        clearLogButton.Click += ClearLogButton_Click;
        // 
        // MainForm
        // 
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(977, 746);
        Controls.Add(mainTabControl);
        Controls.Add(statusPanel);
        Controls.Add(progressPanel);
        MinimumSize = new Size(978, 741);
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
