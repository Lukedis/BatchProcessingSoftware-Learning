using BatchProcessingSoftware.DataModels;
using BatchProcessingSoftware.ViewModel.ActionsViewModel;

namespace BatchProcessingSoftware.Extensions;

public static class PrintJobsExtensions
{
    extension(PrintJobDataModel dataModel)
    {
        public PrintJobViewModel ToViewModel()
        {
            return new PrintJobViewModel
            {
                Id = dataModel.Id,
                JobName = dataModel.JobName,
                Description = dataModel.Description,
                PrintDrawingRange = dataModel.PrintDrawingRange,
                PrintDrawings = dataModel.PrintDrawings,
                DrawingExclusionList = dataModel.DrawingExclusionList,
                PrintModel = dataModel.PrintModel,
                PrinterSettingsId = dataModel.PrintSettingsId,
                DrawingExclusionIsWhite = dataModel.DrawingExclusionIsWhite
            };
        }
    }

    extension(PrintJobViewModel viewModel)
    {
        public PrintJobDataModel ToDataModel()
        {
            return new PrintJobDataModel
            {
                Id = viewModel.Id,
                Description = viewModel.Description,
                DrawingExclusionIsWhite = viewModel.DrawingExclusionIsWhite,
                DrawingExclusionList = viewModel.DrawingExclusionList,
                JobName = viewModel.JobName,
                PrintDrawingRange = viewModel.PrintDrawingRange,
                PrintDrawings = viewModel.PrintDrawings,
                PrintSettingsId = viewModel.PrinterSettingsId,
                PrintModel = viewModel.PrintModel
            };
        }
    }
}