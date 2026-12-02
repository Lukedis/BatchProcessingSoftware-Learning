using BatchProcessingSoftware.Enum;
using CommunityToolkit.Mvvm.ComponentModel;

namespace BatchProcessingSoftware.ViewModel.PageViewModels;

public partial class MacrosPageViewModel() : PageViewModel(PageName.Macros)
{
    [ObservableProperty]
    private string _test = "Hello Macros Page";
}