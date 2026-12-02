using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using BatchProcessingSoftware.DataModels;
using BatchProcessingSoftware.ViewModel.ActionsViewModel;

namespace BatchProcessingSoftware.Extensions;

public static class PrintSettingsViewModelExtensions
{
    extension(PrintSettingsViewModel viewModel)
    {
        public PrintSettingsDataModel ToDataModel()
        {
            return new PrintSettingsDataModel
            {
                Id = viewModel.Id,
                CanDelete = viewModel.CanDelete,
                CanEdit = viewModel.CanEdit,
                Copies = viewModel.Copies,
                Description = viewModel.Description,
                JobName = viewModel.Name,
                Profiles = viewModel.PrinterSettingsProfiles.ToDataModels()
            };
        }
    }

    extension(ObservableCollection<PrintSettingsViewModel> viewModels)
    {
        public List<PrintSettingsDataModel> ToDataModels()
        {
            return
            [
                .. viewModels.Select(x => x.ToDataModel())
            ];
        }
    }

    extension(PrintSettingsDataModel dataModel)
    {
        public PrintSettingsViewModel ToViewModel()
        {
            return new PrintSettingsViewModel
            {
                Id = dataModel.Id,
                CanDelete = dataModel.CanDelete,
                CanEdit = dataModel.CanEdit,
                Copies = dataModel.Copies,
                Description = dataModel.Description,
                Name = dataModel.JobName,
                PrinterSettingsProfiles =
                [
                    .. dataModel.Profiles
                        .OrderBy(x => x.Type)
                        .Select(profileDataModel => new PrintSettingsProfileViewModel
                        {
                            Id = profileDataModel.Id,
                            DrawingColor = profileDataModel.DrawingColor,
                            Height = profileDataModel.Height,
                            Orientation = profileDataModel.Orientation,
                            PaperSize = profileDataModel.PaperSize,
                            PrinterName = profileDataModel.PrinterName,
                            ScaleToFit = profileDataModel.ScaleToFit,
                            SourceTray = profileDataModel.SourceTray,
                            Type = profileDataModel.Type,
                            Width = profileDataModel.Width
                        })
                ]
            };
        }
    }

    extension(List<PrintSettingsDataModel> dataModels)
    {
        public ObservableCollection<PrintSettingsViewModel> ToViewModels()
        {
            return
            [
                .. dataModels
                    .OrderBy(x => x.JobName)
                    .Select(x => x.ToViewModel())
            ];
        }
    }
}