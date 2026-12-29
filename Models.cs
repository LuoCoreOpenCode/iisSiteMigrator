namespace IisSiteMigrator;

/// <summary>
/// 备份清单，写入备份目录下的 manifest.json。
/// </summary>
internal sealed class Manifest
{
    public string BackupName { get; set; } = "";
    public DateTime CreatedAt { get; set; }
    public string SourceMachine { get; set; } = "";
    public List<SiteManifest> Sites { get; set; } = [];
}

internal sealed class SiteManifest
{
    public string Name { get; set; } = "";
    public string PhysicalPath { get; set; } = "";
    public string AppPoolName { get; set; } = "";
    /// <summary>应用程序池 .NET CLR 版本（例如 v4.0；空字符串表示“无托管代码”）。</summary>
    public string ManagedRuntimeVersion { get; set; } = "";
    /// <summary>应用程序池托管管道模式（Integrated / Classic）。</summary>
    public string ManagedPipelineMode { get; set; } = "";
    /// <summary>应用程序池是否启用 32 位应用程序。</summary>
    public bool Enable32BitAppOnWin64 { get; set; }
    /// <summary>应用程序池启动模式（OnDemand / AlwaysRunning）。</summary>
    public string StartMode { get; set; } = "";
    /// <summary>应用程序池是否加载用户配置文件。</summary>
    public bool LoadUserProfile { get; set; } = true;
    /// <summary>应用程序池队列长度；0 表示旧版清单未记录，恢复时保持 IIS 默认值。</summary>
    public long QueueLength { get; set; }
    /// <summary>应用程序池标识类型（ApplicationPoolIdentity / LocalSystem / LocalService / NetworkService / SpecificUser）。</summary>
    public string IdentityType { get; set; } = "";
    /// <summary>标识为 SpecificUser 时记录的用户名；密码绝不写入清单，恢复后需在 IIS 管理器中重新输入。</summary>
    public string AppPoolUserName { get; set; } = "";
    /// <summary>应用程序池是否随 IIS 自动启动。</summary>
    public bool AutoStart { get; set; } = true;
    public List<BindingManifest> Bindings { get; set; } = [];
}

internal sealed class BindingManifest
{
    public string Protocol { get; set; } = "";
    public string BindingInformation { get; set; } = "";
    public string? CertificateThumbprint { get; set; }
    /// <summary>IIS 绑定 SSL 标志（None=0、Sni=1、CentralCertStore=2）；旧版清单缺省为 None。</summary>
    public int SslFlags { get; set; }
}

/// <summary>
/// 清理列表中的一项（IIS 站点或应用程序池）。
/// </summary>
internal sealed record CleanupItem(string Kind, string Name, string Detail, string BindingsText);

/// <summary>
/// env.txt 中的一条环境变量及其与本机当前值的对比结果。
/// </summary>
internal sealed record EnvironmentVariableEntry(
    string Scope,
    EnvironmentVariableTarget Target,
    string Name,
    string BackupValue,
    string CurrentValue,
    string Status);

/// <summary>
/// 站点预览信息（只读展示当前 IIS 配置）。
/// </summary>
internal sealed record SiteInfo(
    string Name,
    string PhysicalPath,
    string AppPoolName,
    string BindingsText,
    string CertificateText);

/// <summary>
/// 新旧服务器物理路径前缀映射，用于重装后盘符或目录变化。
/// </summary>
internal sealed record PathMapping(string OldPrefix, string NewPrefix);

internal sealed class BackupOptions
{
    public string BackupDirectory { get; set; } = "";
    public string CertificatePassword { get; set; } = "";
    public bool BackupConfig { get; set; } = true;
    public bool BackupCertificates { get; set; } = true;
    public bool BackupSiteFiles { get; set; } = true;
}

internal sealed class RestoreOptions
{
    public string BackupDirectory { get; set; } = "";
    public string CertificatePassword { get; set; } = "";
    public bool RestoreConfig { get; set; } = false;
    public bool ImportCertificates { get; set; } = true;
    public bool RestoreSiteFiles { get; set; } = true;
    public bool RebindCertificates { get; set; } = true;
    public List<PathMapping> PathMappings { get; set; } = [];
}

internal enum MigrationLogLevel
{
    Info,
    Success,
    Warning,
    Error
}

internal sealed record MigrationEvent(
    MigrationLogLevel Level,
    string Message,
    int Percent = -1);

/// <summary>
/// 界面状态持久化（仅保存路径、选项与映射，绝不保存密码）。
/// </summary>
internal sealed class UiSettings
{
    // 版本 2 起「全面还原 IIS 配置」默认关闭，避免旧配置把追加模式重新打开
    public int SettingsVersion { get; set; } = 2;
    public string BackupDirectory { get; set; } = "";
    public string RestoreDirectory { get; set; } = "";
    public string EnvDirectory { get; set; } = "";
    public bool BackupConfig { get; set; } = true;
    public bool BackupCertificates { get; set; } = true;
    public bool BackupSiteFiles { get; set; } = true;
    public bool RestoreConfig { get; set; } = false;
    public bool ImportCertificates { get; set; } = true;
    public bool RestoreSiteFiles { get; set; } = true;
    public bool RebindCertificates { get; set; } = true;
    public List<PathMapping> PathMappings { get; set; } = [];
    public int SelectedTabIndex { get; set; }
}
