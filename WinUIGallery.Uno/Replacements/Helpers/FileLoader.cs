// Uno replacement for WinUIGallery/Helpers/FileLoader.cs.
// Upstream resolves Content assets through a physical filesystem path
// (AppContext.BaseDirectory), which has no meaning on WASM (there is no local
// filesystem). Every Uno head packages these files as Content, so we load them
// uniformly via the ms-appx:/// scheme, which works across Desktop/WASM/mobile.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Windows.Storage;

namespace WinUIGallery.Helpers;

internal partial class FileLoader
{
    public static async Task<string> LoadText(string relativeFilePath)
    {
        var file = await StorageFile.GetFileFromApplicationUriAsync(new Uri("ms-appx:///" + relativeFilePath));
        return await FileIO.ReadTextAsync(file);
    }

    public static async Task<IList<string>> LoadLines(string relativeFilePath)
    {
        string fileContents = await LoadText(relativeFilePath);
        return fileContents.Split(Environment.NewLine).ToList();
    }
}
