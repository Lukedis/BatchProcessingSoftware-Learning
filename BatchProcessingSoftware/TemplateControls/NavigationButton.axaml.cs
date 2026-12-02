using Avalonia;
using Avalonia.Controls;

namespace BatchProcessingSoftware.TemplateControls;

public class NavigationButton : Button
{
    public static readonly StyledProperty<string> IconTextProperty = AvaloniaProperty.Register<NavigationButton, string>(
        nameof(IconText));

    public string IconText
    {
        get => GetValue(IconTextProperty);
        set => SetValue(IconTextProperty, value);
    }

    public static readonly StyledProperty<string> ButtonContentProperty = AvaloniaProperty.Register<NavigationButton, string>(
        nameof(ButtonContent));

    public string ButtonContent
    {
        get => GetValue(ButtonContentProperty);
        set => SetValue(ButtonContentProperty, value);
    }

    public static readonly StyledProperty<bool> IsSelectedProperty = AvaloniaProperty.Register<NavigationButton, bool>(
        nameof(IsSelected));

    public bool IsSelected
    {
        get => GetValue(IsSelectedProperty);
        set => SetValue(IsSelectedProperty, value);
    }

}