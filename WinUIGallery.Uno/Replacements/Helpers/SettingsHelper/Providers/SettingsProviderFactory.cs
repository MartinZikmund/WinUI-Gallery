// Uno replacement for the gallery's SettingsProviderFactory.
// Upstream picks an ApplicationData-backed provider (Microsoft.Windows.Storage) when packaged.
// The Uno head always runs unpackaged, so it always uses the cross-platform file-based provider.

using System;
using System.IO;

namespace WinUIGallery.Helpers;

public static partial class SettingsProviderFactory
{
    public static ISettingsProvider CreateProvider()
    {
        var folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            ProcessInfoHelper.ProductName);

        Directory.CreateDirectory(folder);
        return new JsonSettingsProvider(Path.Combine(folder, "AppConfig.json"));
    }
}
