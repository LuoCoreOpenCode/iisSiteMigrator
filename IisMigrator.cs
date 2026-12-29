using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Security.Principal;
using System.Text;
using System.Text.Json;
using Microsoft.Web.Administration;
using Microsoft.Win32;

namespace IisSiteMigrator;

/// <summary>
/// IIS 站点备份/恢复核心逻辑，不依赖 WinForms 控件，便于单独测试。
/// </summary>
internal sealed class IisMigrator
{
    private readonly IProgress<MigrationEvent> _reporter;
    private int _skippedFileCount;

    public IisMigrator(IProgress<MigrationEvent> reporter)
    {
        _reporter = reporter;
    }

    public static bool IsAdministrator()
    {
        using var identity = WindowsIdentity.GetCurrent();
        return new WindowsPrincipal(identity).IsInRole(WindowsBuiltInRole.Administrator);
    }

    public static string InetsrvPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.Windows),
        "System32", "inetsrv");

    public static string AppCmdPath => Path.Combine(InetsrvPath, "appcmd.exe");

    public static string IisResetPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.Windows),
        "System32", "iisreset.exe");

    public static void EnsureIisInstalled()
    {
        if (!File.Exists(AppCmdPath))
        {
            throw new InvalidOperationException(
                "未检测到 IIS（找不到 " + AppCmdPath + "）。请先通过“启用或关闭 Windows 功能”安装 IIS 后再执行。");
        }
    }

    private void Report(string message, MigrationLogLevel level = MigrationLogLevel.Info, int percent = -1)
        => _reporter.Report(new MigrationEvent(level, message, percent));

    /// <summary>
    /// 读取当前 IIS 站点清单，供界面预览。
    /// </summary>
    public static IReadOnlyList<SiteInfo> GetSites()
    {
        EnsureIisInstalled();
        var result = new List<SiteInfo>();
        using var sm = new ServerManager();
        foreach (var site in sm.Sites)
        {
            var rootVd = site.Applications["/"]?.VirtualDirectories["/"];
            var bindings = site.Bindings.ToList();
            var thumbs = bindings
                .Where(b => b.Protocol.Equals("https", StringComparison.OrdinalIgnoreCase) && b.CertificateHash is { Length: > 0 })
                .Select(b => Convert.ToHexString(b.CertificateHash!))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            result.Add(new SiteInfo(
                site.Name,
                rootVd?.PhysicalPath ?? "",
                site.ApplicationDefaults.ApplicationPoolName,
                string.Join("; ", bindings.Select(b => $"{b.Protocol}://{b.BindingInformation}")),
                thumbs.Count == 0 ? "无" : string.Join(", ", thumbs)));
        }
        return result;
    }

    // 系统自带应用程序池不参与清理，避免破坏 IIS 默认运行环境
    private static readonly HashSet<string> DefaultAppPools = new(StringComparer.OrdinalIgnoreCase)
    {
        "DefaultAppPool", "DefaultApplicationPool", ".NET v2.0", ".NET v2.0 Classic",
        ".NET v4.5", ".NET v4.5 Classic"
    };

    /// <summary>
    /// 读取当前 IIS 的站点与自定义应用程序池，供清理列表展示。
    /// </summary>
    public static IReadOnlyList<CleanupItem> GetCleanupItems()
    {
        EnsureIisInstalled();
        using var sm = new ServerManager();
        var items = new List<CleanupItem>();

        foreach (var site in sm.Sites)
        {
            var vd = site.Applications["/"]?.VirtualDirectories["/"];
            items.Add(new CleanupItem(
                "站点",
                site.Name,
                vd?.PhysicalPath ?? "",
                string.Join("; ", site.Bindings.Select(b => $"{b.Protocol}://{b.BindingInformation}"))));
        }

        foreach (var pool in sm.ApplicationPools)
        {
            if (DefaultAppPools.Contains(pool.Name)) continue;
            items.Add(new CleanupItem(
                "应用程序池",
                pool.Name,
                $"{pool.ManagedRuntimeVersion} / {pool.ManagedPipelineMode}",
                ""));
        }
        return items;
    }

    /// <summary>
    /// 仅删除选中的 IIS 站点与应用程序池配置，不触碰磁盘上的网站文件。
    /// </summary>
    public void DeleteCleanupItems(IEnumerable<CleanupItem> items)
    {
        EnsureIisInstalled();
        var list = items.ToList();
        using var sm = new ServerManager();
        var removedSites = 0;
        var removedPools = 0;

        // 先删站点再删应用程序池，避免应用池仍被站点引用导致删除失败
        foreach (var item in list.Where(x => x.Kind == "站点"))
        {
            var site = sm.Sites[item.Name];
            if (site is null)
            {
                Report($"站点已不存在，跳过：{item.Name}", MigrationLogLevel.Warning);
                continue;
            }
            sm.Sites.Remove(site);
            removedSites++;
            Report($"已删除站点：{item.Name}（网站文件未删除：{item.Detail}）", MigrationLogLevel.Success);
        }

        foreach (var item in list.Where(x => x.Kind == "应用程序池"))
        {
            if (DefaultAppPools.Contains(item.Name))
            {
                Report($"保留系统默认应用程序池：{item.Name}", MigrationLogLevel.Warning);
                continue;
            }
            var pool = sm.ApplicationPools[item.Name];
            if (pool is null)
            {
                Report($"应用程序池已不存在，跳过：{item.Name}", MigrationLogLevel.Warning);
                continue;
            }
            sm.ApplicationPools.Remove(pool);
            removedPools++;
            Report($"已删除应用程序池：{item.Name}", MigrationLogLevel.Success);
        }

        if (removedSites + removedPools > 0)
            sm.CommitChanges();
        Report($"清理完成：删除站点 {removedSites} 个、应用程序池 {removedPools} 个，请按需执行 iisreset 使更改生效。",
            MigrationLogLevel.Success);
    }

    /// <summary>
    /// 备份 IIS 配置、SSL 证书（含私钥）和站点物理文件，并生成 manifest.json。
    /// </summary>
    public async Task<Manifest> BackupAsync(BackupOptions options, CancellationToken ct)
    {
        EnsureIisInstalled();

        if (string.IsNullOrWhiteSpace(options.BackupDirectory))
            throw new InvalidOperationException("请先选择备份目录。");
        if (options.BackupCertificates && string.IsNullOrEmpty(options.CertificatePassword))
            throw new InvalidOperationException("备份证书时必须设置 PFX 密码（不允许使用空密码）。");
        if (!options.BackupConfig && !options.BackupCertificates && !options.BackupSiteFiles)
            throw new InvalidOperationException("请至少勾选一项备份内容。");

        var outDir = Path.GetFullPath(options.BackupDirectory);
        ValidateBackupDirectoryForClean(outDir);
        Directory.CreateDirectory(outDir);
        Report($"备份目标目录：{outDir}", MigrationLogLevel.Info, 5);
        _skippedFileCount = 0;
        await ClearBackupDirectoryAsync(outDir, ct);

        var backupName = "IISMig_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");
        var manifest = new Manifest
        {
            BackupName = backupName,
            CreatedAt = DateTime.Now,
            SourceMachine = Environment.MachineName
        };

        if (options.BackupConfig)
        {
            Report($"正在创建 IIS 配置备份：{backupName}", MigrationLogLevel.Info, 10);
            await RunAppCmdAsync($"add backup \"{backupName}\"", ct);
            var src = Path.Combine(InetsrvPath, "backup", backupName);
            var dst = Path.Combine(outDir, "configBackup");
            await CopyDirectoryAsync(src, dst, ct);
            // 系统盘 inetsrv\backup 下的临时副本已无用，删掉避免越积越多
            TryRemoveSystemBackup(backupName);
            Report("IIS 配置备份完成（applicationHost.config / administration.config 等）。", MigrationLogLevel.Success, 25);
        }

        var certDir = Path.Combine(outDir, "certs");
        var exported = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        using var certStore = new X509Store(StoreName.My, StoreLocation.LocalMachine);
        if (options.BackupCertificates)
            certStore.Open(OpenFlags.ReadOnly);

        using var sm = new ServerManager();
        var sites = sm.Sites.ToList();
        var notedCustomIdentityPools = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        Report($"检测到 {sites.Count} 个 IIS 站点。", MigrationLogLevel.Info, 30);

        for (var i = 0; i < sites.Count; i++)
        {
            ct.ThrowIfCancellationRequested();
            var site = sites[i];
            var rootApp = site.Applications["/"];
            var rootVd = rootApp?.VirtualDirectories["/"];
            var appPoolName = rootApp?.ApplicationPoolName ?? "";
            var appPool = string.IsNullOrEmpty(appPoolName) ? null : sm.ApplicationPools[appPoolName];
            var identityType = appPool?.ProcessModel.IdentityType ?? ProcessModelIdentityType.ApplicationPoolIdentity;
            var appPoolUserName = identityType == ProcessModelIdentityType.SpecificUser
                ? appPool?.ProcessModel.UserName ?? ""
                : "";

            var siteM = new SiteManifest
            {
                Name = site.Name,
                PhysicalPath = rootVd?.PhysicalPath ?? "",
                AppPoolName = appPoolName,
                ManagedRuntimeVersion = appPool?.ManagedRuntimeVersion ?? "",
                ManagedPipelineMode = appPool?.ManagedPipelineMode.ToString() ?? "",
                Enable32BitAppOnWin64 = appPool?.Enable32BitAppOnWin64 ?? false,
                StartMode = appPool?.StartMode.ToString() ?? "",
                LoadUserProfile = appPool?.ProcessModel.LoadUserProfile ?? true,
                QueueLength = appPool?.QueueLength ?? 0,
                IdentityType = appPool is null ? "" : identityType.ToString(),
                AppPoolUserName = appPoolUserName,
                AutoStart = appPool?.AutoStart ?? true
            };

            if (identityType == ProcessModelIdentityType.SpecificUser &&
                !string.IsNullOrEmpty(appPoolUserName) &&
                notedCustomIdentityPools.Add(appPoolName))
            {
                Report($"提示：应用池 {appPoolName} 使用自定义标识 {appPoolUserName}，清单只记录用户名、不保存密码；恢复后需在 IIS 管理器中重新输入密码，否则应用池无法启动（站点会 503）。",
                    MigrationLogLevel.Warning);
            }

            foreach (var b in site.Bindings)
            {
                string? thumb = null;
                if (b.Protocol.Equals("https", StringComparison.OrdinalIgnoreCase) && b.CertificateHash is { Length: > 0 })
                {
                    thumb = Convert.ToHexString(b.CertificateHash!);
                }

                siteM.Bindings.Add(new BindingManifest
                {
                    Protocol = b.Protocol,
                    BindingInformation = b.BindingInformation,
                    CertificateThumbprint = thumb,
                    SslFlags = (int)b.SslFlags
                });

                if (options.BackupCertificates && !string.IsNullOrEmpty(thumb) && exported.Add(thumb))
                {
                    ExportCertificate(certStore, thumb, certDir, options.CertificatePassword);
                }
            }

            manifest.Sites.Add(siteM);

            if (options.BackupSiteFiles && !string.IsNullOrEmpty(siteM.PhysicalPath))
            {
                var siteSrc = siteM.PhysicalPath;
                var siteDst = Path.Combine(outDir, "sites", SanitizeFileName(site.Name));
                if (Directory.Exists(siteSrc))
                {
                    Report($"正在复制站点文件：{site.Name}（{siteSrc}）", MigrationLogLevel.Info);
                    await CopyDirectoryAsync(siteSrc, siteDst, ct);
                }
                else
                {
                    Report($"站点目录不存在，跳过文件复制：{siteSrc}", MigrationLogLevel.Warning);
                }
            }

            var percent = 30 + (int)((i + 1) * 60.0 / Math.Max(1, sites.Count));
            Report($"已处理站点：{site.Name}", MigrationLogLevel.Info, percent);
        }

        await WriteEnvironmentVariablesAsync(outDir, ct);

        var manifestPath = Path.Combine(outDir, "manifest.json");
        await File.WriteAllTextAsync(
            manifestPath,
            JsonSerializer.Serialize(manifest, new JsonSerializerOptions { WriteIndented = true }),
            ct);

        Report($"清单已写入：{manifestPath}", MigrationLogLevel.Success, 100);
        if (_skippedFileCount > 0)
            Report($"本次备份共跳过 {_skippedFileCount} 个无法访问的文件，详见上方警告。", MigrationLogLevel.Warning);
        return manifest;
    }

    private void ExportCertificate(X509Store certStore, string thumbprint, string certDir, string password)
    {
        var cert = certStore.Certificates
            .Find(X509FindType.FindByThumbprint, thumbprint, false)
            .OfType<X509Certificate2>()
            .FirstOrDefault();

        if (cert is null)
        {
            Report($"本地计算机\\个人 中找不到证书 {thumbprint}，跳过导出。", MigrationLogLevel.Warning);
            return;
        }
        if (!cert.HasPrivateKey)
        {
            Report($"证书 {thumbprint}（{cert.Subject}）不含私钥，无法用于 HTTPS 恢复，请检查证书安装。", MigrationLogLevel.Warning);
            return;
        }

        Directory.CreateDirectory(certDir);
        try
        {
            var pfxBytes = cert.Export(X509ContentType.Pfx, password);
            var pfxPath = Path.Combine(certDir, thumbprint + ".pfx");
            File.WriteAllBytes(pfxPath, pfxBytes);
            Report($"已导出证书：{cert.Subject}（{thumbprint}）", MigrationLogLevel.Success);
        }
        catch (Exception ex) when (ex is CryptographicException or IOException or UnauthorizedAccessException)
        {
            Report($"导出证书失败已跳过：{cert.Subject}（{thumbprint}）：{ex.Message}。" +
                   "常见原因是私钥不可导出或由 TPM/HSM 托管，需单独处理该证书。", MigrationLogLevel.Warning);
        }
    }

    /// <summary>
    /// 按清单还原 IIS 配置、证书、站点文件，并重新绑定 HTTPS 证书。
    /// </summary>
    public async Task RestoreAsync(RestoreOptions options, CancellationToken ct)
    {
        EnsureIisInstalled();

        if (string.IsNullOrWhiteSpace(options.BackupDirectory))
            throw new InvalidOperationException("请先选择备份目录。");
        if (options.ImportCertificates && string.IsNullOrEmpty(options.CertificatePassword))
            throw new InvalidOperationException("导入证书时必须输入备份时的 PFX 密码（不允许使用空密码）。");
        options.PathMappings ??= [];

        var inDir = Path.GetFullPath(options.BackupDirectory);
        var manifestPath = Path.Combine(inDir, "manifest.json");
        if (!File.Exists(manifestPath))
            throw new InvalidOperationException("备份目录中找不到 manifest.json，请确认目录选择正确。");

        var manifest = JsonSerializer.Deserialize<Manifest>(await File.ReadAllTextAsync(manifestPath, ct))
            ?? throw new InvalidOperationException("manifest.json 内容无效。");
        if (manifest.Sites is null)
            throw new InvalidOperationException("manifest.json 中缺少站点清单（Sites）。");

        Report($"准备还原备份：{manifest.BackupName}（源机器：{manifest.SourceMachine}，站点数：{manifest.Sites.Count}）",
            MigrationLogLevel.Info, 5);

        _skippedFileCount = 0;

        // 0. 先验证证书密码，避免覆盖 IIS 配置后才发现密码错误
        var pfxFiles = Array.Empty<string>();
        if (options.ImportCertificates)
        {
            var certDirForCheck = Path.Combine(inDir, "certs");
            if (Directory.Exists(certDirForCheck))
            {
                pfxFiles = Directory.GetFiles(certDirForCheck, "*.pfx");
                await ValidatePfxPasswordsAsync(pfxFiles, options.CertificatePassword, ct);
            }
        }

        // 1a. 手动勾选「全面还原 IIS 配置」时，整份覆盖 applicationHost.config（会替换现有站点）
        if (options.RestoreConfig)
        {
            var configSrc = Path.Combine(inDir, "configBackup");
            if (!Directory.Exists(configSrc))
                throw new InvalidOperationException("备份目录缺少 configBackup 文件夹，无法还原 IIS 配置。");

            var backupDst = Path.Combine(InetsrvPath, "backup", manifest.BackupName);
            await CopyDirectoryAsync(configSrc, backupDst, ct);
            Report($"正在执行 appcmd restore backup \"{manifest.BackupName}\"（将覆盖本机现有 IIS 配置）", MigrationLogLevel.Info, 15);
            await RunAppCmdAsync($"restore backup \"{manifest.BackupName}\"", ct);
            TryRemoveSystemBackup(manifest.BackupName);
            Report("IIS 配置全面还原完成。", MigrationLogLevel.Success, 30);
        }
        else
        {
            Report("当前为追加模式：保留本机现有站点，仅按清单补登缺失站点。", MigrationLogLevel.Info, 10);
        }

        // 2. 导入含私钥的 PFX 证书到 本地计算机\个人
        if (options.ImportCertificates)
        {
            if (pfxFiles.Length == 0)
            {
                Report("备份目录中没有 certs 文件夹或 *.pfx 文件，跳过证书导入。", MigrationLogLevel.Warning);
            }
            else
            {
                using var store = new X509Store(StoreName.My, StoreLocation.LocalMachine);
                store.Open(OpenFlags.ReadWrite);
                for (var i = 0; i < pfxFiles.Length; i++)
                {
                    ct.ThrowIfCancellationRequested();
                    var pfx = pfxFiles[i];
                    var bytes = await File.ReadAllBytesAsync(pfx, ct);
                    var col = X509CertificateLoader.LoadPkcs12Collection(
                        bytes,
                        options.CertificatePassword,
                        X509KeyStorageFlags.MachineKeySet |
                        X509KeyStorageFlags.PersistKeySet |
                        X509KeyStorageFlags.Exportable);

                    foreach (var cert in col)
                    {
                        var exists = store.Certificates
                            .Find(X509FindType.FindByThumbprint, cert.Thumbprint, false)
                            .Count > 0;
                        if (exists)
                        {
                            Report($"证书已存在，跳过导入：{cert.Subject}（{cert.Thumbprint}）", MigrationLogLevel.Info);
                        }
                        else
                        {
                            store.Add(cert);
                            Report($"已导入证书：{cert.Subject}（{cert.Thumbprint}）", MigrationLogLevel.Success);
                        }
                    }

                    Report($"证书导入进度：{i + 1}/{pfxFiles.Length}", MigrationLogLevel.Info,
                        30 + (int)((i + 1) * 20.0 / Math.Max(1, pfxFiles.Length)));
                }
            }
        }

        // 3. 全面还原模式应用路径映射；追加模式则按清单补登缺失站点
        HashSet<string>? createdSites = null;
        if (options.RestoreConfig)
        {
            if (options.PathMappings.Count > 0)
                ApplyPhysicalPathMappings(manifest, options.PathMappings);
        }
        else
        {
            createdSites = AppendSitesFromManifest(manifest, options.PathMappings);
        }

        // 4. 还原站点物理文件
        if (options.RestoreSiteFiles)
        {
            for (var i = 0; i < manifest.Sites.Count; i++)
            {
                ct.ThrowIfCancellationRequested();
                var siteM = manifest.Sites[i];
                if (createdSites is not null && !createdSites.Contains(siteM.Name))
                {
                    // 追加模式下本机已有同名站点：保留其现有文件，不用备份里的旧文件覆盖
                    Report($"站点已存在，跳过文件还原以保留原有文件：{siteM.Name}", MigrationLogLevel.Warning);
                    continue;
                }

                var siteSrc = Path.Combine(inDir, "sites", SanitizeFileName(siteM.Name));
                var targetPath = ApplyPathMapping(siteM.PhysicalPath, options.PathMappings);

                if (!string.IsNullOrEmpty(targetPath) && Directory.Exists(siteSrc))
                {
                    Report($"正在还原站点文件：{siteM.Name} → {targetPath}", MigrationLogLevel.Info);
                    await CopyDirectoryAsync(siteSrc, targetPath, ct);
                }
                else if (!Directory.Exists(siteSrc))
                {
                    Report($"未找到站点文件备份：{siteSrc}", MigrationLogLevel.Warning);
                }
                else
                {
                    Report($"站点 {siteM.Name} 清单中没有物理路径，跳过文件还原。", MigrationLogLevel.Warning);
                }

                Report($"站点文件还原进度：{i + 1}/{manifest.Sites.Count}", MigrationLogLevel.Info,
                    50 + (int)((i + 1) * 35.0 / Math.Max(1, manifest.Sites.Count)));
            }
        }

        // 5. 重新绑定 HTTPS 证书（appcmd 还原后证书引用通常不会自动关联）
        if (options.RebindCertificates)
        {
            using var sm = new ServerManager();
            using var certStore = new X509Store(StoreName.My, StoreLocation.LocalMachine);
            certStore.Open(OpenFlags.ReadOnly);
            var changed = false;

            foreach (var siteM in manifest.Sites)
            {
                ct.ThrowIfCancellationRequested();
                if (createdSites is not null && !createdSites.Contains(siteM.Name))
                {
                    // 追加模式下保留已有站点的原配置（含其证书绑定），不做改动
                    Report($"站点已存在，保留原配置，跳过证书重绑：{siteM.Name}", MigrationLogLevel.Warning);
                    continue;
                }

                var site = sm.Sites[siteM.Name];
                if (site is null)
                {
                    Report($"站点不存在，跳过证书重绑：{siteM.Name}", MigrationLogLevel.Warning);
                    continue;
                }

                foreach (var bm in siteM.Bindings.Where(x =>
                    x.Protocol.Equals("https", StringComparison.OrdinalIgnoreCase) &&
                    !string.IsNullOrEmpty(x.CertificateThumbprint)))
                {
                    var cert = certStore.Certificates
                        .Find(X509FindType.FindByThumbprint, bm.CertificateThumbprint!, false)
                        .OfType<X509Certificate2>()
                        .FirstOrDefault();

                    if (cert is null || !cert.HasPrivateKey)
                    {
                        Report($"找不到含私钥的证书 {bm.CertificateThumbprint}，站点 {siteM.Name} 的 HTTPS 绑定未更新。",
                            MigrationLogLevel.Warning);
                        continue;
                    }

                    var binding = site.Bindings.FirstOrDefault(x =>
                        x.Protocol.Equals(bm.Protocol, StringComparison.OrdinalIgnoreCase) &&
                        x.BindingInformation.Equals(bm.BindingInformation, StringComparison.OrdinalIgnoreCase));

                    if (binding is null)
                    {
                        Report($"站点 {siteM.Name} 中找不到绑定 {bm.BindingInformation}，跳过。", MigrationLogLevel.Warning);
                        continue;
                    }

                    // 还原 SNI / CentralCertStore 标记，否则多个 HTTPS 站点共用 443 时无法区分
                    binding.SslFlags = (SslFlags)bm.SslFlags;
                    binding.CertificateHash = cert.GetCertHash();
                    binding.CertificateStoreName = "My";
                    changed = true;
                    Report($"已重新绑定证书：{siteM.Name} / {bm.BindingInformation} → {cert.Thumbprint}",
                        MigrationLogLevel.Success);
                }
            }

            if (changed)
            {
                sm.CommitChanges();
            }
        }

        Report("正在重启 IIS（iisreset）……", MigrationLogLevel.Info, 95);
        await RunToolAsync(IisResetPath, "/noforce", ct);
        if (_skippedFileCount > 0)
            Report($"本次恢复共跳过 {_skippedFileCount} 个无法访问的文件，详见上方警告。", MigrationLogLevel.Warning);
        Report("恢复全部完成，请逐一访问站点验证。", MigrationLogLevel.Success, 100);
    }

    /// <summary>
    /// 追加模式：只补登清单中本机尚不存在的站点，已有站点原样保留。
    /// 返回本次新建的站点名集合，供后续文件还原与证书重绑判断是否跳过已有站点。
    /// </summary>
    private HashSet<string> AppendSitesFromManifest(Manifest manifest, IReadOnlyList<PathMapping> mappings)
    {
        var created = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        using var sm = new ServerManager();

        for (var i = 0; i < manifest.Sites.Count; i++)
        {
            var siteM = manifest.Sites[i];
            if (sm.Sites[siteM.Name] is not null)
            {
                Report($"站点已存在，保留原配置不覆盖：{siteM.Name}", MigrationLogLevel.Warning);
                continue;
            }

            var physicalPath = ApplyPathMapping(siteM.PhysicalPath, mappings);
            if (string.IsNullOrWhiteSpace(physicalPath))
            {
                Report($"站点 {siteM.Name} 的清单中没有物理路径，跳过追加。", MigrationLogLevel.Warning);
                continue;
            }

            var poolName = string.IsNullOrWhiteSpace(siteM.AppPoolName) ? "DefaultAppPool" : siteM.AppPoolName;
            if (sm.ApplicationPools[poolName] is null)
            {
                var pool = sm.ApplicationPools.Add(poolName);
                if (!string.IsNullOrEmpty(siteM.ManagedRuntimeVersion))
                    pool.ManagedRuntimeVersion = siteM.ManagedRuntimeVersion;
                if (Enum.TryParse<ManagedPipelineMode>(siteM.ManagedPipelineMode, true, out var pipelineMode))
                    pool.ManagedPipelineMode = pipelineMode;
                else if (!string.IsNullOrEmpty(siteM.ManagedPipelineMode))
                    Report($"应用程序池 {poolName} 的管道模式“{siteM.ManagedPipelineMode}”无法识别，使用默认 Integrated。",
                        MigrationLogLevel.Warning);

                // 还原应用池关键配置，避免新建池用默认值导致站点启动失败（503）
                pool.Enable32BitAppOnWin64 = siteM.Enable32BitAppOnWin64;
                pool.AutoStart = siteM.AutoStart;
                if (siteM.QueueLength > 0)
                    pool.QueueLength = siteM.QueueLength;
                if (Enum.TryParse<StartMode>(siteM.StartMode, true, out var startMode))
                    pool.StartMode = startMode;
                pool.ProcessModel.LoadUserProfile = siteM.LoadUserProfile;

                if (Enum.TryParse<ProcessModelIdentityType>(siteM.IdentityType, true, out var identityType))
                {
                    if (identityType == ProcessModelIdentityType.SpecificUser)
                    {
                        if (!string.IsNullOrWhiteSpace(siteM.AppPoolUserName))
                        {
                            // 密码不写入清单，只能先填用户名，由用户恢复后在 IIS 管理器中补密码
                            pool.ProcessModel.IdentityType = ProcessModelIdentityType.SpecificUser;
                            pool.ProcessModel.UserName = siteM.AppPoolUserName;
                            Report($"应用程序池 {poolName} 原使用自定义账号 {siteM.AppPoolUserName}：备份不保存密码，请恢复后在 IIS 管理器中为该池重新输入密码，否则应用池无法启动（站点会 503）。",
                                MigrationLogLevel.Warning);
                        }
                        else
                        {
                            Report($"应用程序池 {poolName} 原为自定义账号标识但清单未记录用户名，已改用 ApplicationPoolIdentity，请手工核对标识。",
                                MigrationLogLevel.Warning);
                        }
                    }
                    else
                    {
                        pool.ProcessModel.IdentityType = identityType;
                    }
                }

                Report($"已创建应用程序池：{poolName}（.NET 版本：{pool.ManagedRuntimeVersion}，管道模式：{pool.ManagedPipelineMode}，32 位：{pool.Enable32BitAppOnWin64}，启动模式：{pool.StartMode}，标识：{pool.ProcessModel.IdentityType}）",
                    MigrationLogLevel.Info);
            }

            var firstBinding = siteM.Bindings.FirstOrDefault();
            var site = sm.Sites.Add(
                siteM.Name,
                firstBinding?.Protocol ?? "http",
                firstBinding?.BindingInformation ?? "*:80:",
                physicalPath);
            site.ApplicationDefaults.ApplicationPoolName = poolName;
            var rootApp = site.Applications["/"];
            if (rootApp is not null)
                rootApp.ApplicationPoolName = poolName;

            // 按清单重建全部绑定（Add 默认只带第一条绑定），并还原 SNI / CentralCertStore 标记
            site.Bindings.Clear();
            foreach (var bm in siteM.Bindings)
            {
                var binding = site.Bindings.CreateElement();
                binding.Protocol = bm.Protocol;
                binding.BindingInformation = bm.BindingInformation;
                binding.SslFlags = (SslFlags)bm.SslFlags;
                site.Bindings.Add(binding);
            }

            created.Add(siteM.Name);
            Report($"已追加站点：{siteM.Name}（{physicalPath}）", MigrationLogLevel.Success);
            Report($"站点追加进度：{i + 1}/{manifest.Sites.Count}", MigrationLogLevel.Info,
                15 + (int)((i + 1) * 15.0 / Math.Max(1, manifest.Sites.Count)));
        }

        if (created.Count > 0)
            sm.CommitChanges();
        Report($"追加完成：新增 {created.Count} 个站点，本机原有站点未改动。", MigrationLogLevel.Success, 30);
        return created;
    }

    /// <summary>
    /// 覆盖配置前先验证每个 PFX 都能用给定密码打开，避免改完 IIS 才发现密码错误。
    /// </summary>
    private static async Task ValidatePfxPasswordsAsync(IReadOnlyList<string> pfxFiles, string password, CancellationToken ct)
    {
        foreach (var pfx in pfxFiles)
        {
            ct.ThrowIfCancellationRequested();
            try
            {
                var bytes = await File.ReadAllBytesAsync(pfx, ct);
                var col = X509CertificateLoader.LoadPkcs12Collection(
                    bytes, password, X509KeyStorageFlags.EphemeralKeySet);
                foreach (var cert in col) cert.Dispose();
            }
            catch (Exception ex) when (ex is CryptographicException or IOException)
            {
                throw new InvalidOperationException(
                    $"PFX 证书无法打开（密码错误或文件损坏）：{Path.GetFileName(pfx)}，已中止恢复，尚未修改 IIS 配置。", ex);
            }
        }
    }

    /// <summary>
    /// 清理系统盘 inetsrv\backup 下的临时备份目录（内容已复制到备份目录），失败不影响主流程。
    /// </summary>
    private void TryRemoveSystemBackup(string backupName)
    {
        var dir = Path.Combine(InetsrvPath, "backup", backupName);
        try
        {
            if (Directory.Exists(dir))
                Directory.Delete(dir, true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Report($"清理系统临时备份目录失败（可忽略）：{dir}：{ex.Message}", MigrationLogLevel.Warning);
        }
    }

    /// <summary>
    /// 把系统环境变量与当前用户环境变量导出到备份目录的 env.txt（仅备份，不自动写回）。
    /// </summary>
    private async Task WriteEnvironmentVariablesAsync(string outDir, CancellationToken ct)
    {
        var machine = ReadEnvironmentVariables(EnvironmentVariableTarget.Machine);
        var user = ReadEnvironmentVariables(EnvironmentVariableTarget.User);

        var sb = new StringBuilder();
        sb.AppendLine($"# 环境变量备份  生成时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss}  计算机：{Environment.MachineName}");
        sb.AppendLine($"# 系统环境变量 {machine.Count} 项，用户环境变量 {user.Count} 项；本文件仅作记录，程序不会自动写回。");
        sb.AppendLine();
        sb.AppendLine("[系统环境变量]");
        foreach (var kv in machine) sb.AppendLine($"{kv.Key}={kv.Value}");
        sb.AppendLine();
        sb.AppendLine("[用户环境变量]");
        foreach (var kv in user) sb.AppendLine($"{kv.Key}={kv.Value}");

        var path = Path.Combine(outDir, "env.txt");
        await File.WriteAllTextAsync(path, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true), ct);
        Report($"环境变量已导出：{path}（系统 {machine.Count} 项，用户 {user.Count} 项）", MigrationLogLevel.Success);
    }

    private static SortedDictionary<string, string> ReadEnvironmentVariables(EnvironmentVariableTarget target)
    {
        var result = new SortedDictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        // 直接读注册表原始值（不展开 %...%），与写回时的 REG_EXPAND_SZ 保持一致，便于逐字比对
        var isMachine = target == EnvironmentVariableTarget.Machine;
        var hive = isMachine ? Registry.LocalMachine : Registry.CurrentUser;
        var subKeyPath = isMachine ? @"SYSTEM\CurrentControlSet\Control\Session Manager\Environment" : "Environment";
        using var key = hive.OpenSubKey(subKeyPath);
        if (key is null) return result;

        foreach (var name in key.GetValueNames())
        {
            var value = key.GetValue(name, "", RegistryValueOptions.DoNotExpandEnvironmentNames)?.ToString() ?? "";
            result[name] = value;
        }
        return result;
    }

    /// <summary>
    /// 读取备份目录下 env.txt 中的环境变量，并与本机当前值对比，供「环境变量」页列出选择。
    /// </summary>
    public static IReadOnlyList<EnvironmentVariableEntry> LoadEnvironmentVariableEntries(string backupDirectory)
    {
        if (string.IsNullOrWhiteSpace(backupDirectory))
            throw new InvalidOperationException("请先选择备份目录。");

        var envFile = Path.Combine(Path.GetFullPath(backupDirectory), "env.txt");
        if (!File.Exists(envFile))
            throw new InvalidOperationException("备份目录中找不到 env.txt：" + envFile);

        var machine = ReadEnvironmentVariables(EnvironmentVariableTarget.Machine);
        var user = ReadEnvironmentVariables(EnvironmentVariableTarget.User);
        var parsed = ParseEnvironmentVariablesFile(envFile);

        // 同名变量若在文件中出现多次，以最后一次为准，并保持首次出现的顺序
        var seen = new HashSet<(EnvironmentVariableTarget, string)>();
        var deduped = new List<(EnvironmentVariableTarget Target, string Name, string Value)>();
        for (var i = parsed.Count - 1; i >= 0; i--)
        {
            var item = parsed[i];
            if (seen.Add((item.Target, item.Name.ToUpperInvariant())))
                deduped.Add(item);
        }
        deduped.Reverse();

        var result = new List<EnvironmentVariableEntry>(deduped.Count);
        foreach (var item in deduped)
        {
            var current = item.Target == EnvironmentVariableTarget.Machine ? machine : user;
            var exists = current.TryGetValue(item.Name, out var currentValue);
            var status = !exists
                ? "新增"
                : string.Equals(currentValue, item.Value, StringComparison.Ordinal) ? "相同" : "更新";

            result.Add(new EnvironmentVariableEntry(
                item.Target == EnvironmentVariableTarget.Machine ? "系统变量" : "用户变量",
                item.Target,
                item.Name,
                item.Value,
                exists ? currentValue ?? "" : "",
                status));
        }
        return result;
    }

    private static List<(EnvironmentVariableTarget Target, string Name, string Value)> ParseEnvironmentVariablesFile(string path)
    {
        var list = new List<(EnvironmentVariableTarget, string, string)>();
        EnvironmentVariableTarget? current = null;
        foreach (var rawLine in File.ReadLines(path))
        {
            var line = rawLine.TrimEnd('\r');
            var trimmed = line.Trim();
            if (trimmed.Length == 0 || trimmed.StartsWith('#')) continue;

            if (trimmed.StartsWith('[') && trimmed.EndsWith(']'))
            {
                var section = trimmed[1..^1];
                current = section.Contains("系统", StringComparison.Ordinal) ? EnvironmentVariableTarget.Machine
                    : section.Contains("用户", StringComparison.Ordinal) ? EnvironmentVariableTarget.User
                    : null;
                continue;
            }

            if (current is null) continue;
            var index = line.IndexOf('=');
            if (index <= 0) continue;

            var name = line[..index].Trim();
            if (name.Length == 0) continue;
            list.Add((current.Value, name, line[(index + 1)..]));
        }
        return list;
    }

    /// <summary>
    /// 只写入选中的环境变量（新增或覆盖），不删除本机其他变量；写入后广播 WM_SETTINGCHANGE。
    /// </summary>
    public void RestoreEnvironmentVariables(IEnumerable<EnvironmentVariableEntry> entries)
    {
        var list = entries.ToList();
        if (list.Count == 0)
        {
            Report("没有选中要恢复的环境变量。", MigrationLogLevel.Warning);
            return;
        }

        var added = 0;
        var updated = 0;
        var skipped = 0;

        foreach (var entry in list)
        {
            var isMachine = entry.Target == EnvironmentVariableTarget.Machine;
            var subKeyPath = isMachine ? @"SYSTEM\CurrentControlSet\Control\Session Manager\Environment" : "Environment";

            try
            {
                using var baseKey = isMachine ? Registry.LocalMachine : Registry.CurrentUser;
                using var key = baseKey.OpenSubKey(subKeyPath, writable: true)
                    ?? throw new InvalidOperationException("无法打开环境变量注册表项：" + subKeyPath);

                var exists = key.GetValueNames().Contains(entry.Name, StringComparer.OrdinalIgnoreCase);
                var current = key.GetValue(entry.Name, null, RegistryValueOptions.DoNotExpandEnvironmentNames)?.ToString() ?? "";
                if (exists && string.Equals(current, entry.BackupValue, StringComparison.Ordinal))
                {
                    skipped++;
                    Report($"环境变量值相同，跳过：{entry.Scope} / {entry.Name}", MigrationLogLevel.Info);
                    continue;
                }

                // 含 %...% 的值按 REG_EXPAND_SZ 写回，避免 Path 之类的引用被当成字面量
                var kind = entry.BackupValue.Contains('%') ? RegistryValueKind.ExpandString : RegistryValueKind.String;
                key.SetValue(entry.Name, entry.BackupValue, kind);

                if (exists)
                {
                    updated++;
                    Report($"已更新环境变量：{entry.Scope} / {entry.Name}", MigrationLogLevel.Success);
                }
                else
                {
                    added++;
                    Report($"已新增环境变量：{entry.Scope} / {entry.Name}", MigrationLogLevel.Success);
                }
            }
            catch (Exception ex) when (ex is UnauthorizedAccessException or SecurityException or IOException or InvalidOperationException)
            {
                Report($"写入环境变量失败：{entry.Scope} / {entry.Name}：{ex.Message}", MigrationLogLevel.Warning);
            }
        }

        BroadcastEnvironmentChange();
        Report($"环境变量恢复完成：新增 {added} 个、更新 {updated} 个、值相同跳过 {skipped} 个；新开的程序生效。",
            MigrationLogLevel.Success);
    }

    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern IntPtr SendMessageTimeout(
        IntPtr hWnd, uint msg, UIntPtr wParam, string lParam, uint flags, uint timeout, out UIntPtr result);

    private static void BroadcastEnvironmentChange()
    {
        const uint WM_SETTINGCHANGE = 0x001A;
        const uint SMTO_ABORTIFHUNG = 0x0002;
        try
        {
            // 通知资源管理器等已运行进程刷新环境变量，新启动的程序可直接读到新值
            SendMessageTimeout(new IntPtr(0xFFFF), WM_SETTINGCHANGE, UIntPtr.Zero, "Environment",
                SMTO_ABORTIFHUNG, 5000, out _);
        }
        catch (Exception ex) when (ex is DllNotFoundException or EntryPointNotFoundException)
        {
            // 广播失败不影响已写入注册表的结果
        }
    }

    private void ApplyPhysicalPathMappings(Manifest manifest, IReadOnlyList<PathMapping> mappings)
    {
        using var sm = new ServerManager();
        var changed = false;
        foreach (var siteM in manifest.Sites)
        {
            var mapped = ApplyPathMapping(siteM.PhysicalPath, mappings);
            if (string.Equals(mapped, siteM.PhysicalPath, StringComparison.OrdinalIgnoreCase))
                continue;

            var site = sm.Sites[siteM.Name];
            var vd = site?.Applications["/"]?.VirtualDirectories["/"];
            if (vd is null)
            {
                Report($"站点 {siteM.Name} 不存在，无法应用路径映射。", MigrationLogLevel.Warning);
                continue;
            }

            Report($"物理路径映射：{siteM.Name}  {vd.PhysicalPath} → {mapped}", MigrationLogLevel.Info);
            vd.PhysicalPath = mapped;
            changed = true;
        }
        if (changed)
            sm.CommitChanges();
    }

    internal static string ApplyPathMapping(string path, IReadOnlyList<PathMapping> mappings)
    {
        if (string.IsNullOrEmpty(path)) return path;
        foreach (var mapping in mappings)
        {
            var oldPrefix = mapping.OldPrefix.TrimEnd('\\', '/');
            var newPrefix = mapping.NewPrefix.TrimEnd('\\', '/');
            if (oldPrefix.Length == 0 || newPrefix.Length == 0) continue;

            if (path.Equals(oldPrefix, StringComparison.OrdinalIgnoreCase))
                return newPrefix;

            if (path.StartsWith(oldPrefix + "\\", StringComparison.OrdinalIgnoreCase))
                return newPrefix + path[oldPrefix.Length..];
        }
        return path;
    }

    private Task<string> RunAppCmdAsync(string arguments, CancellationToken ct)
        => RunToolAsync(AppCmdPath, arguments, ct);

    private async Task<string> RunToolAsync(string fileName, string arguments, CancellationToken ct)
    {
        var psi = new ProcessStartInfo
        {
            FileName = fileName,
            Arguments = arguments,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        };

        using var process = new Process { StartInfo = psi };
        if (!process.Start())
            throw new InvalidOperationException("无法启动 " + fileName + "。");

        var stdoutTask = process.StandardOutput.ReadToEndAsync(ct);
        var stderrTask = process.StandardError.ReadToEndAsync(ct);
        await process.WaitForExitAsync(ct);

        var stdout = await stdoutTask;
        var stderr = await stderrTask;
        if (process.ExitCode != 0)
        {
            var detail = string.IsNullOrWhiteSpace(stderr) ? stdout : stderr;
            // 跨机器还原时，应用程序池自定义账号等加密节可能因 machine key 不同而失败
            if (Path.GetFileName(fileName).Equals("appcmd.exe", StringComparison.OrdinalIgnoreCase) &&
                arguments.StartsWith("restore", StringComparison.OrdinalIgnoreCase))
            {
                detail += "\n提示：跨机器还原可能因配置加密密钥不同导致失败，可取消勾选“还原 IIS 配置”，改用 Web Deploy 或手工导入站点配置。";
            }
            throw new InvalidOperationException($"{Path.GetFileName(fileName)} {arguments} 执行失败：{detail.Trim()}");
        }
        return stdout;
    }

    // 数据库文件由 SQL Server 独占持有，且热拷贝会产生不一致备份，必须单独用 BACKUP DATABASE 备份
    private static readonly HashSet<string> ExcludedFileExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".mdf", ".ldf", ".ndf"
    };

    private async Task CopyDirectoryAsync(string src, string dst, CancellationToken ct)
    {
        if (!Directory.Exists(src)) return;

        // 防止备份目录位于站点目录内时产生无限递归复制
        if (IsSameOrSubPath(dst, src))
        {
            Report($"目标路径位于源路径内部，已跳过复制以避免递归：{src} → {dst}", MigrationLogLevel.Warning);
            return;
        }

        try
        {
            Directory.CreateDirectory(dst);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _skippedFileCount++;
            Report($"无法创建目标目录，跳过该目录：{dst}：{ex.Message}", MigrationLogLevel.Warning);
            return;
        }

        string[] files;
        try
        {
            files = Directory.GetFiles(src);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _skippedFileCount++;
            Report($"无法枚举源目录中的文件，跳过该目录：{src}：{ex.Message}", MigrationLogLevel.Warning);
            files = [];
        }

        foreach (var file in files)
        {
            ct.ThrowIfCancellationRequested();
            if (ExcludedFileExtensions.Contains(Path.GetExtension(file)))
            {
                Report($"跳过数据库文件 {Path.GetFileName(file)}：数据库需用 SQL Server BACKUP DATABASE 单独备份。",
                    MigrationLogLevel.Warning);
                continue;
            }
            try
            {
                File.Copy(file, Path.Combine(dst, Path.GetFileName(file)), true);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                // 单个文件被占用或无权访问时不终止整个备份，记录警告后继续
                _skippedFileCount++;
                Report($"跳过无法访问的文件 {file}：{ex.Message}", MigrationLogLevel.Warning);
            }
        }

        string[] dirs;
        try
        {
            dirs = Directory.GetDirectories(src);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _skippedFileCount++;
            Report($"无法枚举源目录中的子目录，跳过：{src}：{ex.Message}", MigrationLogLevel.Warning);
            dirs = [];
        }

        foreach (var dir in dirs)
        {
            ct.ThrowIfCancellationRequested();
            await CopyDirectoryAsync(dir, Path.Combine(dst, Path.GetFileName(dir)), ct);
        }
    }

    /// <summary>
    /// 清空备份目录前的安全校验：拒绝系统关键目录、程序目录及与 IIS 站点目录重合或互为上下级的路径。
    /// </summary>
    public static void ValidateBackupDirectoryForClean(string directory)
    {
        var full = Path.GetFullPath(directory).TrimEnd('\\', '/');
        var root = Path.GetPathRoot(full)?.TrimEnd('\\', '/') ?? "";
        if (full.Equals(root, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("不能清空磁盘根目录：" + full + "，请另选一个单独的子目录作为备份目录。");

        var windows = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
        var userProfile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        // 这些关键目录本身（以及包含它们的上级目录）禁止清空；在其下另建独立子目录是允许的
        var protectedPaths = new[]
        {
            windows,
            Path.Combine(windows, "System32"),
            InetsrvPath,
            Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
            Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),
            userProfile,
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            Path.Combine(userProfile, "Downloads"),
            AppContext.BaseDirectory,
            Environment.CurrentDirectory
        };
        foreach (var path in protectedPaths)
        {
            if (string.IsNullOrEmpty(path)) continue;
            if (IsSameOrSubPath(path, full))
                throw new InvalidOperationException("为安全起见，禁止清空系统、个人或程序目录（或其上级目录）：" + full + "。请另选独立的备份子目录。");
        }

        var appHost = Path.Combine(InetsrvPath, "config", "applicationHost.config");
        if (!File.Exists(appHost)) return;

        using var sm = new ServerManager();
        foreach (var site in sm.Sites)
        {
            var physical = site.Applications["/"]?.VirtualDirectories["/"]?.PhysicalPath;
            if (string.IsNullOrWhiteSpace(physical)) continue;
            var sitePath = Path.GetFullPath(physical).TrimEnd('\\', '/');
            if (IsSameOrSubPath(full, sitePath) || IsSameOrSubPath(sitePath, full))
            {
                throw new InvalidOperationException(
                    $"备份目录与 IIS 站点「{site.Name}」的物理路径（{physical}）重合或互为上下级，清空会删除站点文件，已拒绝执行。请另选独立目录。");
            }
        }
    }

    private async Task ClearBackupDirectoryAsync(string directory, CancellationToken ct)
    {
        if (!Directory.Exists(directory)) return;
        var entries = Directory.GetFileSystemEntries(directory);
        if (entries.Length == 0) return;

        Report($"正在清空备份目录中的旧内容（共 {entries.Length} 项）……", MigrationLogLevel.Info);
        foreach (var entry in entries)
        {
            ct.ThrowIfCancellationRequested();
            try
            {
                if (Directory.Exists(entry))
                    Directory.Delete(entry, true);
                else
                    File.Delete(entry);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                throw new InvalidOperationException(
                    $"清空备份目录失败，无法删除「{entry}」（可能被其他程序占用或权限不足）：{ex.Message}", ex);
            }
        }
        Report("备份目录已清空。", MigrationLogLevel.Success);
    }

    private static bool IsSameOrSubPath(string candidate, string parent)
    {
        var c = Path.GetFullPath(candidate).TrimEnd('\\', '/');
        var p = Path.GetFullPath(parent).TrimEnd('\\', '/');
        return c.Equals(p, StringComparison.OrdinalIgnoreCase) ||
               c.StartsWith(p + "\\", StringComparison.OrdinalIgnoreCase);
    }

    private static string SanitizeFileName(string name)
    {
        var invalid = Path.GetInvalidFileNameChars();
        var sb = new System.Text.StringBuilder(name.Length);
        foreach (var ch in name)
            sb.Append(invalid.Contains(ch) ? '_' : ch);
        return sb.ToString().TrimEnd(' ', '.');
    }
}
