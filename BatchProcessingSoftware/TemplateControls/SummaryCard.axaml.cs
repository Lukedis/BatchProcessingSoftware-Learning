using Avalonia;
using Avalonia.Controls;

namespace BatchProcessingSoftware.TemplateControls;

public class SummaryCard : Button
{
    public static readonly StyledProperty<string?> TitleProperty = AvaloniaProperty.Register<SummaryCard, string?>(
        nameof(Title));

    public static readonly StyledProperty<string?> SubTitleProperty = AvaloniaProperty.Register<SummaryCard, string?>(
        nameof(SubTitle));

    public static readonly StyledProperty<string?> ValueProperty = AvaloniaProperty.Register<SummaryCard, string?>(
        nameof(Value));

    public static readonly StyledProperty<bool> IsActiveProperty = AvaloniaProperty.Register<SummaryCard, bool>(
        nameof(IsActive));

    public SummaryCard()
    {
        if (Avalonia.Controls.Design.IsDesignMode)
        {
            Title = "TOTAL JOBS";
            SubTitle = "3 current Running";
            Value = "12";
        }
    }

    public string? Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public string? SubTitle
    {
        get => GetValue(SubTitleProperty);
        set => SetValue(SubTitleProperty, value);
    }

    public string? Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    public bool IsActive
    {
        get => GetValue(IsActiveProperty);
        set => SetValue(IsActiveProperty, value);
    }
}