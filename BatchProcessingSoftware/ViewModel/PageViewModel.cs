using BatchProcessingSoftware.Enum;
using CommunityToolkit.Mvvm.ComponentModel;

namespace BatchProcessingSoftware.ViewModel;

public partial class PageViewModel(PageName pageName) : ViewModelBase
{
    [ObservableProperty]
    private PageName _pageName = pageName;
}