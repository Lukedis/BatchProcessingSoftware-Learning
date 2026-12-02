using System;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Threading;
using BatchProcessingSoftware.Core.SolidWorks;
using BatchProcessingSoftwareHost.SolidWorks;
using BatchProcessingSoftwareHost.ViewModels;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace BatchProcessingSoftwareHost;

internal sealed class Program
{
    private static readonly CancellationTokenSource Cts = new();
    public static WebApplication? WebApp { get; private set; }

    // Initialization code. Don't use any Avalonia, third-party APIs or any
    // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
    // yet and stuff might break.
    [STAThread]
    public static void Main(string[] args)
    {
        // 创建 ASP.NET Core
        var builder = WebApplication.CreateBuilder(args);

        // 注入服务
        builder.Services.AddSingleton<MainWindowViewModel>();
        builder.Services.AddSingleton<BatchProcessHost>();

        // Kestrel 监听地址
        builder.WebHost.UseUrls("http://localhost:5000");

        // 构建 WebApplication
        WebApp = builder.Build();

        // 注册 API
        WebApp.MapGet("/",
            ([FromServices] MainWindowViewModel viewModel,
                [FromServices] BatchProcessHost batchProcessHost) =>
            {
                Dispatcher.UIThread.Post(() => { viewModel.Greeting = batchProcessHost.GetVersion(); });

                return $"Hello{viewModel.Greeting}";
            });

        // 注册 API
        WebApp.MapGet(BatchProcessHostUrl.SolidWorksActiveFileList,
            ([FromServices] BatchProcessHost batchProcessHost)
            => batchProcessHost.GetActiveFileDirectoryFiles());

        // 后台启动 Kestrel
        Task.Run(() => WebApp.RunAsync(Cts.Token));

        try
        {
            // 启动 Avalonia
            BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
        }
        finally
        {
            // Avalonia 关闭后，通知 Kestrel 停止
            Cts.Cancel();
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