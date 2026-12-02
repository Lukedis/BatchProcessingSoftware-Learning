using System;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Platform.Storage;

namespace BatchProcessingSoftware.Services;

public class FolderService(Func<TopLevel?> topLevel)
{
    public async Task<string?> FolderPicker()
    {
        var topLevelVisual = topLevel();

        if (topLevelVisual == null)
            return null;

        var folder = await topLevelVisual.StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
        {
            AllowMultiple = true,
            Title = "请选择文件夹"
        });

        var path = folder.FirstOrDefault()?.Path;

        if (path == null) return null;

        return path.IsAbsoluteUri ? path.LocalPath : path.OriginalString;
    }
}