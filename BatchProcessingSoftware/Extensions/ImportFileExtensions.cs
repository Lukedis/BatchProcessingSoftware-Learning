
using BatchProcessingSoftware.DataModels;
using BatchProcessingSoftware.ViewModel.ActionsViewModel;

namespace BatchProcessingSoftware.Extensions;

public static class ImportFileExtensions
{
    extension(ImportFileDataModel dataModel)
    {
        public ImportFileViewModel ToViewModel()
        {
            return new ImportFileViewModel
            {
                Id = dataModel.Id,
                JobName = dataModel.JobName,
                Description = dataModel.Description,
                SaveLocation = dataModel.SaveLocation,
                FileName = dataModel.FileName,
                AddToProject = dataModel.AddToProject,
                ImportArguments = dataModel.ImportArguments
            };
        }
    }

    extension(ImportFileViewModel viewModel)
    {
        public ImportFileDataModel ToDataModel()
        {
            return new ImportFileDataModel
            {
                Id = viewModel.Id,
                JobName = viewModel.JobName,
                Description = viewModel.Description,
                SaveLocation = viewModel.SaveLocation,
                FileName = viewModel.FileName,
                AddToProject = viewModel.AddToProject,
                ImportArguments = viewModel.ImportArguments
            };
        }
    }
}