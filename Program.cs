namespace IisSiteMigrator;

static class Program
{
    /// <summary>
    /// 应用程序的主入口点。
    /// </summary>
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        if (!ConfirmLicense())
            return;

        Application.Run(new MainForm());
    }

    /// <summary>
    /// 启动时展示授权协议，用户明确同意后方可进入程序。
    /// </summary>
    private static bool ConfirmLicense()
    {
        var text =
            $"欢迎使用「IIS 站点一键备份与恢复工具」v{Application.ProductVersion}。\n\n" +
            "本软件受《授权协议》保护，著作权归作者 LuoCoreOpenCode 所有。\n" +
            "使用本软件前，请先联系作者获取授权；未经授权，任何个人或组织\n" +
            "不得运行、复制、修改、分发本软件或将其用于商业、生产环境。\n\n" +
            "联系作者获取授权：\n" +
            "  · GitHub：github.com/LuoCoreOpenCode/iisSiteMigrator\n" +
            "  · 微信公众号：扫描项目 README 中的二维码关注后留言\n\n" +
            "点击「是」表示您已阅读并同意《授权协议》并继续使用；\n" +
            "点击「否」退出程序。";

        var result = MessageBox.Show(
            text,
            "授权协议 - IIS 站点一键备份与恢复工具",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Information,
            MessageBoxDefaultButton.Button2);

        return result == DialogResult.Yes;
    }
}
