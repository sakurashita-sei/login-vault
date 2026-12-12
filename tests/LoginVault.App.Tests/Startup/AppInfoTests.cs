using System.Windows.Controls;
using System.Windows.Documents;
using LoginVault.App.Startup;
using LoginVault.App.Tests.Support;
using LoginVault.App.Views;

namespace LoginVault.App.Tests.Startup;

public class AppInfoTests
{
    [Fact]
    public void Facts_ComeFromDirectoryBuildProps()
    {
        Assert.Equal("Login Vault", AppInfo.ProductName);
        Assert.Equal(AppVersion.Product, AppInfo.Version);
        Assert.Contains("sakurashita-sei", AppInfo.Copyright, StringComparison.Ordinal);
        Assert.Equal("MIT License", AppInfo.License);
        Assert.StartsWith("https://github.com/", AppInfo.RepositoryUrl, StringComparison.Ordinal);
    }

    [Fact]
    public void AboutWindow_ShowsTheFacts()
    {
        UiThread.Invoke(() =>
        {
            UiThread.EnsureApplication();
            var window = new AboutWindow();
            try
            {
                Assert.Equal("バージョン情報", window.Title);
                Assert.Equal(AppInfo.ProductName, ((TextBlock)window.FindName("ProductText")).Text);
                Assert.Equal("バージョン " + AppVersion.Product, ((TextBlock)window.FindName("VersionText")).Text);
                Assert.Equal(AppInfo.Copyright, ((TextBlock)window.FindName("CopyrightText")).Text);
                Assert.Equal(new Uri(AppInfo.RepositoryUrl), ((Hyperlink)window.FindName("RepositoryLink")).NavigateUri);
            }
            finally
            {
                window.Close();
            }
        });
    }
}
