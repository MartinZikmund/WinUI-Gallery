// Uno replacement for the gallery's SettingsProviderFactory.
// Upstream picks an ApplicationData-backed provider (Microsoft.Windows.Storage) when packaged.
// The Uno head always runs unpackaged, so it uses the cross-platform file-based provider,
// rooted in ApplicationData.Current.LocalFolder — the location Uno persists on every target
// (including the WASM IndexedDB-backed filesystem). This deliberately avoids
// Process.GetCurrentProcess() (ProcessInfoHelper) and Environment.GetFolderPath, both of
// which throw PlatformNotSupportedException on browser-wasm.

using System.IO;
using Windows.Storage;

namespace WinUIGallery.Helpers;

public static partial class SettingsProviderFactory
{
    public static ISettingsProvider CreateProvider()
    {
        var folder = ApplicationData.Current.LocalFolder.Path;
        return new JsonSettingsProvider(Path.Combine(folder, "AppConfig.json"));
    }
}
