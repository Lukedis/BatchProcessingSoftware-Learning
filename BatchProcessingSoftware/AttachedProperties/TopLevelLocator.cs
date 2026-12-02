using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Microsoft.Extensions.DependencyInjection;

namespace BatchProcessingSoftware.AttachedProperties;

public static class TopLevelLocator
{
    private static WeakReference<TopLevel>? _topLevel;

    // 创建附加属性
    public static readonly AvaloniaProperty<bool> CaptureTopLevelProperty =
        AvaloniaProperty.RegisterAttached<Control, bool>("TopLevel", typeof(TopLevelLocator));

    static TopLevelLocator()
    {
        CaptureTopLevelProperty.Changed.AddClassHandler<Control>((control, e) =>
        {
            var enabled = e.NewValue is true;

            control.AttachedToVisualTree -= ControlOnAttachedToVisualTree;

            if (!enabled) return;

            control.AttachedToVisualTree += ControlOnAttachedToVisualTree;

            TryCaptureTopLevel(control);
        });
    }

    public static bool GetCaptureTopLevel(Control control)
    {
        return control.GetValue<bool>(CaptureTopLevelProperty);
    }

    public static void SetCaptureTopLevel(Control control, bool value)
    {
        control.SetValue(CaptureTopLevelProperty, value);
    }

    private static void ControlOnAttachedToVisualTree(object? sender, VisualTreeAttachmentEventArgs e)
    {
        if (sender is Control control)
            TryCaptureTopLevel(control);
    }

    private static void TryCaptureTopLevel(Control control)
    {
        try
        {
            // 获取当前控件的顶层元素
            var topLevel = TopLevel.GetTopLevel(control);

            if (topLevel != null)
                _topLevel = new WeakReference<TopLevel>(topLevel);
        }
        catch (Exception e)
        {
            // Ignored
        }
    }

    public static void AddTopLevelProvider(this IServiceCollection collection)
    {
        collection.AddSingleton<Func<TopLevel?>>(x => () =>
        {
            // 获取设计时都顶层
            if (Avalonia.Controls.Design.IsDesignMode)
            {
                TopLevel? topLevel = null;

                _topLevel?.TryGetTarget(out topLevel);

                return topLevel;
            }

            // 程序运行时的顶层
            if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime topWindow)
                return TopLevel.GetTopLevel(topWindow.MainWindow);

            return null;
        });
    }
}