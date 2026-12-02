using System.Drawing;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Color = Avalonia.Media.Color;

namespace BatchProcessingSoftware.Controls;

public partial class HeaderBanner : UserControl
{
    public static readonly StyledProperty<string?> Heading1Property = AvaloniaProperty.Register<HeaderBanner, string?>(
        nameof(Heading1));

    public static readonly StyledProperty<string?> Heading2Property = AvaloniaProperty.Register<HeaderBanner, string?>(
        nameof(Heading2));

    public static readonly StyledProperty<string?> IconTextProperty = AvaloniaProperty.Register<HeaderBanner, string?>(
        nameof(IconText));

    public HeaderBanner()
    {
        InitializeComponent();

        // 设计时的属性
        if (Avalonia.Controls.Design.IsDesignMode)
        {
            if (Application.Current != null)
            {
                SetValue(BackgroundProperty, new SolidColorBrush(Color.Parse("#FF1B1B1D")));
                SetValue(ForegroundProperty, new SolidColorBrush(Color.Parse("#F5F5F7")));
            }

            Heading1 = "没有链接";
            Heading2 = "操作下面的文件";
            IconText = "\xED46";
        }

        DataContext = this;
    }

    public string? Heading1
    {
        get => GetValue(Heading1Property);
        set => SetValue(Heading1Property, value);
    }

    public string? Heading2
    {
        get => GetValue(Heading2Property);
        set => SetValue(Heading2Property, value);
    }

    public string? IconText
    {
        get => GetValue(IconTextProperty);
        set => SetValue(IconTextProperty, value);
    }
}