using System.Collections.Generic;
using System.IO;
using System.Linq;
using BatchProcessingSoftware.Core.SolidWorks;

namespace BatchProcessingSoftwareHost.SolidWorks;

public class BatchProcessHost
{
    /// <summary>
    ///     获取SolidWorks版本
    /// </summary>
    public string GetVersion()
    {
        return "1.0.0";
    }

    /// <summary>
    ///     获取当前活动文件
    /// </summary>
    public SolidWorksFileDetails GetActiveFile()
    {
        return new SolidWorksFileDetails(
            "E:\\SolidWorksTestFile\\Mechanical-Bench-Vise-main\\Mechanical-Bench-Vise-main\\Base with fixed jaw.SLDPRT\\");
    }

    /// <summary>
    ///     获取当前活动文件所在目录中的文件
    /// </summary>
    public List<SolidWorksFileDetails> GetActiveFileDirectoryFiles()
    {
        return
        [
            .. Directory.GetFiles(
                "E:\\SolidWorksTestFile\\Mechanical-Bench-Vise-main\\Mechanical-Bench-Vise-main",
                "*.*",
                SearchOption.TopDirectoryOnly
            ).Select(f => new SolidWorksFileDetails(f))
        ];
    }
}