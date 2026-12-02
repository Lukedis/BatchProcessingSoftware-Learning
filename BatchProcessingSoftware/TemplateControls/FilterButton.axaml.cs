using Avalonia;
using Avalonia.Controls;

namespace BatchProcessingSoftware.TemplateControls;

public class FilterButton : Button
{
    public static readonly StyledProperty<string?> TextProperty =
        AvaloniaProperty.Register<FilterButton, string?>(
            nameof(Text));

    public static readonly StyledProperty<bool> IsActiveProperty =
        AvaloniaProperty.Register<FilterButton, bool>(
            nameof(IsActive));

    public FilterButton()
    {
        if (Avalonia.Controls.Design.IsDesignMode) Text = "所有";
    }

    public string? Text
    {
        get => GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public bool IsActive
    {
        get => GetValue(IsActiveProperty);
        set => SetValue(IsActiveProperty, value);
    }
}