using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace BatchProcessingSoftware.DataModels;

[Table("PrintSettings")]
public class PrintSettingsDataModel : ActionDataModel
{
    public bool CanEdit { get; set; }

    public bool CanDelete { get; set; }

    // 导航属性
    public List<PrintSettingsProfileDataModel> Profiles { get; set; } = [];

    // 导航属性
    public List<PrintJobDataModel> PrintJobs { get; set; } = [];

    public int Copies { get; set; }
}