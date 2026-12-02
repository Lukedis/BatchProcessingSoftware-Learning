using Avalonia.Controls;
using Avalonia.Threading;
using BatchProcessingSoftware.ViewModel.ActionsViewModel;

namespace BatchProcessingSoftware.View.ActionsView;

public partial class CustomPropertiesView : UserControl
{
    public CustomPropertiesView()
    {
        InitializeComponent();
    }

    private void SelectingItemsControl_OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.AddedItems.Count <= 0 || e.AddedItems[0] is not CustomPropertiesViewModel viewModel) return;

        if (!viewModel.IsNewItem) return;

        Dispatcher.UIThread.Post(() =>
        {
            JobNameTextBox.SelectAll();
            JobNameTextBox.Focus();
        });
    }
}