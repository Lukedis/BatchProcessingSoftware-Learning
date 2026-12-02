using BatchProcessingSoftware.DataModels;
using BatchProcessingSoftware.ViewModel.ActionsViewModel;

namespace BatchProcessingSoftware.Extensions;

public static class FileInfoExtensions
{
    extension(FileInfoDataModel dataModel)
    {
        public FileInfoViewModel ToViewModel()
        {
            return new FileInfoViewModel
            {
                Id = dataModel.Id,
                Title = dataModel.Title,
                Description = dataModel.Description,
                Author = dataModel.Author,
                Comments = dataModel.Comments,
                JobName = dataModel.JobName,
                KeyWord = dataModel.KeyWord,
                SubJect = dataModel.SubJect
            };
        }
    }

    extension(FileInfoViewModel viewModel)
    {
        public FileInfoDataModel ToDataModel()
        {
            return new FileInfoDataModel
            {
                Id = viewModel.Id,
                Title = viewModel.Title,
                Description = viewModel.Description,
                Author = viewModel.Author,
                Comments = viewModel.Comments,
                JobName = viewModel.JobName,
                KeyWord = viewModel.KeyWord,
                SubJect = viewModel.SubJect
            };
        }
    }
}