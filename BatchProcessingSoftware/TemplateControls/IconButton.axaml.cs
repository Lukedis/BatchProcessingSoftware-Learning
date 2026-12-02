using Avalonia;
using Avalonia.Controls;

namespace BatchProcessingSoftware.TemplateControls;

public class IconButton : Button
{
    public static readonly StyledProperty<string> IconTextProperty = AvaloniaProperty.Register<IconButton, string>(
        nameof(IconText));

    public static readonly StyledProperty<string> ButtonContentProperty = AvaloniaProperty.Register<IconButton, string>(
        nameof(ButtonContent));

    public string IconText
    {
        get => GetValue(IconTextProperty);
        set => SetValue(IconTextProperty, value);
    }

    public string ButtonContent
    {
        get => GetValue(ButtonContentProperty);
        set => SetValue(ButtonContentProperty, value);
    }
}