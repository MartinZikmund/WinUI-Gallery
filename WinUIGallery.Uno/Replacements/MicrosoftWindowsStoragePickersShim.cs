// Uno has no Microsoft.Windows.Storage.Pickers (WinAppSDK 1.8 pickers), so this maps the subset the
// gallery samples use onto Uno's Windows.Storage.Pickers.

using Microsoft.UI;
using Windows.Storage;
using LegacyPickers = Windows.Storage.Pickers;

namespace Microsoft.Windows.Storage.Pickers;

public enum PickerLocationId
{
    DocumentsLibrary = 0,
    ComputerFolder = 1,
    Desktop = 2,
    Downloads = 3,
    MusicLibrary = 5,
    PicturesLibrary = 6,
    VideosLibrary = 7,
    Objects3D = 8,
    Unspecified = 9,
}

public enum PickerViewMode
{
    List = 0,
    Thumbnail = 1,
}

public sealed class PickFileResult
{
    internal PickFileResult(string path) => Path = path;

    public string Path { get; }
}

public sealed class PickFolderResult
{
    internal PickFolderResult(string path) => Path = path;

    public string Path { get; }
}

public sealed class FileOpenPicker
{
    public FileOpenPicker(WindowId windowId)
    {
    }

    public string CommitButtonText { get; set; } = string.Empty;

    public IList<string> FileTypeFilter { get; } = new List<string>();

    public string SuggestedFolder { get; set; } = string.Empty;

    public PickerLocationId SuggestedStartLocation { get; set; } = PickerLocationId.Unspecified;

    public PickerViewMode ViewMode { get; set; }

    public async Task<PickFileResult?> PickSingleFileAsync()
    {
        StorageFile? file = await CreatePicker().PickSingleFileAsync();
        return file is null ? null : new PickFileResult(file.Path);
    }

    public async Task<IReadOnlyList<PickFileResult>> PickMultipleFilesAsync()
    {
        var files = await CreatePicker().PickMultipleFilesAsync();
        return files.Select(f => new PickFileResult(f.Path)).ToList();
    }

    private LegacyPickers.FileOpenPicker CreatePicker()
    {
        LegacyPickers.FileOpenPicker picker = new()
        {
            CommitButtonText = CommitButtonText,
            SuggestedStartLocation = (LegacyPickers.PickerLocationId)SuggestedStartLocation,
            ViewMode = (LegacyPickers.PickerViewMode)ViewMode,
        };

        foreach (var type in FileTypeFilter.DefaultIfEmpty("*"))
        {
            picker.FileTypeFilter.Add(type);
        }

        return picker;
    }
}

public sealed class FileSavePicker
{
    public FileSavePicker(WindowId windowId)
    {
    }

    public string CommitButtonText { get; set; } = string.Empty;

    public string DefaultFileExtension { get; set; } = string.Empty;

    public IDictionary<string, IList<string>> FileTypeChoices { get; } = new Dictionary<string, IList<string>>();

    public string SuggestedFileName { get; set; } = string.Empty;

    public string SuggestedFolder { get; set; } = string.Empty;

    public PickerLocationId SuggestedStartLocation { get; set; } = PickerLocationId.Unspecified;

    public async Task<PickFileResult?> PickSaveFileAsync()
    {
        LegacyPickers.FileSavePicker picker = new()
        {
            CommitButtonText = CommitButtonText,
            DefaultFileExtension = DefaultFileExtension,
            SuggestedFileName = SuggestedFileName,
            SuggestedStartLocation = (LegacyPickers.PickerLocationId)SuggestedStartLocation,
        };

        foreach (var choice in FileTypeChoices)
        {
            picker.FileTypeChoices.Add(choice.Key, choice.Value);
        }

        StorageFile? file = await picker.PickSaveFileAsync();
        return file is null ? null : new PickFileResult(file.Path);
    }
}

public sealed class FolderPicker
{
    public FolderPicker(WindowId windowId)
    {
    }

    public string CommitButtonText { get; set; } = string.Empty;

    public PickerLocationId SuggestedStartLocation { get; set; } = PickerLocationId.Unspecified;

    public PickerViewMode ViewMode { get; set; }

    public async Task<PickFolderResult?> PickSingleFolderAsync()
    {
        LegacyPickers.FolderPicker picker = new()
        {
            CommitButtonText = CommitButtonText,
            SuggestedStartLocation = (LegacyPickers.PickerLocationId)SuggestedStartLocation,
            ViewMode = (LegacyPickers.PickerViewMode)ViewMode,
        };
        picker.FileTypeFilter.Add("*");

        StorageFolder? folder = await picker.PickSingleFolderAsync();
        return folder is null ? null : new PickFolderResult(folder.Path);
    }
}
