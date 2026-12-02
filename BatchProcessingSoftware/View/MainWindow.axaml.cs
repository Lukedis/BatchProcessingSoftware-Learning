using Avalonia.Controls;
using Avalonia.Input;

namespace BatchProcessingSoftware.View;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    /// <summary>
    /// 标题栏拖动窗口
    /// </summary>
    private void TitleBar_OnPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (e.Handled)
            return;

        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            return;

        BeginMoveDrag(e);
    }

    /// <summary>
    /// 关闭按钮
    /// </summary>
    private void CloseButton_OnPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        e.Handled = true;

        Close();
    }

    /// <summary>
    /// 最小化按钮
    /// </summary>
    private void MinimizeButton_OnPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        e.Handled = true;

        WindowState = WindowState.Minimized;
    }

    /// <summary>
    /// 最大化 / 还原
    /// </summary>
    private void MaximizeButton_OnPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        e.Handled = true;

        WindowState = WindowState == WindowState.Maximized
            ? WindowState.Normal
            : WindowState.Maximized;
    }
}