using System;
using BatchProcessingSoftware.DependencyInjection;
using BatchProcessingSoftware.ViewModel;
using BatchProcessingSoftware.ViewModel.ActionsViewModel;
using BatchProcessingSoftware.ViewModel.PageViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace BatchProcessingSoftware.Design;

public static class DesignData
{
    private static readonly IServiceProvider ServiceProvider;

    static DesignData()
    {
        var serviceCollection = new ServiceCollection();

        serviceCollection.AddCommonServices();

        ServiceProvider = serviceCollection.BuildServiceProvider();
    }

    public static MainWindowViewModel MainWindowViewModel => ServiceProvider.GetRequiredService<MainWindowViewModel>();

    public static HomePageViewModel HomePageViewModel => ServiceProvider.GetRequiredService<HomePageViewModel>();

    public static ProcessPageViewModel ProcessPageViewModel =>
        ServiceProvider.GetRequiredService<ProcessPageViewModel>();

    public static ActionsPageViewModel ActionsPageViewModel =>
        ServiceProvider.GetRequiredService<ActionsPageViewModel>();

    public static MacrosPageViewModel MacrosPageViewModel => ServiceProvider.GetRequiredService<MacrosPageViewModel>();

    public static JobsPageViewModel JobsPageViewModel => ServiceProvider.GetRequiredService<JobsPageViewModel>();

    public static ReporterPageViewModel ReporterPageViewModel =>
        ServiceProvider.GetRequiredService<ReporterPageViewModel>();

    public static HistoryPageViewModel HistoryPageViewModel =>
        ServiceProvider.GetRequiredService<HistoryPageViewModel>();

    public static SettingsPageViewModel SettingsPageViewModel =>
        ServiceProvider.GetRequiredService<SettingsPageViewModel>();

    public static ConfirmDialogViewModel ConfirmDialogViewModel =>
        ServiceProvider.GetRequiredService<ConfirmDialogViewModel>();

    public static PrintSettingsViewModel PrintSettingsViewModel =>
        ServiceProvider.GetRequiredService<PrintSettingsViewModel>();

    public static ErrorViewModel ErrorViewModel => ServiceProvider.GetRequiredService<ErrorViewModel>();
}