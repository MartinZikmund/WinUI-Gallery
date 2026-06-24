// Uno replacement for WinUIGallery/Helpers/VersionHelper.cs.
// Upstream reports the Windows App SDK / WindowsAppRuntime version; on Uno we report
// the Uno Platform (Uno.UI) version instead.

namespace WinUIGallery.Helpers;

internal static partial class VersionHelper
{
    private static string UnoVersion =>
        typeof(Microsoft.UI.Xaml.Application).Assembly.GetName().Version?.ToString() ?? "unknown";

    public static string WinAppSdkDetails => $"Uno Platform {UnoVersion}";

    public static string WinAppSdkRuntimeDetails => $"Uno Platform (Skia) {UnoVersion}";
}
