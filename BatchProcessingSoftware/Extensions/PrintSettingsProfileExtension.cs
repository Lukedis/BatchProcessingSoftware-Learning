using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using BatchProcessingSoftware.DataModels;
using BatchProcessingSoftware.ViewModel.ActionsViewModel;

namespace BatchProcessingSoftware.Extensions;

public static class PrintSettingsProfileViewModelExtension
{
    extension(PrintSettingsProfileViewModel viewModel)
    {
        public PrintSettingsProfileDataModel ToDataModel()
        {
            return new PrintSettingsProfileDataModel
            {
                Id = viewModel.Id,
                Type = viewModel.Type,
                PrinterName = viewModel.PrinterName,
                DrawingColor = viewModel.DrawingColor,
                Height = viewModel.Height,
                Width = viewModel.Width,
                Orientation = viewModel.Orientation,
                SourceTray = viewModel.SourceTray,
                PaperSize = viewModel.PaperSize,
                ScaleToFit = viewModel.ScaleToFit
            };
        }
    }

    extension(ObservableCollection<PrintSettingsProfileViewModel> viewModels)
    {
        public List<PrintSettingsProfileDataModel> ToDataModels()
        {
            return
            [
                .. viewModels.Select(x => x.ToDataModel())
            ];
        }
    }

    extension(PrintSettingsProfileDataModel dataModel)
    {
        public PrintSettingsProfileViewModel ToViewModel()
        {
            return new PrintSettingsProfileViewModel
            {
                Id = dataModel.Id,
                Type = dataModel.Type,
                PrinterName = dataModel.PrinterName,
                DrawingColor = dataModel.DrawingColor,
                Height = dataModel.Height,
                Width = dataModel.Width,
                Orientation = dataModel.Orientation,
                SourceTray = dataModel.SourceTray,
                PaperSize = dataModel.PaperSize,
                ScaleToFit = dataModel.ScaleToFit
            };
        }
    }

    extension(List<PrintSettingsProfileDataModel> dataModels)
    {
        public ObservableCollection<PrintSettingsProfileViewModel> ToViewModels()
        {
            return
            [
                .. dataModels.Select(x => x.ToViewModel())
            ];
        }
    }
}