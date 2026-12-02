using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using BatchProcessingSoftware.Core.SolidWorks;
using BatchProcessingSoftware.Enum;
using BatchProcessingSoftware.Extensions;
using BatchProcessingSoftware.Services;
using BatchProcessingSoftware.SolidWorks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BatchProcessingSoftware.ViewModel.PageViewModels;

public partial class HomePageViewModel(
    DataBaseFactory dataBaseFactory,
    DialogService dialogService,
    ActionService actionService,
    BatchProcessClient batchProcessClient)
    : PageViewModel(PageName.Home)
{
    #region Methods

    /// <summary>
    ///     覆盖可用列表
    /// </summary>
    public async void ReplaceAvailbleActionList(ObservableCollection<ProcessActionViewModel> actions)
    {
        if (Actions.Any())
        {
            var confirmDialog = new ConfirmDialogViewModel
            {
                Title = "覆盖操作!",
                Message = "你确定要覆盖现有的选项吗?",
                CancelText = "取消",
                ConfirmText = "确定",
                IconText = "\xECC0"
            };

            await dialogService.ShowDialog(confirmDialog);

            if (!confirmDialog.IsConfirmed)
                return;
        }

        Actions = [.. actions];
    }

    #endregion

    #region Properties

    [ObservableProperty] [JsonIgnore] private int _selectedActionIndex = -1;

    [ObservableProperty] private ObservableCollection<AvailableActionItemViewModel> _availableActionsList = [];

    [ObservableProperty] private ObservableCollection<SolidWorksFileDetails> _solidWorksFileList = [];

    [ObservableProperty] private SolidWorksFileDetails? _selectedSolidWorksFile;

    public ObservableCollection<ProcessActionViewModel> Actions
    {
        get;
        set => this.SetAndObserveEverything(value, ref field, [nameof(HasChanged)]);
    } = [];

    [ObservableProperty] private ObservableCollection<ProcessViewModel> _processList = [];

    [ObservableProperty] private bool _quickView;

    [ObservableProperty] private bool _saveOnClose = true;

    #endregion

    #region Commands

    [RelayCommand]
    private async Task InitializationListAsync()
    {
        AvailableActionsList = actionService.GetAvailableAction();

        using var dataBaseService = dataBaseFactory.GetDataBaseService();
        ProcessList =
        [
            .. dataBaseService.GetProcesses()
                .Select(f => f.ToViewModel())
                .OrderBy(f => f.JobName)
        ];

        // 获取solidworks文件列表
        //batchProcessClient.Connect(dataBaseService.GetSettings().SolidWorksHost);
        batchProcessClient.Connect("http://localhost:5000");
        await SetSolidWorksFileList();
    }

    private async Task SetSolidWorksFileList()
    {
        SolidWorksFileList =
        [
            .. (await batchProcessClient.GetActiveFileAsync())
            .OrderByDescending(f => f.IsSetAsActiveFile) // 按照是否是活动文件升序排序
            .ThenBy(f => f.FileName) // 在按照文件名排序
        ];
    }

    /// <summary>
    ///     添加操作到当前流程。
    /// </summary>
    [RelayCommand]
    private void AddActionToProcess(AvailableActionItemViewModel item)
    {
        InsertAction(item, -1);
    }

    /// <summary>
    ///     插入操作并更新排序。
    /// </summary>
    public void InsertAction(AvailableActionItemViewModel item, int index)
    {
        if (item.ActionViewModel == null)
            return;

        var copy = new AvailableActionItemViewModel();

        copy.RestoreSnapshot(item.CreateSnapshot());

        // 设置ID
        copy.ActionViewModel!.Id = Guid.NewGuid().ToString("N");

        if (index <= -1 || index > Actions.Count || Actions.Count == 0)
        {
            Actions.Add(copy.ActionViewModel);

            // 新添加的操作自动选中
            SelectedActionIndex = Actions.Count - 1;
        }
        else
        {
            Actions.Insert(index, copy.ActionViewModel);

            SelectedActionIndex = index;
        }

        // 更新排序
        UpdateActionSortOrder();
    }

    /// <summary>
    ///     更新当前流程中的操作排序。
    /// </summary>
    [RelayCommand]
    private void UpdateActionSortOrder()
    {
        for (var i = 0; i < Actions.Count; i++)
            Actions[i].SortOrder = i;
    }

    /// <summary>
    ///     删除当前流程中的操作。
    ///     删除后自动选择合适的操作。
    /// </summary>
    [RelayCommand]
    private void DeleteAction(ProcessActionViewModel item)
    {
        var index = Actions.IndexOf(item);

        if (index == -1)
            return;

        // 删除
        Actions.RemoveAt(index);

        // 没有操作了
        if (Actions.Count == 0)
        {
            SelectedActionIndex = -1;

            return;
        }

        if (index >= Actions.Count)
            index = Actions.Count - 1;

        SelectedActionIndex = index;

        UpdateActionSortOrder();
    }

    [RelayCommand]
    private void OpenFile()
    {
        if (SelectedSolidWorksFile is null) return;

        Process.Start(new ProcessStartInfo
        {
            FileName = SelectedSolidWorksFile.FilePath,
            UseShellExecute = true
        });
    }

    [RelayCommand]
    private void FindDrawing()
    {
        if (SelectedSolidWorksFile is null) return;

        var drawingPath = Path.ChangeExtension(SelectedSolidWorksFile.FilePath, ".slddrw");

        if (!File.Exists(drawingPath)) return;

        // 修复大小写
        drawingPath = Directory.GetFiles(Path.GetDirectoryName(drawingPath)!, Path.GetFileName(drawingPath)).First();

        // 如果已在列表中，则不要添加
        if (SolidWorksFileList.Any(f => string.Equals(f.FilePath, drawingPath, StringComparison.OrdinalIgnoreCase)))
            return;

        SolidWorksFileList.Add(new SolidWorksFileDetails(drawingPath));
    }

    [RelayCommand]
    private void OpenFolder()
    {
        if (SelectedSolidWorksFile is null) return;

        if (OperatingSystem.IsWindows())
            Process.Start("explorer", $"/select,\"{SelectedSolidWorksFile.FilePath}\"");
        else if (OperatingSystem.IsMacOS())
            Process.Start("open", $"-R \"{SelectedSolidWorksFile.FilePath}\"");
    }

    [RelayCommand]
    private async Task DeleteFileAsync()
    {
        if (SelectedSolidWorksFile == null) return;

        var confirmDialog = new ConfirmDialogViewModel
        {
            CancelText = "取消",
            ConfirmText = "确定",
            Title = "删除文件",
            Message = $"你确定要删除当前文件吗{SelectedSolidWorksFile.FileName}"
        };

        await dialogService.ShowDialog(confirmDialog);

        if (!confirmDialog.IsConfirmed)
            return;

        SolidWorksFileList.Remove(SelectedSolidWorksFile);
    }

    /// <summary>
    ///     运行操作列表
    /// </summary>
    [RelayCommand]
    private void RunJobs()
    {
    }

    #endregion
}