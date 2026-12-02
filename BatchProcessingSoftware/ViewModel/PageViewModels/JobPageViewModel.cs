using CommunityToolkit.Mvvm.ComponentModel;

namespace BatchProcessingSoftware.ViewModel.PageViewModels;

public partial class JobPageViewModel : ViewModelBase
{
    [ObservableProperty] private string _test = "Hello Word";
}