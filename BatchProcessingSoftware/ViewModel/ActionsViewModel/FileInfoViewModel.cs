using CommunityToolkit.Mvvm.ComponentModel;

namespace BatchProcessingSoftware.ViewModel.ActionsViewModel;

public partial class FileInfoViewModel : ActionViewModel, ISelectableItemListViewModel
{
    [ObservableProperty] [NotifyPropertyChangedFor(nameof(HasChanged))]
    private string _author = string.Empty;

    [ObservableProperty] [NotifyPropertyChangedFor(nameof(HasChanged))]
    private string _comments = string.Empty;

    [ObservableProperty] [NotifyPropertyChangedFor(nameof(HasChanged))]
    private string _keyWord = string.Empty;

    [ObservableProperty] [NotifyPropertyChangedFor(nameof(HasChanged))]
    private string _subJect = string.Empty;

    [ObservableProperty] [NotifyPropertyChangedFor(nameof(HasChanged))]
    private string _title = string.Empty;
}