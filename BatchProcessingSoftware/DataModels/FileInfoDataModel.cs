using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BatchProcessingSoftware.DataModels;

[Table("FileInfos")]
public class FileInfoDataModel : ActionDataModel
{
    [MaxLength(1000)] public string Title { get; set; } = string.Empty;

    [MaxLength(1000)] public string Author { get; set; } = string.Empty;

    [MaxLength(1000)] public string Comments { get; set; } = string.Empty;

    [MaxLength(1000)] public string KeyWord { get; set; } = string.Empty;

    [MaxLength(1000)] public string SubJect { get; set; } = string.Empty;
}