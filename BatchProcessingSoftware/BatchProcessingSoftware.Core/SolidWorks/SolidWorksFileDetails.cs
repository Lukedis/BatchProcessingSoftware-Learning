namespace BatchProcessingSoftware.Core.SolidWorks;

/// <summary>
///     SolidWorks文件详情
/// </summary>
public class SolidWorksFileDetails(string filePath)
{
    public string FilePath { get; set; } = filePath;

    public string FileName => Path.GetFileName(FilePath);

    public bool IsSetAsActiveFile { get; set; }

    // 获取文件的扩展名
    private string Extension => Path.GetExtension(FilePath).ToLowerInvariant();

    // 根据扩展名返回对应的文件类型
    public SolidWorksFileType FileType => Extension switch
    {
        ".sldasm" => SolidWorksFileType.Assembly,
        ".sldprt" => SolidWorksFileType.Part,
        ".slddrw" => SolidWorksFileType.Drawing,
        _ => SolidWorksFileType.UnKnown
    };

    public override string ToString()
    {
        return $"{(IsSetAsActiveFile ? "✓" : "")}{FileName}";
    }
}

public enum SolidWorksFileType
{
    UnKnown = 0,
    Part = 1,
    Assembly = 2,
    Drawing = 3
}