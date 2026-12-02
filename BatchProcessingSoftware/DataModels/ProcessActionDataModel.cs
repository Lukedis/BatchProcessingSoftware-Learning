using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BatchProcessingSoftware.DataModels;

[Table("ProcessAction")]
public class ProcessActionDataModel : ActionDataModel
{
    // 导航属性
    public ProcessDataModel Process { get; set; } = new();

    // 外键
    [MaxLength(100)] public string ProcessId { get; set; } = "";

    // 外键
    [MaxLength(100)] public string ActionId { get; set; } = "";
}