using CommunityToolkit.Mvvm.ComponentModel;

namespace BatchProcessingSoftware.ViewModel.ActionsViewModel;

public partial class ImportFileViewModel : ActionViewModel
{
    [ObservableProperty] [NotifyPropertyChangedFor(nameof(HasChanged))]
    private bool _addToProject;
    
    [ObservableProperty] [NotifyPropertyChangedFor(nameof(HasChanged))]
    private string _fileName = string.Empty;

    [ObservableProperty] [NotifyPropertyChangedFor(nameof(HasChanged))]
    private string _importArguments = string.Empty;
    
    [ObservableProperty] [NotifyPropertyChangedFor(nameof(HasChanged))]
    private string _saveLocation = string.Empty;
}