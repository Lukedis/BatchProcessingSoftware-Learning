using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BatchProcessingSoftware.DataModels;

[Table("SaveDrawings")]
public class SaveDrawingDataModel : ActionDataModel
{
    [MaxLength(1000)] public string FileName { get; set; } = string.Empty;

    [MaxLength(1000)] public string SaveLocation { get; set; } = string.Empty;

    [MaxLength(10000)] public string SheetsFilter { get; set; } = string.Empty;

    [MaxLength(1000)] public List<string> ExportFormats { get; set; } = [];

    public bool SinglePdf { get; set; }

    public bool SingleEDrawing { get; set; }

    public bool SingleDwgDxf { get; set; }
}