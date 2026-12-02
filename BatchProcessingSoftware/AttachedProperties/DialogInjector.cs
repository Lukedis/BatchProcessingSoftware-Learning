using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Layout;
using Avalonia.Media;

namespace BatchProcessingSoftware.AttachedProperties;

public static class DialogInjector
{
    public static readonly AttachedProperty<bool> AddDesignTimeDialogProperty =
        AvaloniaProperty.RegisterAttached<Control, bool>("AddDialog", typeof(DialogInjector));
    public static void SetAddDesignTimeDialog(Control obj, bool value) => obj.SetValue(AddDesignTimeDialogProperty, value);
    public static bool GetAddDesignTimeDialog(Control obj) => obj.GetValue(AddDesignTimeDialogProperty);

    // 设计时的对话框网格
    private static WeakReference<Grid>? _designTimeOverlayGrid;
    // 设计时显示的对话框
    private static WeakReference<ContentPresenter>? _designTimeDialogControl;

    static DialogInjector()
    {
        AddDesignTimeDialogProperty.Changed.AddClassHandler<Control>((control, e) =>
        {
            var enabled = e.NewValue is true;

            control.AttachedToVisualTree -= ControlOnAttachedToVisualTree;

            if (!enabled) return;

            control.AttachedToVisualTree += ControlOnAttachedToVisualTree;

            // 尝试注入对话框遮罩层
            TryInjectOverlay(control);
        });
    }

    private static void ControlOnAttachedToVisualTree(object? sender, VisualTreeAttachmentEventArgs e)
    {
        if (sender is Control control)
        {
            TryInjectOverlay(control);
        }
    }

    private static void TryInjectOverlay(Control control)
    {
        if (!Avalonia.Controls.Design.IsDesignMode)
            return;

        try
        {
            // 获取控件中的原始内容
            var originalContent = control switch
            {
                UserControl uc => uc.Content as Control,
                Window window => window.Content as Control,
                _ => null
            };

            if (originalContent == null)
                return;

            const string gridId = "DesignerDialogOverlay";

            // 确保只弹出一次
            if (originalContent is Grid grid && grid.Children.OfType<Grid>().Any(f => f.Name == gridId))
                return;

            // 创建一个新的网格容器来容纳对话框遮罩层与原始内容
            var newContainer = new Grid
            {
                HorizontalAlignment = HorizontalAlignment.Stretch,
                VerticalAlignment = VerticalAlignment.Stretch,
            };

            switch (control)
            {
                // 更新控件中的内容(把原始的内容变成了添加遮罩层网格的内容)
                case UserControl userControl:
                    userControl.Content = newContainer;
                    break;
                case Window window:
                    window.Content = newContainer;
                    break;
            }

            // 创建对话框遮罩层
            var dialogOverlayGrid = new Grid
            {
                Name =  gridId,
                HorizontalAlignment = HorizontalAlignment.Stretch,
                VerticalAlignment = VerticalAlignment.Stretch,
                IsHitTestVisible =  false,
                IsVisible = false,
                [Visual.ZIndexProperty] = 10000
            };

            // 创建对话框显示控件
            var dialogControl = new ContentPresenter
            {
                HorizontalContentAlignment = HorizontalAlignment.Center,
                VerticalContentAlignment = VerticalAlignment.Center,
            };

            // 将对话框遮罩层网格添加到新的容器中
            dialogOverlayGrid.Children.Add(new Border{Background = Brushes.Black, Opacity = 0.5});
            dialogOverlayGrid.Children.Add(dialogControl);

            // 添加原始内容到新的网格中
            newContainer.Children.Add(originalContent);
            newContainer.Children.Add(dialogOverlayGrid);

            // 存储弱引用
            _designTimeOverlayGrid = new WeakReference<Grid>(dialogOverlayGrid);
            _designTimeDialogControl = new WeakReference<ContentPresenter>(dialogControl);
        }
        catch (Exception e)
        {
            // Ignored
        }
    }

    public static bool TryShow(Control dialogView)
    {
        if (!Avalonia.Controls.Design.IsDesignMode)
            return false;

        if (_designTimeOverlayGrid?.TryGetTarget(out var designTimeOverlayGrid) != true || designTimeOverlayGrid == null)
            return false;

        if (_designTimeDialogControl?.TryGetTarget(out var designTimeDialogControl) != true || designTimeDialogControl == null)
            return false;

        designTimeDialogControl.Content = dialogView;
        designTimeOverlayGrid.IsVisible = true;
        designTimeOverlayGrid.IsHitTestVisible = true;

        return true;
    }

    public static void Close()
    {
        if (!Avalonia.Controls.Design.IsDesignMode)
            return;

        if (_designTimeOverlayGrid?.TryGetTarget(out var overlayGrid) == true)
        {
            overlayGrid.IsVisible = false;
            overlayGrid.IsHitTestVisible = false;
        }

        if (_designTimeDialogControl?.TryGetTarget(out var dialogControl) == true)
            dialogControl.Content = null;
    }
}