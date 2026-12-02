using BatchProcessingSoftware.Enum;
using CommunityToolkit.Mvvm.ComponentModel;

namespace BatchProcessingSoftware.ViewModel.PageViewModels;

public partial class ReporterPageViewModel() : PageViewModel(PageName.Reporter)
{
    [ObservableProperty]
    private string _test = "Hello Reporter Page";
}