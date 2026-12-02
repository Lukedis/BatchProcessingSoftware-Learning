using System;
using System.Collections.Generic;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using BatchProcessingSoftware.Core.SolidWorks;

namespace BatchProcessingSoftware.ValueConverters;

public class SolidWorksFileIconConverter : IValueConverter
{
    // 字典缓存
    private static readonly Dictionary<SolidWorksFileType, Bitmap> Icons = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not SolidWorksFileType fileType)
            return null;

        // 判断是否有类型
        if (Icons.TryGetValue(fileType, out var bitmap))
            return bitmap;

        var path = fileType switch
        {
            SolidWorksFileType.Part =>
                "avares://BatchProcessingSoftware/Assets/SolidWorks/part.png",
            SolidWorksFileType.Assembly =>
                "avares://BatchProcessingSoftware/Assets/SolidWorks/Assembly.png",
            SolidWorksFileType.Drawing =>
                "avares://BatchProcessingSoftware/Assets/SolidWorks/drawing.png",
            _ => throw new ArgumentOutOfRangeException()
        };

        bitmap = new Bitmap(AssetLoader.Open(new Uri(path)));

        Icons[fileType] = bitmap;

        return bitmap;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}