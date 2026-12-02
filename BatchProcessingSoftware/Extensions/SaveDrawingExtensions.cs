using System.Collections.Generic;
using System.Linq;
using BatchProcessingSoftware.DataModels;
using BatchProcessingSoftware.ViewModel;
using BatchProcessingSoftware.ViewModel.ActionsViewModel;

namespace BatchProcessingSoftware.Extensions;

public static class SaveDrawingExtensions
{
    extension(SaveDrawingDataModel dataModel)
    {
        public SaveDrawingViewModel ToViewModel(IEnumerable<string> exportFormats)
        {
            var selectedFormats = dataModel.ExportFormats.ToHashSet();

            return new SaveDrawingViewModel
            {
                Id = dataModel.Id,
                JobName = dataModel.JobName,
                Description = dataModel.Description,
                SaveLocation = dataModel.SaveLocation,

                ExportFormats =
                [
                    .. exportFormats.Select(format =>
                        new KeyValueViewModel<string, bool>(
                            format,
                            selectedFormats.Contains(format)))
                ],

                FileName = dataModel.FileName,
                SheetsFilter = dataModel.SheetsFilter,
                SingleDwgDxf = dataModel.SingleDwgDxf,
                SinglePdf = dataModel.SinglePdf,
                SingleEDrawing = dataModel.SingleEDrawing
            };
        }
    }

    extension(SaveDrawingViewModel viewModel)
    {
        public SaveDrawingDataModel ToDataModel() => new()
        {
            Id = viewModel.Id,
            JobName = viewModel.JobName,
            Description = viewModel.Description,
            SaveLocation = viewModel.SaveLocation,

            // 只保存用户选中的格式。
            ExportFormats =
            [
                .. viewModel.ExportFormats
                    .Where(format => format.Value)
                    .Select(format => format.Key)
            ],

            FileName = viewModel.FileName,
            SheetsFilter = viewModel.SheetsFilter,
            SingleDwgDxf = viewModel.SingleDwgDxf,
            SinglePdf = viewModel.SinglePdf,
            SingleEDrawing = viewModel.SingleEDrawing
        };
    }
}