using System.Linq;
using BatchProcessingSoftware.DataModels;
using BatchProcessingSoftware.ViewModel;

namespace BatchProcessingSoftware.Extensions;

public static class ProcessExtensions
{
    extension(ProcessDataModel dataModel)
    {
        public ProcessViewModel ToViewModel()
        {
            return new ProcessViewModel
            {
                Id = dataModel.Id,
                Description = dataModel.Description,
                JobName = dataModel.JobName,
                Actions =
                [
                    .. dataModel.Actions
                        .Select(action => action.ToProcessActionViewModel())
                ]
            };
        }
    }

    extension(ProcessViewModel viewModel)
    {
        public ProcessDataModel ToDataModel()
        {
            return new ProcessDataModel
            {
                Id = viewModel.Id,
                Description = viewModel.Description,
                JobName = viewModel.JobName,
                Actions =
                [
                    .. viewModel.Actions
                        .Select(action => action.ToDataModel)
                        .OrderBy(action => action.SortOrder)
                ]
            };
        }
    }
}