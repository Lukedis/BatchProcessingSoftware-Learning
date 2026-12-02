using System;
using BatchProcessingSoftware.AttachedProperties;
using BatchProcessingSoftware.DataModels;
using BatchProcessingSoftware.Services;
using BatchProcessingSoftware.SolidWorks;
using BatchProcessingSoftware.ViewModel;
using BatchProcessingSoftware.ViewModel.ActionsViewModel;
using BatchProcessingSoftware.ViewModel.PageViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace BatchProcessingSoftware.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static void AddCommonServices(this IServiceCollection collection)
    {
        // 瞬态的
        collection.AddTransient<ProcessPageViewModel>();
        collection.AddTransient<ActionsPageViewModel>();
        collection.AddTransient<MacrosPageViewModel>();
        collection.AddTransient<ReporterPageViewModel>();
        collection.AddTransient<HistoryPageViewModel>();
        collection.AddTransient<JobsPageViewModel>();
        collection.AddTransient<SettingsPageViewModel>();
        collection.AddTransient<ConfirmDialogViewModel>();
        collection.AddTransient<PrintSettingsViewModel>();
        collection.AddTransient<CustomPropertiesViewModel>();
        collection.AddTransient<FileInfoViewModel>();

        collection.AddTransient<ErrorViewModel>();
        collection.AddTransient<PrinterService>();
        collection.AddTransient<ApplicationDataContext>();
        collection.AddTransient<DataBaseService>();
        collection.AddTransient<ActionService>();
        collection.AddTransient<JobPageViewModel>();
        collection.AddTransient<BatchProcessClient>();

        // 需要保存到内存中的
        collection.AddSingleton<MainWindowViewModel>();
        collection.AddSingleton<HomePageViewModel>();
        collection.AddSingleton<PageFactory>();
        collection.AddSingleton<SoundService>();
        collection.AddSingleton<DialogService>();
        collection.AddSingleton<FolderService>();
        collection.AddSingleton<Func<DataBaseService>>(x => x.GetRequiredService<DataBaseService>);
        collection.AddSingleton<DataBaseFactory>();
        collection.AddSingleton<FileService>();

        // 获取顶级元素
        collection.AddTopLevelProvider();

        // 更具传入的类型返回相应的视图模型
        collection.AddSingleton<Func<Type, ViewModelBase>>(x => type => type switch
        {
            _ when type == typeof(MainWindowViewModel) => x.GetRequiredService<MainWindowViewModel>(),
            _ when type == typeof(HomePageViewModel) => x.GetRequiredService<HomePageViewModel>(),
            _ when type == typeof(ProcessPageViewModel) => x.GetRequiredService<ProcessPageViewModel>(),
            _ when type == typeof(JobsPageViewModel) => x.GetRequiredService<JobsPageViewModel>(),
            _ when type == typeof(ActionsPageViewModel) => x.GetRequiredService<ActionsPageViewModel>(),
            _ when type == typeof(MacrosPageViewModel) => x.GetRequiredService<MacrosPageViewModel>(),
            _ when type == typeof(ReporterPageViewModel) => x.GetRequiredService<ReporterPageViewModel>(),
            _ when type == typeof(HistoryPageViewModel) => x.GetRequiredService<HistoryPageViewModel>(),
            _ when type == typeof(SettingsPageViewModel) => x.GetRequiredService<SettingsPageViewModel>(),
            _ => throw new InvalidOperationException($"page of type {type.FullName} has not been registered")
        });
    }
}