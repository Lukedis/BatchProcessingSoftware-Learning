using Avalonia.Controls;
using BatchProcessingSoftware.Enum;
using BatchProcessingSoftware.View.ActionsView;
using BatchProcessingSoftware.ViewModel.PageViewModels;

namespace BatchProcessingSoftware.View.PageViews;

public partial class ActionsPageView : UserControl
{
    public ActionsPageView()
    {
        InitializeComponent();
    }
    
    /// <param name="sender">那个控件触发了这个事件</param>
    /// <param name="e">事件参数</param>
    // 每次切换TabItem都会重新刷新打印列表
    private void ActionTab_OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        // 确保切换源是TabControl
        if (Equals(e.Source, ActionsTabControl))
            OnTabItemChanged();
    }

    private void OnTabItemChanged()
    {
        if ((ActionsTabControl?.SelectedItem as TabItem)?.Content! is not Control selectedPage) return;

        var actionsTabName = selectedPage switch
        {
            PrintJobView => ActionsTabName.Print,
            CustomPropertiesView => ActionsTabName.CustomProperties,
            FileInfoView => ActionsTabName.FileInfo,
            SaveModelView => ActionsTabName.SaveModelAs,
            SaveDrawingView => ActionsTabName.SaveDrawingAs,
            ImportFileView => ActionsTabName.ImportFile,
            DrawingTemplateView => ActionsTabName.DrawingTemplate,
            MacrosPageView => ActionsTabName.Macros,
            _ => ActionsTabName.UnKnown
        };

        var viewModel = selectedPage.DataContext as ActionsPageViewModel;
        
        viewModel?.RefreshActionsPage(actionsTabName);
    }

    // 初始化完成时
    protected override void OnInitialized()
    {
        base.OnInitialized();
        
        OnTabItemChanged();
    }
    
}