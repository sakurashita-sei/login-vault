using System.Reflection;

namespace LoginVault.App.Startup;

/// <summary>Product facts shown in the About dialog. Name, version and copyright come from Directory.Build.props via assembly attributes.</summary>
public static class AppInfo
{
    public const string RepositoryUrl = "https://github.com/sakurashita-sei/login-vault";

    public const string License = "MIT License";

    public const string Description = "個人用・ローカル専用のログイン情報管理アプリ。データはこの PC の中だけに、暗号化した 1 つのファイルとして保存されます。";

    public static string ProductName { get; } = ReadAttribute<AssemblyProductAttribute>(a => a.Product) ?? "Login Vault";

    public static string Version => AppVersion.Product;

    public static string Copyright { get; } = ReadAttribute<AssemblyCopyrightAttribute>(a => a.Copyright) ?? string.Empty;

    private static string? ReadAttribute<T>(Func<T, string> select)
        where T : Attribute
    {
        var attribute = typeof(AppInfo).Assembly.GetCustomAttribute<T>();
        var value = attribute is null ? null : select(attribute);
        return string.IsNullOrWhiteSpace(value) ? null : value;
    }
}
