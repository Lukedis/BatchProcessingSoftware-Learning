using System;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Platform.Storage;

namespace BatchProcessingSoftware.Services;

public class FileService(Func<TopLevel?> topLevel)
{
    public async Task<string[]> FilePicker(string title, bool allowMultiple = false, FilePickerFileType[]? fileTypes = null)
    {
        fileTypes ??= [FilePickerFileTypes.All];

        var topLevelVisual = topLevel();

        if (topLevelVisual is null) return [];

        var files = await topLevelVisual.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            AllowMultiple = allowMultiple,
            Title = title,
            FileTypeFilter = fileTypes
        });

        return
        [
            .. files.Select(file => file.Path.IsAbsoluteUri ? file.Path.LocalPath : file.Path.OriginalString)
        ];
    }
}