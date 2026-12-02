using System.Text.Json.Serialization;
using BatchProcessingSoftware.Enum;
using CommunityToolkit.Mvvm.ComponentModel;

namespace BatchProcessingSoftware.ViewModel.ActionsViewModel;

public partial class CustomPropertiesViewModel : ActionViewModel
{
    [ObservableProperty] [NotifyPropertyChangedFor(nameof(HasChanged))]
    private string _changeNameTo = string.Empty;

    [ObservableProperty] [NotifyPropertyChangedFor(nameof(HasChanged))]
    private string _copyFromConfiguration = string.Empty;

    [ObservableProperty] [NotifyPropertyChangedFor(nameof(HasChanged))]
    private string _copyToFileld = string.Empty;

    [ObservableProperty] [NotifyPropertyChangedFor(nameof(HasChanged))]
    private bool _excludeAssemblies;

    [ObservableProperty] [NotifyPropertyChangedFor(nameof(HasChanged))]
    private bool _excludeDrawings;

    [ObservableProperty] [NotifyPropertyChangedFor(nameof(HasChanged))]
    private bool _excludeParts;

    [ObservableProperty] [NotifyPropertyChangedFor(nameof(HasChanged))]
    private string _fileName = string.Empty;

    [ObservableProperty] [NotifyPropertyChangedFor(nameof(HasChanged))]
    private CustomPropertiesFileTypes _fileType;

    [ObservableProperty] [NotifyPropertyChangedFor(nameof(HasChanged))]
    private string _filterLogic = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasChanged))]
    [NotifyPropertyChangedFor(nameof(FileTypeIsVisible))]
    [NotifyPropertyChangedFor(nameof(FileNameIsVisible))]
    [NotifyPropertyChangedFor(nameof(ValueRuleIsVisible))]
    [NotifyPropertyChangedFor(nameof(ChangeNameIsVisible))]
    [NotifyPropertyChangedFor(nameof(CopyFromConfigIsVisible))]
    [NotifyPropertyChangedFor(nameof(CopyToFileldConfigIsVisible))]
    private CustomPropertiesRuleType _ruleType;

    [ObservableProperty] [NotifyPropertyChangedFor(nameof(HasChanged))]
    private string _setAllConfigurationPropertiesFilter = string.Empty;

    [ObservableProperty] [NotifyPropertyChangedFor(nameof(HasChanged))]
    private bool _setConfigSpecificProperties;

    [ObservableProperty] [NotifyPropertyChangedFor(nameof(HasChanged))]
    private bool _setCustomProperty;

    [ObservableProperty] [NotifyPropertyChangedFor(nameof(HasChanged))]
    private string _valueRule = string.Empty;

    [JsonIgnore]
    public bool FileTypeIsVisible => RuleType is CustomPropertiesRuleType.Add or CustomPropertiesRuleType.Update;

    [JsonIgnore] public bool FileNameIsVisible => RuleType is not CustomPropertiesRuleType.Clear;

    [JsonIgnore]
    public bool ValueRuleIsVisible => RuleType is CustomPropertiesRuleType.Add or CustomPropertiesRuleType.Update;

    [JsonIgnore] public bool ChangeNameIsVisible => RuleType is CustomPropertiesRuleType.Update;

    [JsonIgnore] public bool CopyFromConfigIsVisible => RuleType is CustomPropertiesRuleType.Copy;

    [JsonIgnore] public bool CopyToFileldConfigIsVisible => RuleType is CustomPropertiesRuleType.Copy;
}