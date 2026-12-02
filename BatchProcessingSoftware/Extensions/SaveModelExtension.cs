using System.Collections.Generic;
using System.Linq;
using BatchProcessingSoftware.DataModels;
using BatchProcessingSoftware.ViewModel;
using BatchProcessingSoftware.ViewModel.ActionsViewModel;

namespace BatchProcessingSoftware.Extensions;

public static class SaveModelExtension
{
    extension(SaveModelDataModel dataModel)
    {
        public SaveModelViewModel ToViewModel(IEnumerable<string> exportFormats)
        {
            var selectedFormats = dataModel.ExportFormats.ToHashSet();

            return new SaveModelViewModel
            {
                Id = dataModel.Id,
                Description = dataModel.Description,
                FileName = dataModel.FileName,
                JobName = dataModel.JobName,
                SaveLocation = dataModel.SaveLocation,
                SaveAllConfigurations = dataModel.SaveAllConfigurations,

                ExportFormats =
                [
                    .. exportFormats.Select(format =>
                        new KeyValueViewModel<string, bool>(format, selectedFormats.Contains(format)))
                ]
            };
        }
    }

    extension(SaveModelViewModel viewModel)
    {
        public SaveModelDataModel ToDataModel()
        {
            return new SaveModelDataModel
            {
                Id = viewModel.Id,
                Description = viewModel.Description,
                FileName = viewModel.FileName,
                JobName = viewModel.JobName,
                SaveLocation = viewModel.SaveLocation,
                SaveAllConfigurations = viewModel.SaveAllConfigurations,

                ExportFormats =
                [
                    .. viewModel.ExportFormats.Where(format => format.Value).Select(format => format.Key)
                ]
            };
        }
    }
}