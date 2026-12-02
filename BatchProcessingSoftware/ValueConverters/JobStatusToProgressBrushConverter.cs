using System;
using System.Globalization;
using Avalonia;
using Avalonia.Data.Converters;
using Avalonia.Media;
using BatchProcessingSoftware.Enum;

namespace BatchProcessingSoftware.ValueConverters;

public class JobStatusToProgressBrushConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not JobStatus status)
            return Brushes.Gray;

        return status switch
        {
            JobStatus.Running => new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0, 0.5, RelativeUnit.Relative),
                EndPoint = new RelativePoint(1, 0.5, RelativeUnit.Relative),
                GradientStops =
                    [new GradientStop(Color.Parse("#06b6d4"), 0), new GradientStop(Color.Parse("#6366f1"), 1)]
            },
            JobStatus.Success => new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0, 0.5, RelativeUnit.Relative),
                EndPoint = new RelativePoint(1, 0.5, RelativeUnit.Relative),
                GradientStops =
                    [new GradientStop(Color.Parse("#22c55e"), 0), new GradientStop(Color.Parse("#16a34a"), 1)]
            },
            JobStatus.Failed => new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0, 0.5, RelativeUnit.Relative),
                EndPoint = new RelativePoint(1, 0.5, RelativeUnit.Relative),
                GradientStops =
                    [new GradientStop(Color.Parse("#ef4444"), 0), new GradientStop(Color.Parse("#dc2626"), 1)]
            },
            JobStatus.Paused => new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0, 0.5, RelativeUnit.Relative),
                EndPoint = new RelativePoint(1, 0.5, RelativeUnit.Relative),
                GradientStops =
                    [new GradientStop(Color.Parse("#f59e0b"), 0), new GradientStop(Color.Parse("#d97706"), 1)]
            },
            _ => Brushes.Gray
        };
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}