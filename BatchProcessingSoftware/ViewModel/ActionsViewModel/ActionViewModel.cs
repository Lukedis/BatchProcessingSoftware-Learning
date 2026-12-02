using System.Text.Json.Serialization;
using CommunityToolkit.Mvvm.ComponentModel;

namespace BatchProcessingSoftware.ViewModel.ActionsViewModel;

public partial class ActionViewModel : ViewModelBase
{
    [ObservableProperty] [NotifyPropertyChangedFor(nameof(HasChanged))]
    private string _description = string.Empty;

    [ObservableProperty] [NotifyPropertyChangedFor(nameof(HasChanged))]
    private string _id = string.Empty;

    [ObservableProperty] [NotifyPropertyChangedFor(nameof(HasChanged))]
    private bool _isNewItem;

    [ObservableProperty] [NotifyPropertyChangedFor(nameof(HasChanged))]
    private string _jobName = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasChanged))]
    [NotifyPropertyChangedFor(nameof(SortOrderDisPlay))]
    private int _sortOrder;

    public string SortOrderDisPlay => $"{SortOrder + 1:00\\.}";

    [JsonIgnore] public override bool HasChanged => IsNewItem || base.HasChanged;
}