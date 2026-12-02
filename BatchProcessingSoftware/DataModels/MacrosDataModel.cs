using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BatchProcessingSoftware.DataModels;

[Table("Macros")]
public class MacrosDataModel : ActionDataModel
{
    [MaxLength(1000)] public string MacroPath { get; set; } = string.Empty;

    [MaxLength(500)] public string ModuleName { get; set; } = string.Empty;

    public bool ExcludeParts { get; set; }

    public bool ExcludeDrawings { get; set; }

    public bool ExcludeAssemblies { get; set; }
}