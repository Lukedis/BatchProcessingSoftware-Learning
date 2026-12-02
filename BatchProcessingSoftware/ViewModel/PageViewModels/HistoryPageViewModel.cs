using BatchProcessingSoftware.Enum;
using CommunityToolkit.Mvvm.ComponentModel;

namespace BatchProcessingSoftware.ViewModel.PageViewModels;

public partial class HistoryPageViewModel() : PageViewModel(PageName.History)
{
    [ObservableProperty]
    private string _test = "Hello History Page";
}