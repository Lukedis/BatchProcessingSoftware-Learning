using System.Collections.ObjectModel;
using System.Text.Json;
using System.Text.Json.Serialization;
using BatchProcessingSoftware.Extensions;
using CommunityToolkit.Mvvm.ComponentModel;

namespace BatchProcessingSoftware.ViewModel;

public partial class ProcessViewModel : ViewModelBase, ISelectableItemListViewModel
{
    [ObservableProperty] [NotifyPropertyChangedFor(nameof(HasChanged))]
    private string _description = string.Empty;

    [ObservableProperty] [NotifyPropertyChangedFor(nameof(HasChanged))]
    private string _id = string.Empty;

    [ObservableProperty] private bool _isNewItem;

    [ObservableProperty] [NotifyPropertyChangedFor(nameof(HasChanged))]
    private string _jobName = string.Empty;

    /// <summary>
    ///     当前操作列表选中的索引。
    ///     仅用于 UI，不参与保存。
    /// </summary>
    [ObservableProperty] [JsonIgnore] private int _selectedActionIndex = -1;

    /// <summary>
    ///     当前流程包含的操作。
    /// </summary>
    public ObservableCollection<ProcessActionViewModel> Actions
    {
        get;
        set => this.SetAndObserveEverything(value, ref field, [nameof(HasChanged)]);
    } = [];

    [JsonIgnore]
    public new bool HasChanged =>
        IsNewItem || (SnapshotJson != "" && SnapshotJson != JsonSerializer.Serialize(this, JsonOptions));

    /// <summary>
    ///     重写方法，以便更好的调试
    /// </summary>
    public override string ToString()
    {
        return $"任务名称:{JobName}-任务描述:{Description}";
    }
}