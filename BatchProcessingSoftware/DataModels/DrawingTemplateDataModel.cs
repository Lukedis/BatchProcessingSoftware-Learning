using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using BatchProcessingSoftware.Enum;

namespace BatchProcessingSoftware.DataModels;

[Table("DrawingTemplate")]
public class DrawingTemplateDataModel : ActionDataModel
{
    public DrawingTemplateOperation Operation { get; set; }

    [MaxLength(1000)] public string? CurrentTemplatePath { get; set; }

    [MaxLength(1000)] public string? NewTemplatePath { get; set; }
}