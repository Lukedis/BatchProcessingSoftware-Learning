using Avalonia;
using System;
using System.Diagnostics;
using BatchProcessingSoftware.Services;

namespace BatchProcessingSoftware;

class Program
{
    // Initialization code. Don't use any Avalonia, third-party APIs or any
    // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
    // yet and stuff might break.
    [STAThread]
    public static void Main(string[] args)
    {
        try
        {
            BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
        }
        catch (Exception ex)
        {
            // 获取上次的崩溃数据
            var lastCrashData = CrashService.GetCrashData();
                
            // 如果写入成功则重新启动
            if (CrashService.SetCrashData(ex))
            {
                // 如果距离上次崩溃超过 10 秒，则自动重启；
                // 否则认为程序连续崩溃，停止自动重启，避免无限重启循环。
                if (lastCrashData is null || lastCrashData.CrashDateTime < DateTimeOffset.UtcNow - TimeSpan.FromSeconds(10))
                {
                    try
                    {
                        // 重新启动应用程序
                        Process.Start(typeof(Program).Assembly.Location.Replace(".dll", ".exe"));
                    }
                    catch
                    {
                        // 10秒内再次崩溃，退出应用程序
                        // 不自动重启，防止无限重启循环
                    }        
                }
            }
        }
    }

    // Avalonia configuration, don't remove; also used by visual designer.
    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
#if DEBUG
            .WithDeveloperTools()
#endif
            .WithInterFont()
            .LogToTrace();
}