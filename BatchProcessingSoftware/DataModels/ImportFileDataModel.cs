using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BatchProcessingSoftware.DataModels;

[Table("ImportFiles")]
public class ImportFileDataModel : ActionDataModel
{
    [MaxLength(1000)] public string FileName { get; set; } = string.Empty;

    [MaxLength(1000)] public string SaveLocation { get; set; } = string.Empty;

    [MaxLength(1000)] public string ImportArguments { get; set; } = string.Empty;

    public bool AddToProject { get; set; }
}