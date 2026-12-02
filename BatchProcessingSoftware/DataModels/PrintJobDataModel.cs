using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BatchProcessingSoftware.DataModels;

[Table("PrintJobs")]
public class PrintJobDataModel : ActionDataModel
{
    [MaxLength(1000)] public string PrintDrawingRange { get; set; } = string.Empty;

    [MaxLength(1000)] public string DrawingExclusionList { get; set; } = string.Empty;

    public bool DrawingExclusionIsWhite { get; set; }

    public bool PrintModel { get; set; }

    public bool PrintDrawings { get; set; }

    // 外键
    [MaxLength(1000)] public string? PrintSettingsId { get; set; }

    // 导航属性
    public PrintSettingsDataModel PrintSettings { get; set; } = null!;
}