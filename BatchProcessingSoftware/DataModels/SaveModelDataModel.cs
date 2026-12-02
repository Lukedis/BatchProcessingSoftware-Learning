using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BatchProcessingSoftware.DataModels;

[Table("SaveModels")]
public class SaveModelDataModel : ActionDataModel
{
    [MaxLength(1000)] public List<string> ExportFormats { get; set; } = [];

    [MaxLength(1000)] public string FileName { get; set; } = string.Empty;

    [MaxLength(1000)] public string SaveLocation { get; set; } = string.Empty;

    public bool SaveAllConfigurations { get; set; }
}