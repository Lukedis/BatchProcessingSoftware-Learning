using Avalonia;
using Avalonia.Controls;

namespace BatchProcessingSoftware.TemplateControls;

public class CloseAppButton : Button
{
    public static readonly StyledProperty<string> IconTextProperty = AvaloniaProperty.Register<CloseAppButton, string>(
        nameof(IconText));

    public string IconText
    {
        get => GetValue(IconTextProperty);
        set => SetValue(IconTextProperty, value);
    }

    public CloseAppButton()
    {
        IconText = "\xEB97";
    }
}