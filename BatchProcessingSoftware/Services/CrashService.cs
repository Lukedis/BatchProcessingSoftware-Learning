using System;
using System.IO;
using System.Text.Json;
using BatchProcessingSoftware.Crash;
using Path = System.IO.Path;

namespace BatchProcessingSoftware.Services;

public static class CrashService
{
    // 父文件夹的位置
    private static readonly string ParentFolderPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
        "BatchProcessingSoftware");

    // 崩溃文件的路径
    private static readonly string CrashDataFilePath = Path.Combine(ParentFolderPath, "LastCrushDate.json");

    // 写入崩溃数据
    public static bool SetCrashData(Exception exception)
    {
        try
        {
            // 如果目录不存在则创建
            Directory.CreateDirectory(ParentFolderPath);

            // 要写入的内容   
            var jsonString = JsonSerializer.Serialize(new CrashData
            {
                CrashDateTime = DateTimeOffset.UtcNow,
                ErrorMessage = exception.Message,
                StackTrace = exception.StackTrace ?? string.Empty,
                CrushSource = exception.TargetSite?.ToString() ?? string.Empty
            });

            // 写入文件
            File.WriteAllText(CrashDataFilePath, jsonString);

            return true;
        }
        catch (Exception)
        {
            // TODO:处理崩溃
        }

        return false;
    }

    // 读取崩溃数据
    public static CrashData? GetCrashData()
    {
        try
        {
            if (File.Exists(CrashDataFilePath))
            {
                var jsonString = File.ReadAllText(CrashDataFilePath);
                return JsonSerializer.Deserialize<CrashData>(jsonString);
            }
        }
        catch (Exception)
        {
            ClearCrashData();
        }

        return null;
    }

    public static void ClearCrashData()
    {
        try
        {
            if (File.Exists(CrashDataFilePath))
                File.Delete(CrashDataFilePath);
        }
        catch (Exception)
        {
            // Ignore
        }
    }
}