using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using BatchProcessingSoftware.Enum;
using BatchProcessingSoftware.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BatchProcessingSoftware.ViewModel.PageViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    #region Private Members

    private readonly PageFactory _pageFactory;

    #endregion

    #region Constructor

    public MainWindowViewModel(PageFactory pageFactory, DialogService dialogService, DataBaseFactory dataBaseFactory)
    {
        _pageFactory = pageFactory;
        DialogService = dialogService;

        // 创建数据库和表，(执行迁移)
        var dbContext = dataBaseFactory.GetDataBaseService();
        dbContext.ApplyMigrations();

        // 初始化页面
        CurrentPage = _pageFactory.GetViewModel<HomePageViewModel>();
    }

    #endregion

    #region Methods

    private void NavigateTo<T>() where T : PageViewModel
    {
        CurrentPage = _pageFactory.GetViewModel<T>();
    }

    #endregion

    #region Properties

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsHomePageIsActive))]
    [NotifyPropertyChangedFor(nameof(IsProcessPageIsActive))]
    [NotifyPropertyChangedFor(nameof(IsActionsPageIsActive))]
    [NotifyPropertyChangedFor(nameof(IsMacrosPageIsActive))]
    [NotifyPropertyChangedFor(nameof(IsReporterPageIsActive))]
    [NotifyPropertyChangedFor(nameof(IsHistoryPageIsActive))]
    [NotifyPropertyChangedFor(nameof(IsSettingsPageIsActive))]
    [NotifyPropertyChangedFor(nameof(IsJobPageIsActive))]
    private PageViewModel? _currentPage;

    public DialogService DialogService { get; }

    public bool IsHomePageIsActive => CurrentPage is { PageName: PageName.Home };

    public bool IsProcessPageIsActive => CurrentPage is { PageName: PageName.Process };

    public bool IsActionsPageIsActive => CurrentPage is { PageName: PageName.Actions };

    public bool IsMacrosPageIsActive => CurrentPage is { PageName: PageName.Macros };

    public bool IsJobPageIsActive => CurrentPage is { PageName: PageName.Job };

    public bool IsReporterPageIsActive => CurrentPage is { PageName: PageName.Reporter };

    public bool IsHistoryPageIsActive => CurrentPage is { PageName: PageName.History };

    public bool IsSettingsPageIsActive => CurrentPage is { PageName: PageName.Settings };

    #endregion

    #region Commands

    [RelayCommand]
    private void NavigateToHomePage()
    {
        NavigateTo<HomePageViewModel>();
    }


    [RelayCommand]
    private void NavigateToJobPage()
    {
        NavigateTo<JobsPageViewModel>();
    }

    [RelayCommand]
    private void NavigateToProcessPage()
    {
        CurrentPage = _pageFactory.GetViewModel<ProcessPageViewModel>();
    }

    [RelayCommand]
    private void NavigateToActionsPage()
    {
        CurrentPage = _pageFactory.GetViewModel<ActionsPageViewModel>();
    }

    [RelayCommand]
    private void NavigateToMacrosPage()
    {
        CurrentPage = _pageFactory.GetViewModel<MacrosPageViewModel>();
    }

    [RelayCommand]
    private void NavigateToReporterPage()
    {
        CurrentPage = _pageFactory.GetViewModel<ReporterPageViewModel>();
    }

    [RelayCommand]
    private void NavigateToHistoryPage()
    {
        CurrentPage = _pageFactory.GetViewModel<HistoryPageViewModel>();
    }

    [RelayCommand]
    private void NavigateToSettingsPage()
    {
        CurrentPage = _pageFactory.GetViewModel<SettingsPageViewModel>();
    }

    [RelayCommand]
    private async Task CloseApplicationAsync()
    {
        // 弹出对话框
        var confirmDialogViewModel = new ConfirmDialogViewModel
        {
            Title = "退出应用程序",
            Message = "你确定要退出应用程序吗?",
            CancelText = "取消",
            ConfirmText = "确定",
            IconText = "\xEEDE;"
        };

        // 等待用户选择
        await DialogService.ShowDialog(confirmDialogViewModel);

        // 如果选择的是取消则返回
        if (!confirmDialogViewModel.IsConfirmed) return;

        // 否则退出应用程序
        if (Application.Current!.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime lifetime)
            lifetime.Shutdown();
    }

    #endregion
}