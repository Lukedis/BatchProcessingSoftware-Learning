using System;

namespace BatchProcessingSoftware.Crash;

public class CrashData
{
    public DateTimeOffset CrashDateTime { get; set; }

    public string? CrushSource { get; set; }

    public string? ErrorMessage { get; set; }

    public string? StackTrace { get; set; }
}