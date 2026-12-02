using BatchProcessingSoftware.DataModels;
using BatchProcessingSoftware.ViewModel.ActionsViewModel;

namespace BatchProcessingSoftware.Extensions;

public static class CustomPropertiesExtensions
{
    extension(CustomPropertiesDataModel dataModel)
    {
        public CustomPropertiesViewModel ConvertToViewModel()
        {
            return new CustomPropertiesViewModel
            {
                Id = dataModel.Id,
                JobName = dataModel.JobName,
                Description = dataModel.Description,
                RuleType = dataModel.RuleType,
                FilterLogic = dataModel.FilterLogic,
                SetCustomProperty = dataModel.SetCustomProperty,
                SetConfigSpecificProperties = dataModel.SetAllConfigSpecificProperties,
                SetAllConfigurationPropertiesFilter = dataModel.SetAllConfigurationProperties,
                ExcludeParts = dataModel.ExcludeParts,
                ExcludeAssemblies = dataModel.ExcludeAssemblies,
                ExcludeDrawings = dataModel.ExcludeDrawings,
                FileType = dataModel.FileType,
                FileName = dataModel.FileName,
                ValueRule = dataModel.ValueRule,
                ChangeNameTo = dataModel.ChangeNameTo,
                CopyFromConfiguration = dataModel.CopyFromConfiguration,
                CopyToFileld = dataModel.CopyToFileld
            };
        }
    }

    extension(CustomPropertiesViewModel viewModel)
    {
        public CustomPropertiesDataModel ConvertToDataModel()
        {
            return new CustomPropertiesDataModel
            {
                Id = viewModel.Id,
                JobName = viewModel.JobName,
                Description = viewModel.Description,
                RuleType = viewModel.RuleType,
                FilterLogic = viewModel.FilterLogic,
                SetCustomProperty = viewModel.SetCustomProperty,
                SetAllConfigSpecificProperties = viewModel.SetConfigSpecificProperties,
                SetAllConfigurationProperties = viewModel.SetAllConfigurationPropertiesFilter,
                ExcludeParts = viewModel.ExcludeParts,
                ExcludeAssemblies = viewModel.ExcludeAssemblies,
                ExcludeDrawings = viewModel.ExcludeDrawings,
                FileType = viewModel.FileType,
                FileName = viewModel.FileName,
                ValueRule = viewModel.ValueRule,
                ChangeNameTo = viewModel.ChangeNameTo,
                CopyFromConfiguration = viewModel.CopyFromConfiguration,
                CopyToFileld = viewModel.CopyToFileld
            };
        }
    }
}