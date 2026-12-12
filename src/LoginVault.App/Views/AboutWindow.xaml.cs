using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Navigation;
using LoginVault.App.Startup;

namespace LoginVault.App.Views;

/// <summary>Product name, version, copyright, license and repository link (D-058).</summary>
public partial class AboutWindow : Window
{
    public AboutWindow()
    {
        InitializeComponent();
        ProductText.Text = AppInfo.ProductName;
        VersionText.Text = "バージョン " + AppInfo.Version;
        DescriptionText.Text = AppInfo.Description;
        CopyrightText.Text = AppInfo.Copyright;
        LicenseText.Text = "ライセンス: " + AppInfo.License;
        RepositoryText.Text = AppInfo.RepositoryUrl;
        RepositoryLink.NavigateUri = new Uri(AppInfo.RepositoryUrl);
    }

    private void RepositoryLink_RequestNavigate(object sender, RequestNavigateEventArgs e)
    {
        e.Handled = true;
        // 開く先は固定の定数だけ（保管庫の値は渡さない）。ブラウザーを起動できなくても画面は閉じない
        try
        {
            Process.Start(new ProcessStartInfo(AppInfo.RepositoryUrl) { UseShellExecute = true })?.Dispose();
        }
        catch (Win32Exception)
        {
        }
        catch (InvalidOperationException)
        {
        }
    }
}
