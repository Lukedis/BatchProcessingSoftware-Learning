using System;
using System.ComponentModel.DataAnnotations;

namespace BatchProcessingSoftware.DataModels;

public class PrintSettingsProfileDataModel
{
    [MaxLength(1000)] public string Id { get; set; } = Guid.NewGuid().ToString("N");

    // 外键    
    [MaxLength(1000)] public string PrintSettingsId { get; set; } = string.Empty;

    // 导航属性
    public PrintSettingsDataModel PrintSettings { get; set; } = new();

    [MaxLength(1000)] public string Type { get; set; } = string.Empty;

    [MaxLength(1000)] public string PrinterName { get; set; } = "(默认)";

    [MaxLength(1000)] public string PaperSize { get; set; } = "(默认)";

    public double Width { get; set; } = -1;

    public double Height { get; set; } = -1;

    [MaxLength(1000)] public string Orientation { get; set; } = "(默认)";

    [MaxLength(1000)] public string SourceTray { get; set; } = "(默认)";

    [MaxLength(1000)] public string DrawingColor { get; set; } = "(默认)";

    public bool ScaleToFit { get; set; }
}