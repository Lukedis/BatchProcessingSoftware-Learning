using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using BatchProcessingSoftware.DataModels;
using BatchProcessingSoftware.Enum;
using BatchProcessingSoftware.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BatchProcessingSoftware.ViewModel.PageViewModels;

public partial class SettingsPageViewModel : PageViewModel
{
    #region Constructor

    public SettingsPageViewModel(DataBaseFactory dataBaseFactory, FolderService folderService)
        : base(PageName.Settings)
    {
        _dataBaseFactory = dataBaseFactory;
        _folderService = folderService;


        // 从数据库中加载数据
        LoadSettingForDataBase();
    }

    #endregion

    #region Properties

    [ObservableProperty] private bool _skipReadOnlyFiles;

    [ObservableProperty] private bool _allowDuplicatesFiles;

    [ObservableProperty] private ObservableCollection<string> _localResourcePaths = [];

    [ObservableProperty] private ObservableCollection<string> _solidWorksHosts =
    [
        "local host",
        "192.168.101.3",
        "127.0.0.1"
    ];

    [ObservableProperty] private string _solidWorksHost = "";

    [ObservableProperty] private ObservableCollection<string> _pdmVaultNames =
    [
        "Vault Name 1",
        "Vault Name 2",
        "Vault Name 3"
    ];

    [ObservableProperty] private string _pdmVaultName = "";

    [ObservableProperty] private string _pdmAccount = "";

    [ObservableProperty] private string _pdmPassWord = "";

    [ObservableProperty] private string _pdmConcatenateStrings = "已连接";

    [ObservableProperty] private string _hostConnectionString = "扫描中...";

    #endregion

    #region Memters

    private bool _isLoading;
    private readonly DataBaseFactory _dataBaseFactory;
    private readonly FolderService _folderService;

    #endregion

    #region Commands

    [RelayCommand]
    private void PdmLogin()
    {
        // TODO:登录到PDME中

        // 保存到数据库中
        SaveSettingToDatabase();
    }

    [RelayCommand]
    private void DelectedLocalResourcePaths(string path)
    {
        // 判断是否选中
        if (string.IsNullOrEmpty(path)) return;

        // 从集合中删除
        LocalResourcePaths.Remove(path);

        // 提交到数据库中
        SaveSettingToDatabase();
    }

    [RelayCommand]
    private async Task AddNewLocalResourcePath()
    {
        // 等待用户选择文件路径
        var filePath = await _folderService.FolderPicker();

        // 防止重复添加相同的路径
        if (string.IsNullOrEmpty(filePath)
            || LocalResourcePaths.Any(resourcePaths =>
                string.Equals(resourcePaths, filePath, StringComparison.InvariantCultureIgnoreCase)))
            return;

        // 加载到集合中
        LocalResourcePaths.Add(filePath);

        // 按照字母排序
        LocalResourcePaths = [.. LocalResourcePaths.Order(StringComparer.Ordinal)];

        // 保存到数据库中
        SaveSettingToDatabase();
    }

    #endregion

    #region Methods

    protected override void OnPropertyChanged(PropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);

        // 数据加载阶段禁止保存
        if (_isLoading)
            return;

        // 这些属性改变立即保存到数据库中
        if (e.PropertyName is nameof(SkipReadOnlyFiles) or nameof(AllowDuplicatesFiles) or nameof(SolidWorksHost))
            SaveSettingToDatabase();
    }

    /// <summary>
    ///     从数据库读取配置
    /// </summary>
    private void LoadSettingForDataBase()
    {
        _isLoading = true;

        // 从数据库中读取数据
        using var dataBaseService = _dataBaseFactory.GetDataBaseService();
        var settings = dataBaseService.GetSettings();

        // 将数据模型转换成视图模型
        LocalResourcePaths = new ObservableCollection<string>(settings.LocalResourcePaths ?? []);
        SolidWorksHosts = new ObservableCollection<string>(settings.SolidWorksHosts ?? []);
        PdmVaultNames = new ObservableCollection<string>(settings.PdmVaultNames ?? []);
        SkipReadOnlyFiles = settings.SkipReadOnlyFiles;
        AllowDuplicatesFiles = settings.AllowDuplicateFiles;
        SolidWorksHost = settings.SolidWorksHost;
        PdmVaultName = settings.PdmVaultName;
        PdmAccount = settings.PdmAccount;
        PdmPassWord = settings.PdmPassword;

        _isLoading = false;
    }

    /// <summary>
    ///     保存配置
    /// </summary>
    private void SaveSettingToDatabase()
    {
        using var dataBaseService = _dataBaseFactory.GetDataBaseService();
        dataBaseService.SaveSettings(ConvertToDataModel());
    }

    private SettingsDataModel ConvertToDataModel()
    {
        return new SettingsDataModel
        {
            LocalResourcePaths = [.. LocalResourcePaths],
            SolidWorksHosts = [.. SolidWorksHosts],
            SolidWorksHost = SolidWorksHost,
            PdmVaultNames = [.. PdmVaultNames],
            PdmVaultName = PdmVaultName,
            SkipReadOnlyFiles = SkipReadOnlyFiles,
            AllowDuplicateFiles = AllowDuplicatesFiles,
            PdmAccount = PdmAccount,
            PdmPassword = PdmPassWord
        };
    }

    #endregion
}