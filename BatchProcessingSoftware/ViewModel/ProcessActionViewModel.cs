using BatchProcessingSoftware.DataModels;
using BatchProcessingSoftware.ViewModel.ActionsViewModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace BatchProcessingSoftware.ViewModel;

public partial class ProcessActionViewModel : ActionViewModel
{
    [ObservableProperty]
    private string? _actionId;

    [ObservableProperty] [NotifyPropertyChangedFor(nameof(HasChanged))]
    private string _processId = "";

    public ProcessActionDataModel ToDataModel => new()
    {
        Id = Id,
        Description = Description,
        JobName = JobName,
        SortOrder = SortOrder,
        ProcessId = ProcessId,
        ActionId = ActionId!
    };
}

public static class ProcessActionViewModelExtensions
{
    public static ProcessActionViewModel ToViewModel(this ProcessActionDataModel dataModel)
    {
        return new ProcessActionViewModel
        {
            Id = dataModel.Id,
            JobName = dataModel.JobName,
            Description = dataModel.Description,
            SortOrder = dataModel.SortOrder,
            ProcessId = dataModel.ProcessId,
            ActionId = dataModel.ActionId
        };
    }

    public static ProcessActionViewModel ToProcessActionViewModel(this ActionDataModel dataModel)
    {
        return new ProcessActionViewModel
        {
            ActionId = dataModel.Id,
            JobName = dataModel.JobName,
            Description = dataModel.Description,
            SortOrder = dataModel.SortOrder
        };
    }
}