using Avalonia.Controls;
using Avalonia.Threading;
using BatchProcessingSoftware.ViewModel.ActionsViewModel;

namespace BatchProcessingSoftware.View.ActionsView;

public partial class DrawingTemplateView : UserControl
{
    public DrawingTemplateView()
    {
        InitializeComponent();
    }

    private void SelectingItemsControl_OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.AddedItems.Count <= 0 || e.AddedItems[0] is not DrawingTemplateViewModel viewModel) return;

        if (!viewModel.IsNewItem) return;

        Dispatcher.UIThread.Post(() =>
        {
            JobNameTextBox.SelectAll();
            JobNameTextBox.Focus();
        });
    }
}