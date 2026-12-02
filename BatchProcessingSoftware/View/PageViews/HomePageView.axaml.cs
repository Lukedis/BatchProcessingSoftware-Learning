using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using BatchProcessingSoftware.ViewModel;
using BatchProcessingSoftware.ViewModel.PageViewModels;

namespace BatchProcessingSoftware.View.PageViews;

public partial class HomePageView : UserControl
{
    public HomePageView()
    {
        InitializeComponent();
    }

    private void ActionList_OnPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (sender is not Control)
            return;

        var point = e.GetCurrentPoint(ActionListBox);

        if (point.Properties.PointerUpdateKind != PointerUpdateKind.RightButtonPressed) return;

        // 弹出控件
        FlyoutBase.ShowAttachedFlyout(ActionListBox);

        e.Handled = true;
    }

    private void ActionContextMenu_OnPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (DataContext is not HomePageViewModel viewModel
            || sender is not Control control
            || e.GetCurrentPoint(control).Properties.PointerUpdateKind != PointerUpdateKind.LeftButtonPressed
            || control.DataContext is not AvailableActionItemViewModel itemViewModel)
            return;

        FlyoutBase.GetAttachedFlyout(ActionListBox)?.Hide();

        viewModel.InsertAction(itemViewModel, ActionListBox.SelectedIndex + 1);

        e.Handled = true;
    }

    private void LoadButton_OnPointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        // 获取选中项
        if (sender is ListBox
            {
                DataContext: HomePageViewModel viewModel, SelectedItem: ProcessViewModel processViewModel
            }) viewModel.ReplaceAvailbleActionList(processViewModel.Actions);

        // 隐藏浮出控件
        LoadProcessList.Flyout?.Hide();

        e.Handled = true;
    }
}