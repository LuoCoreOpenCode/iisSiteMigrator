using System.ComponentModel;
using System.Diagnostics;
using System.Text.Json;

namespace IisSiteMigrator;

public partial class MainForm : Form
{
    private readonly IProgress<MigrationEvent> _progress;
    private readonly List<PathMapping> _pathMappings = [];
    private readonly List<EnvironmentVariableEntry> _envEntries = [];
    private CancellationTokenSource? _cts;
    private bool _isRunning;

    public MainForm()
    {
        InitializeComponent();
        _progress = new Progress<MigrationEvent>(OnMigrationEvent);
        Text = $"IIS 站点一键备份与恢复工具 v{Application.ProductVersion}";
    }

    private static string SettingsPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "IisSiteMigrator", "settings.json");

    private void MainForm_Load(object? sender, EventArgs e)
    {
        var isAdmin = IisMigrator.IsAdministrator();
        adminLabel.Text = isAdmin
            ? "当前已具备管理员权限，可以执行 IIS 备份与恢复。"
            : "当前不是管理员权限：IIS 配置与证书操作会被拒绝，请点击右侧“提权重启”。";
        elevateButton.Visible = !isAdmin;
        backupStartButton.Enabled = isAdmin;
        restoreStartButton.Enabled = isAdmin;

        LoadSettings();
        RefreshSites();
        RefreshCleanupList();
        if (!string.IsNullOrWhiteSpace(envDirTextBox.Text) &&
            File.Exists(Path.Combine(envDirTextBox.Text, "env.txt")))
        {
            LoadEnvironmentVariableList();
        }
        Log($"程序已启动（v{Application.ProductVersion}）。备份前请确认以管理员身份运行，并妥善保管 PFX 密码。");
    }

    private void ElevateButton_Click(object? sender, EventArgs e)
    {
        try
        {
            var psi = new ProcessStartInfo
            {
                FileName = Application.ExecutablePath,
                UseShellExecute = true,
                Verb = "runas"
            };
            Process.Start(psi);
            Application.Exit();
        }
        catch (Win32Exception ex) when (ex.NativeErrorCode == 1223)
        {
            Log("用户取消了 UAC 提权请求。", MigrationLogLevel.Warning);
        }
        catch (Exception ex)
        {
            Log("提权启动失败：" + ex.Message, MigrationLogLevel.Error);
        }
    }

    private void BackupBrowseButton_Click(object? sender, EventArgs e)
    {
        ChooseDirectory(backupDirTextBox);
    }

    private void RestoreBrowseButton_Click(object? sender, EventArgs e)
    {
        ChooseDirectory(restoreDirTextBox);
    }

    private static void ChooseDirectory(TextBox target)
    {
        using var dialog = new FolderBrowserDialog
        {
            Description = "请选择 IIS 备份目录",
            UseDescriptionForTitle = true,
            ShowNewFolderButton = true
        };
        if (!string.IsNullOrWhiteSpace(target.Text) && Directory.Exists(target.Text))
            dialog.InitialDirectory = target.Text;

        if (dialog.ShowDialog() == DialogResult.OK)
            target.Text = dialog.SelectedPath;
    }

    private void BackupRefreshButton_Click(object? sender, EventArgs e)
    {
        RefreshSites();
    }

    private void RefreshSites()
    {
        backupSitesDataGridView.Rows.Clear();
        try
        {
            IisMigrator.EnsureIisInstalled();
            var sites = IisMigrator.GetSites();
            foreach (var s in sites)
            {
                backupSitesDataGridView.Rows.Add(
                    s.Name, s.PhysicalPath, s.AppPoolName, s.BindingsText, s.CertificateText);
            }
            statusLabel.Text = $"已读取 {sites.Count} 个 IIS 站点。";
            Log($"已读取 {sites.Count} 个 IIS 站点。", MigrationLogLevel.Info);
        }
        catch (Exception ex)
        {
            Log("读取站点列表失败：" + ex.Message, MigrationLogLevel.Warning);
        }
    }

    private void CleanupRefreshButton_Click(object? sender, EventArgs e)
    {
        RefreshCleanupList();
    }

    private void CleanupSelectAllButton_Click(object? sender, EventArgs e)
    {
        cleanupDataGridView.SelectAll();
    }

    private void CleanupDeleteButton_Click(object? sender, EventArgs e)
    {
        if (!EnsureReady()) return;

        var selected = cleanupDataGridView.SelectedRows
            .Cast<DataGridViewRow>()
            .Where(r => !r.IsNewRow && r.Cells.Count >= 2)
            .Select(r => new CleanupItem(
                r.Cells[0].Value?.ToString() ?? "",
                r.Cells[1].Value?.ToString() ?? "",
                r.Cells[2].Value?.ToString() ?? "",
                r.Cells[3].Value?.ToString() ?? ""))
            .ToList();

        if (selected.Count == 0)
        {
            MessageBox.Show("请先在列表中点选要删除的站点或应用程序池（可按 Ctrl+A 全选）。",
                "未选择项目", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var preview = string.Join("\n", selected.Take(10).Select(x => $"[{x.Kind}] {x.Name}"));
        if (selected.Count > 10) preview += $"\n…… 共 {selected.Count} 项";
        var confirm = MessageBox.Show(
            $"确认从 IIS 中删除以下 {selected.Count} 项吗？\n\n{preview}\n\n" +
            "只删除 IIS 站点与应用程序池配置，不会删除硬盘上的网站文件；系统默认应用程序池会保留。",
            "清理 IIS 确认", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
        if (confirm != DialogResult.Yes) return;

        try
        {
            new IisMigrator(_progress).DeleteCleanupItems(selected);
            RefreshCleanupList();
            MessageBox.Show("清理完成，详情见日志。", "完成", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            Log("清理 IIS 失败：" + ex.Message, MigrationLogLevel.Error);
            MessageBox.Show("清理 IIS 失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void RefreshCleanupList()
    {
        cleanupDataGridView.Rows.Clear();
        try
        {
            IisMigrator.EnsureIisInstalled();
            var items = IisMigrator.GetCleanupItems();
            foreach (var item in items)
                cleanupDataGridView.Rows.Add(item.Kind, item.Name, item.Detail, item.BindingsText);
            Log($"已读取 {items.Count} 项可清理的 IIS 站点/应用程序池。");
        }
        catch (Exception ex)
        {
            Log("读取清理列表失败：" + ex.Message, MigrationLogLevel.Warning);
        }
    }

    private void EnvBrowseButton_Click(object? sender, EventArgs e)
    {
        ChooseDirectory(envDirTextBox);
    }

    private void EnvLoadButton_Click(object? sender, EventArgs e)
    {
        LoadEnvironmentVariableList();
    }

    private void EnvSelectAllButton_Click(object? sender, EventArgs e)
    {
        envDataGridView.SelectAll();
    }

    private void LoadEnvironmentVariableList()
    {
        var dir = envDirTextBox.Text.Trim();
        if (string.IsNullOrWhiteSpace(dir))
        {
            MessageBox.Show("请先选择备份目录（备份目录中应包含 env.txt）。", "输入校验",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            envDirTextBox.Focus();
            return;
        }

        envDataGridView.Rows.Clear();
        _envEntries.Clear();
        try
        {
            var entries = IisMigrator.LoadEnvironmentVariableEntries(dir);
            _envEntries.AddRange(entries);
            foreach (var item in entries)
                envDataGridView.Rows.Add(item.Scope, item.Name, item.BackupValue, item.CurrentValue, item.Status);

            var changed = entries.Count(x => x.Status != "相同");
            Log($"已读取 {entries.Count} 个环境变量（来自 {Path.Combine(dir, "env.txt")}），其中 {changed} 个与本机不同。");
        }
        catch (Exception ex)
        {
            Log("读取环境变量失败：" + ex.Message, MigrationLogLevel.Warning);
            MessageBox.Show("读取环境变量失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void EnvRestoreButton_Click(object? sender, EventArgs e)
    {
        if (_isRunning) return;
        if (!IisMigrator.IsAdministrator())
        {
            MessageBox.Show("请以管理员身份运行本程序。", "权限不足", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var selected = envDataGridView.SelectedRows
            .Cast<DataGridViewRow>()
            .Where(r => !r.IsNewRow && r.Index >= 0 && r.Index < _envEntries.Count)
            .Select(r => _envEntries[r.Index])
            .ToList();

        if (selected.Count == 0)
        {
            MessageBox.Show("请先在列表中点选要恢复的环境变量（可按 Ctrl+A 全选）。", "未选择项目",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var preview = string.Join("\n", selected.Take(10).Select(x => $"[{x.Scope}] {x.Name}"));
        if (selected.Count > 10) preview += $"\n…… 共 {selected.Count} 项";
        var confirm = MessageBox.Show(
            $"确认把以下 {selected.Count} 个环境变量写回本机吗？\n\n{preview}\n\n" +
            "只新增或覆盖选中的变量，不删除本机其他环境变量；写入系统变量需要管理员权限，恢复后新开的程序生效。",
            "恢复环境变量确认", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
        if (confirm != DialogResult.Yes) return;

        try
        {
            new IisMigrator(_progress).RestoreEnvironmentVariables(selected);
            LoadEnvironmentVariableList();
            MessageBox.Show("环境变量恢复完成，详情见日志。", "完成", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            Log("恢复环境变量失败：" + ex.Message, MigrationLogLevel.Error);
            MessageBox.Show("恢复环境变量失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void BackupStartButton_Click(object? sender, EventArgs e)
    {
        if (!EnsureReady()) return;

        if (backupCertsCheckBox.Checked)
        {
            if (backupPasswordTextBox.Text.Length == 0)
            {
                MessageBox.Show("请设置 PFX 证书密码，不允许使用空密码。", "输入校验", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                backupPasswordTextBox.Focus();
                return;
            }
            if (!string.Equals(backupPasswordTextBox.Text, backupConfirmPasswordTextBox.Text, StringComparison.Ordinal))
            {
                MessageBox.Show("两次输入的 PFX 密码不一致。", "输入校验", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                backupConfirmPasswordTextBox.Focus();
                return;
            }
        }

        if (string.IsNullOrWhiteSpace(backupDirTextBox.Text))
        {
            MessageBox.Show("请先选择备份目录。", "输入校验", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            backupDirTextBox.Focus();
            return;
        }

        string targetDir;
        try
        {
            targetDir = Path.GetFullPath(backupDirTextBox.Text.Trim());
        }
        catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException)
        {
            MessageBox.Show("备份目录路径无效：" + ex.Message, "输入校验", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            backupDirTextBox.Focus();
            return;
        }

        try
        {
            IisMigrator.ValidateBackupDirectoryForClean(targetDir);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "备份目录不安全", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var cleanConfirm = MessageBox.Show(
            $"开始备份前将清空以下目录中的全部旧内容：\n\n{targetDir}\n\n确认继续吗？",
            "清空备份目录确认", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
        if (cleanConfirm != DialogResult.Yes) return;

        var options = new BackupOptions
        {
            BackupDirectory = targetDir,
            CertificatePassword = backupPasswordTextBox.Text,
            BackupConfig = backupConfigCheckBox.Checked,
            BackupCertificates = backupCertsCheckBox.Checked,
            BackupSiteFiles = backupFilesCheckBox.Checked
        };

        _cts = new CancellationTokenSource();
        var token = _cts.Token;
        SetRunning(true);
        Log("开始执行 IIS 备份……", MigrationLogLevel.Info, 0);

        try
        {
            var migrator = new IisMigrator(_progress);
            await Task.Run(() => migrator.BackupAsync(options, token), token);
            MessageBox.Show("IIS 备份已完成，请核对日志并妥善保存备份目录与 PFX 密码。",
                "备份完成", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (OperationCanceledException)
        {
            Log("备份任务已取消。", MigrationLogLevel.Warning);
        }
        catch (Exception ex)
        {
            Log("备份失败：" + ex.Message, MigrationLogLevel.Error);
            MessageBox.Show("备份失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            SetRunning(false);
            _cts.Dispose();
            _cts = null;
        }
    }

    private async void RestoreStartButton_Click(object? sender, EventArgs e)
    {
        if (!EnsureReady()) return;

        if (restoreCertsCheckBox.Checked && restorePasswordTextBox.Text.Length == 0)
        {
            MessageBox.Show("请填写备份时的 PFX 证书密码，不允许使用空密码。", "输入校验", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            restorePasswordTextBox.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(restoreDirTextBox.Text))
        {
            MessageBox.Show("请先选择备份目录。", "输入校验", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            restoreDirTextBox.Focus();
            return;
        }

        string restoreDir;
        try
        {
            restoreDir = Path.GetFullPath(restoreDirTextBox.Text.Trim());
        }
        catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException)
        {
            MessageBox.Show("备份目录路径无效：" + ex.Message, "输入校验", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            restoreDirTextBox.Focus();
            return;
        }

        if (!File.Exists(Path.Combine(restoreDir, "manifest.json")))
        {
            MessageBox.Show("所选目录中找不到 manifest.json，请确认选择的是正确的备份目录。",
                "输入校验", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            restoreDirTextBox.Focus();
            return;
        }

        var confirmText = restoreConfigCheckBox.Checked
            ? "已勾选「全面还原 IIS 配置」：将用备份配置覆盖本机现有全部 IIS 站点，然后恢复证书与站点文件并重启 IIS。确认继续吗？"
            : "将按备份清单追加站点（本机已有站点保持不变），并恢复证书与站点文件、重启 IIS。确认继续吗？";
        var confirm = MessageBox.Show(
            confirmText,
            "恢复确认", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
        if (confirm != DialogResult.Yes) return;

        var options = new RestoreOptions
        {
            BackupDirectory = restoreDir,
            CertificatePassword = restorePasswordTextBox.Text,
            RestoreConfig = restoreConfigCheckBox.Checked,
            ImportCertificates = restoreCertsCheckBox.Checked,
            RestoreSiteFiles = restoreFilesCheckBox.Checked,
            RebindCertificates = restoreRebindCheckBox.Checked,
            PathMappings = _pathMappings.ToList()
        };

        _cts = new CancellationTokenSource();
        var token = _cts.Token;
        SetRunning(true);
        Log("开始执行 IIS 恢复……", MigrationLogLevel.Info, 0);

        try
        {
            var migrator = new IisMigrator(_progress);
            await Task.Run(() => migrator.RestoreAsync(options, token), token);
            MessageBox.Show("IIS 恢复已完成，请逐一访问站点验证绑定与证书。",
                "恢复完成", MessageBoxButtons.OK, MessageBoxIcon.Information);
            RefreshSites();
            RefreshCleanupList();
        }
        catch (OperationCanceledException)
        {
            Log("恢复任务已取消。", MigrationLogLevel.Warning);
        }
        catch (Exception ex)
        {
            Log("恢复失败：" + ex.Message, MigrationLogLevel.Error);
            MessageBox.Show("恢复失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            SetRunning(false);
            _cts.Dispose();
            _cts = null;
        }
    }

    private bool EnsureReady()
    {
        if (_isRunning) return false;
        if (!IisMigrator.IsAdministrator())
        {
            MessageBox.Show("请以管理员身份运行本程序。", "权限不足", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
        try
        {
            IisMigrator.EnsureIisInstalled();
        }
        catch (Exception ex)
        {
            Log(ex.Message, MigrationLogLevel.Error);
            MessageBox.Show(ex.Message, "环境检查失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
        return true;
    }

    private void AddMappingButton_Click(object? sender, EventArgs e)
    {
        var oldPrefix = oldPrefixTextBox.Text.Trim();
        var newPrefix = newPrefixTextBox.Text.Trim();
        if (oldPrefix.Length == 0 || newPrefix.Length == 0)
        {
            MessageBox.Show("请同时填写原路径前缀和新路径前缀。", "输入校验", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (string.Equals(oldPrefix.TrimEnd('\\', '/'), newPrefix.TrimEnd('\\', '/'), StringComparison.OrdinalIgnoreCase))
        {
            MessageBox.Show("原前缀与新前缀相同，无需添加映射。", "输入校验", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        _pathMappings.Add(new PathMapping(oldPrefix, newPrefix));
        RenderMappings();
        oldPrefixTextBox.Clear();
        newPrefixTextBox.Clear();
        Log($"已添加路径映射：{oldPrefix} → {newPrefix}");
    }

    private void RemoveMappingButton_Click(object? sender, EventArgs e)
    {
        if (mappingDataGridView.CurrentRow is null) return;
        var index = mappingDataGridView.CurrentRow.Index;
        if (index < 0 || index >= _pathMappings.Count) return;
        var removed = _pathMappings[index];
        _pathMappings.RemoveAt(index);
        RenderMappings();
        Log($"已删除路径映射：{removed.OldPrefix} → {removed.NewPrefix}");
    }

    private void RenderMappings()
    {
        mappingDataGridView.Rows.Clear();
        foreach (var m in _pathMappings)
            mappingDataGridView.Rows.Add(m.OldPrefix, m.NewPrefix);
    }

    private void ClearLogButton_Click(object? sender, EventArgs e)
    {
        logRichTextBox.Clear();
    }

    private void CancelButton_Click(object? sender, EventArgs e)
    {
        if (_isRunning && _cts is not null)
        {
            _cts.Cancel();
            cancelButton.Enabled = false;
            Log("已发送取消请求，正在等待当前步骤退出……", MigrationLogLevel.Warning);
        }
    }

    private void SetRunning(bool running)
    {
        _isRunning = running;
        mainTabControl.Enabled = !running;
        backupStartButton.Enabled = !running && IisMigrator.IsAdministrator();
        restoreStartButton.Enabled = !running && IisMigrator.IsAdministrator();
        cancelButton.Enabled = running;
        backupRefreshButton.Enabled = !running;
        if (!running) statusLabel.Text = "就绪";
    }

    private void OnMigrationEvent(MigrationEvent evt)
    {
        if (evt.Percent >= 0)
            progressBar.Value = Math.Clamp(evt.Percent, 0, 100);

        statusLabel.Text = evt.Message;
        Log(evt.Message, evt.Level);
    }

    private void Log(string message, MigrationLogLevel level = MigrationLogLevel.Info, int percent = -1)
    {
        if (percent >= 0)
            progressBar.Value = Math.Clamp(percent, 0, 100);

        var prefix = level switch
        {
            MigrationLogLevel.Success => "[成功] ",
            MigrationLogLevel.Warning => "[警告] ",
            MigrationLogLevel.Error => "[错误] ",
            _ => "[信息] "
        };

        logRichTextBox.SelectionStart = logRichTextBox.TextLength;
        logRichTextBox.SelectionLength = 0;
        logRichTextBox.SelectionColor = level switch
        {
            MigrationLogLevel.Success => SystemColors.HotTrack,
            MigrationLogLevel.Warning => SystemColors.GrayText,
            MigrationLogLevel.Error => SystemColors.ControlText,
            _ => SystemColors.ControlText
        };
        logRichTextBox.AppendText($"[{DateTime.Now:HH:mm:ss}] {prefix}{message}{Environment.NewLine}");
        logRichTextBox.ScrollToCaret();
    }

    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (_isRunning)
        {
            _cts?.Cancel();
            e.Cancel = true;
            MessageBox.Show("已发送取消请求，请等待当前步骤结束后再关闭窗口。", "任务执行中",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        SaveSettings();
    }

    private void LoadSettings()
    {
        try
        {
            if (!File.Exists(SettingsPath)) return;
            var settings = JsonSerializer.Deserialize<UiSettings>(File.ReadAllText(SettingsPath));
            if (settings is null) return;

            backupDirTextBox.Text = settings.BackupDirectory;
            restoreDirTextBox.Text = settings.RestoreDirectory;
            envDirTextBox.Text = string.IsNullOrEmpty(settings.EnvDirectory) ? settings.RestoreDirectory : settings.EnvDirectory;
            backupConfigCheckBox.Checked = settings.BackupConfig;
            backupCertsCheckBox.Checked = settings.BackupCertificates;
            backupFilesCheckBox.Checked = settings.BackupSiteFiles;
            restoreConfigCheckBox.Checked = settings.SettingsVersion >= 2 && settings.RestoreConfig;
            restoreCertsCheckBox.Checked = settings.ImportCertificates;
            restoreFilesCheckBox.Checked = settings.RestoreSiteFiles;
            restoreRebindCheckBox.Checked = settings.RebindCertificates;
            _pathMappings.Clear();
            _pathMappings.AddRange(settings.PathMappings ?? []);
            RenderMappings();
            if (settings.SelectedTabIndex >= 0 && settings.SelectedTabIndex < mainTabControl.TabCount)
                mainTabControl.SelectedIndex = settings.SelectedTabIndex;
        }
        catch (Exception ex)
        {
            Log("读取界面配置失败，已使用默认值：" + ex.Message, MigrationLogLevel.Warning);
        }
    }

    private void SaveSettings()
    {
        try
        {
            var settings = new UiSettings
            {
                SettingsVersion = 2,
                BackupDirectory = backupDirTextBox.Text.Trim(),
                RestoreDirectory = restoreDirTextBox.Text.Trim(),
                EnvDirectory = envDirTextBox.Text.Trim(),
                BackupConfig = backupConfigCheckBox.Checked,
                BackupCertificates = backupCertsCheckBox.Checked,
                BackupSiteFiles = backupFilesCheckBox.Checked,
                RestoreConfig = restoreConfigCheckBox.Checked,
                ImportCertificates = restoreCertsCheckBox.Checked,
                RestoreSiteFiles = restoreFilesCheckBox.Checked,
                RebindCertificates = restoreRebindCheckBox.Checked,
                PathMappings = _pathMappings.ToList(),
                SelectedTabIndex = mainTabControl.SelectedIndex
            };

            var dir = Path.GetDirectoryName(SettingsPath)!;
            Directory.CreateDirectory(dir);
            File.WriteAllText(SettingsPath, JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch (Exception ex)
        {
            Log("保存界面配置失败：" + ex.Message, MigrationLogLevel.Warning);
        }
    }
}
