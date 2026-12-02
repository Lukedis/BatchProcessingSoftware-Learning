using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using BatchProcessingSoftware.Core.SolidWorks;

namespace BatchProcessingSoftware.SolidWorks;

/// <summary>
///     客户端
/// </summary>
public class BatchProcessClient
{
    #region Members

    private static readonly HttpClient HttpClient = new();

    private readonly JsonSerializerOptions _jsonSerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    /// <summary>
    ///     主机地址
    /// </summary>
    private string _hostAddress = "";

    /// <summary>
    ///     虚拟数据地址
    /// </summary>
    //private readonly string _dummyDataPath = @"..\..\..\..\BatchProcessingSoftware\SolidWorks\VirtualSolidWorkFiles";
    private readonly string _dummyDataPath = Path.Combine("..", "..", "..", "..", "BatchProcessingSoftware",
        "SolidWorks", "VirtualSolidWorkFiles");

    /// <summary>
    ///     是否使用虚拟数据
    /// </summary>
    private bool UseDummyData => true;

    #endregion

    #region Methods

    public void Connect(string hostAddress)
    {
        _hostAddress = hostAddress;
    }

    public async Task<List<SolidWorksFileDetails>> GetActiveFileAsync()
    {
        // 使用虚拟数据
        if (UseDummyData)
        {
            var files = Directory.GetFiles(_dummyDataPath)
                .Select(Path.GetFullPath)
                .Where(f => !Path.GetFileName(f).StartsWith("~$"))
                .Where(f => f.EndsWith(".SLDASM", StringComparison.InvariantCultureIgnoreCase)
                            || f.EndsWith(".SLDPRT", StringComparison.InvariantCultureIgnoreCase))
                .Select(f => new SolidWorksFileDetails(f))
                .ToList();

            files.FirstOrDefault(f => f.FileName.EndsWith(".SLDASM", StringComparison.InvariantCultureIgnoreCase))
                ?.IsSetAsActiveFile = true;

            return files;
        }

        // 真实的数据
        try
        {
            var response = await HttpClient.GetAsync(_hostAddress + BatchProcessHostUrl.SolidWorksActiveFileList);

            var responseString = await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<List<SolidWorksFileDetails>>(responseString, _jsonSerializerOptions)
                   ?? [];
        }
        catch (Exception e)
        {
            //TODO:处理异常
            return [];
        }
    }

    #endregion
}