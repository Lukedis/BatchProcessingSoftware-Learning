
using BatchProcessingSoftware.DataModels;
using BatchProcessingSoftware.ViewModel.ActionsViewModel;

namespace BatchProcessingSoftware.Extensions;

public static class ActionExtension
{
    extension(ActionDataModel dataModel)
    {
        public ActionViewModel ConvertToViewModel()
        {
            return new ActionViewModel
            {
                Id = dataModel.Id,
                Description = dataModel.Description,
                SortOrder = dataModel.SortOrder,
                JobName = dataModel.JobName
            };
        }
    }

    extension(ActionViewModel viewModel)
    {
        public ActionDataModel ConvertToDataModel()
        {
            return new ActionDataModel
            {
                Id = viewModel.Id,
                Description = viewModel.Description,
                SortOrder = viewModel.SortOrder,
                JobName = viewModel.JobName
            };
        }
    }
}