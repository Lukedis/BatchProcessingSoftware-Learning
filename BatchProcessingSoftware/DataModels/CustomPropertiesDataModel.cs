using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using BatchProcessingSoftware.Enum;

namespace BatchProcessingSoftware.DataModels;

[Table("CustomProperties")]
public class CustomPropertiesDataModel : ActionDataModel
{
    public CustomPropertiesRuleType RuleType { get; set; }

    [MaxLength(1000)] public string FilterLogic { get; set; } = string.Empty;

    public bool SetCustomProperty { get; set; }

    public bool SetAllConfigSpecificProperties { get; set; }

    [MaxLength(1000)] public string SetAllConfigurationProperties { get; set; } = string.Empty;

    public bool ExcludeParts { get; set; }

    public bool ExcludeAssemblies { get; set; }

    public bool ExcludeDrawings { get; set; }

    [MaxLength(1000)] public CustomPropertiesFileTypes FileType { get; set; }

    [MaxLength(1000)] public string FileName { get; set; } = string.Empty;

    [MaxLength(1000)] public string ValueRule { get; set; } = string.Empty;

    [MaxLength(1000)] public string ChangeNameTo { get; set; } = string.Empty;

    [MaxLength(1000)] public string CopyFromConfiguration { get; set; } = string.Empty;

    [MaxLength(1000)] public string CopyToFileld { get; set; } = string.Empty;
}