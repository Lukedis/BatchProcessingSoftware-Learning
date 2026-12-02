using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Metadata;
using BatchProcessingSoftware.DependencyInjection;
using BatchProcessingSoftware.Services;
using BatchProcessingSoftware.View;
using BatchProcessingSoftware.ViewModel;
using BatchProcessingSoftware.ViewModel.PageViewModels;
using Microsoft.Extensions.DependencyInjection;

[assembly: XmlnsDefinition("https://github.com/avaloniaui",
    "BatchProcessingSoftware.TemplateControls")]

namespace BatchProcessingSoftware;

public class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        // 创建服务容器
        var collection = new ServiceCollection();

        // 添加公共服务
        collection.AddCommonServices();

        // 创建服务提供者
        var serviceProvider = collection.BuildServiceProvider();

        // 判断应用程序的生命周期
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            desktop.MainWindow = new MainWindow
            {
                DataContext = serviceProvider.GetRequiredService<MainWindowViewModel>()
            };

        // 从日志中读取崩溃数据
        var lastCrashData = CrashService.GetCrashData();

        // 如果上次发生了崩溃
        if (lastCrashData != null)
        {
            // 显示崩溃数据
            new ErrorWindow
            {
                DataContext = new ErrorViewModel
                {
                    Title = lastCrashData.ErrorMessage ?? string.Empty,
                    Description = $"崩溃的来源是:{lastCrashData.CrushSource}\r\n" +
                                  $"出现以下错误:\r\n\r\n" +
                                  $"{lastCrashData.ErrorMessage}\r\n\r\n" +
                                  $"堆栈跟踪:\r\n{lastCrashData.StackTrace}"
                }
            }.Show();

            // 延迟10秒删除崩溃数据
            Task.Delay(10000).ContinueWith(_ =>
            {
                // 清理崩溃数据
                CrashService.ClearCrashData();
            });
        }

        base.OnFrameworkInitializationCompleted();
    }
}