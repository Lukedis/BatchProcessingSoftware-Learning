using CommunityToolkit.Mvvm.ComponentModel;

namespace BatchProcessingSoftware.ViewModel;

public partial class ErrorViewModel : ViewModelBase
{
    [ObservableProperty]
    private string _title = "未知错误";
    
    [ObservableProperty]
    private string _description = "没有描述...";
}