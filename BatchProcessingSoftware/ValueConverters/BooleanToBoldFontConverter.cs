using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace BatchProcessingSoftware.ValueConverters;

public class BooleanToBoldFontConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not bool hasChanged) return null;

        return hasChanged ? FontWeight.Bold : FontWeight.Normal;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}