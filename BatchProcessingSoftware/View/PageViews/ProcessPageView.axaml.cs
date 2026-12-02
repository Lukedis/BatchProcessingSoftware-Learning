using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using BatchProcessingSoftware.ViewModel;
using BatchProcessingSoftware.ViewModel.PageViewModels;

namespace BatchProcessingSoftware.View.PageViews;

public partial class ProcessPageView : UserControl
{
    public ProcessPageView()
    {
        InitializeComponent();
    }

    private void ActionList_OnPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (sender is not Control)
            return;

        var point = e.GetCurrentPoint(ActionListBox);

        if (point.Properties.PointerUpdateKind != PointerUpdateKind.RightButtonPressed) return;

        FlyoutBase.ShowAttachedFlyout(ActionListBox);

        e.Handled = true;
    }

    private void ActionContextMenu_OnPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (DataContext is not ProcessPageViewModel viewModel
            || sender is not Control control
            || e.GetCurrentPoint(control).Properties.PointerUpdateKind != PointerUpdateKind.LeftButtonPressed
            || control.DataContext is not AvailableActionItemViewModel itemViewModel)
            return;

        FlyoutBase.GetAttachedFlyout(ActionListBox)?.Hide();

        viewModel.InsertActionToProcess(itemViewModel, ActionListBox.SelectedIndex + 1);

        e.Handled = true;
    }
}