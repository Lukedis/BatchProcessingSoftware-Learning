using BatchProcessingSoftware.DataModels;
using BatchProcessingSoftware.ViewModel.ActionsViewModel;

namespace BatchProcessingSoftware.Extensions;

public static class MacrosExtensions
{
    extension(MacrosDataModel dataModel)
    {
        public MacrosViewModel ToViewModel()
        {
            return new MacrosViewModel
            {
                Id = dataModel.Id,
                JobName = dataModel.JobName,
                Description = dataModel.Description,
                ExcludeAssemblies = dataModel.ExcludeAssemblies,
                ExcludeParts = dataModel.ExcludeParts,
                ExcludeDrawings = dataModel.ExcludeDrawings,
                MacroPath = dataModel.MacroPath,
                ModuleName = dataModel.ModuleName
            };
        }
    }

    extension(MacrosViewModel viewModel)
    {
        public MacrosDataModel ToDataModel()
        {
            return new MacrosDataModel
            {
                Id = viewModel.Id,
                JobName = viewModel.JobName,
                Description = viewModel.Description,
                ExcludeAssemblies = viewModel.ExcludeAssemblies,
                ExcludeParts = viewModel.ExcludeParts,
                ExcludeDrawings = viewModel.ExcludeDrawings,
                MacroPath = viewModel.MacroPath,
                ModuleName = viewModel.ModuleName
            };
        }
    }
}