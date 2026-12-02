using Avalonia;
using Avalonia.Controls;

namespace BatchProcessingSoftware.TemplateControls;

public class SortColumnHeader : Button
{
    public static readonly StyledProperty<string?> TextProperty = AvaloniaProperty.Register<SortColumnHeader, string?>(
        nameof(Text));

    public static readonly StyledProperty<string?> SortArrowProperty =
        AvaloniaProperty.Register<SortColumnHeader, string?>(
            nameof(SortArrow));

    public static readonly StyledProperty<bool> IsSortActiveProperty =
        AvaloniaProperty.Register<SortColumnHeader, bool>(
            nameof(IsSortActive));

    public SortColumnHeader()
    {
        if (Avalonia.Controls.Design.IsDesignMode)
        {
            Text = "JOB NAME";
            SortArrow = "△";
        }
    }

    public string? Text
    {
        get => GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public string? SortArrow
    {
        get => GetValue(SortArrowProperty);
        set => SetValue(SortArrowProperty, value);
    }

    public bool IsSortActive
    {
        get => GetValue(IsSortActiveProperty);
        set => SetValue(IsSortActiveProperty, value);
    }
}