// Uno replacement for WinUIGallery/Helpers/VersionHelper.cs.
// Upstream reports the Windows App SDK / WindowsAppRuntime version; on Uno we report
// the Uno Platform (Uno.UI) version instead. Uno.UI ships a fixed placeholder
// AssemblyVersion (255.255.255.255), so we read the informational/file version, which
// carries the real package version.

using System.Reflection;

namespace WinUIGallery.Helpers;

internal static partial class VersionHelper
{
    private static readonly string UnoVersion = ResolveUnoVersion();

    public static string WinAppSdkDetails => $"Uno Platform {UnoVersion}";

    public static string WinAppSdkRuntimeDetails => $"Uno Platform (Skia) {UnoVersion}";

    private static string ResolveUnoVersion()
    {
        var assembly = typeof(Microsoft.UI.Xaml.Application).Assembly;

        var informational = assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;
        if (!string.IsNullOrEmpty(informational))
        {
            // Drop build metadata (e.g. "+<commit-sha>") for a cleaner display.
            var plus = informational.IndexOf('+');
            return plus >= 0 ? informational[..plus] : informational;
        }

        var fileVersion = assembly.GetCustomAttribute<AssemblyFileVersionAttribute>()?.Version;
        if (!string.IsNullOrEmpty(fileVersion))
        {
            return fileVersion;
        }

        return assembly.GetName().Version?.ToString() ?? "unknown";
    }
}
