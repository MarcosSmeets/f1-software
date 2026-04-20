using Avalonia.Controls;
using Avalonia.Platform.Storage;

namespace AeroLab.App.Services;

/// <summary>Holds main window reference for StorageProvider pickers.</summary>
public static class AppFileDialogs
{
    public static Window? MainWindow { get; set; }

    public static async Task<IStorageFolder?> PickFolderAsync(string title)
    {
        if (MainWindow is null)
        {
            return null;
        }

        var opts = new FolderPickerOpenOptions { Title = title, AllowMultiple = false };
        IReadOnlyList<IStorageFolder> folders = await MainWindow.StorageProvider.OpenFolderPickerAsync(opts);
        return folders.Count > 0 ? folders[0] : null;
    }

    public static async Task<IStorageFile?> PickCsvAsync(string title)
    {
        if (MainWindow is null)
        {
            return null;
        }

        var opts = new FilePickerOpenOptions
        {
            Title = title,
            AllowMultiple = false,
            FileTypeFilter =
            [
                new FilePickerFileType("CSV") { Patterns = ["*.csv"] },
            ],
        };

        IReadOnlyList<IStorageFile> files = await MainWindow.StorageProvider.OpenFilePickerAsync(opts);
        return files.Count > 0 ? files[0] : null;
    }

    public static string? TryLocalPath(IStorageFolder folder)
    {
        Uri u = folder.Path;
        return u.IsAbsoluteUri ? u.LocalPath : null;
    }
}
