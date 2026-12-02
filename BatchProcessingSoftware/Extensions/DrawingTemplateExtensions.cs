
using BatchProcessingSoftware.DataModels;
using BatchProcessingSoftware.ViewModel.ActionsViewModel;

namespace BatchProcessingSoftware.Extensions;

public static class DrawingTemplateExtensions
{
    extension(DrawingTemplateDataModel dataModel)
    {
        public DrawingTemplateViewModel ToViewModel()
        {
            return new DrawingTemplateViewModel
            {
                Id = dataModel.Id,
                JobName = dataModel.JobName,
                Description = dataModel.Description,
                CurrentTemplatePath = dataModel.CurrentTemplatePath,
                NewTemplatePath = dataModel.NewTemplatePath,
                Operation = dataModel.Operation
            };
        }
    }

    extension(DrawingTemplateViewModel viewModel)
    {
        public DrawingTemplateDataModel ToDataModel()
        {
            return new DrawingTemplateDataModel
            {
                Id = viewModel.Id,
                Description = viewModel.Description,
                JobName = viewModel.JobName,
                Operation = viewModel.Operation,
                CurrentTemplatePath = viewModel.CurrentTemplatePath,
                NewTemplatePath = viewModel.NewTemplatePath
            };
        }
    }
}