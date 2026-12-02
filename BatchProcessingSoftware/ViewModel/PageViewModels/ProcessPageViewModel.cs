using System;
using System.Collections.ObjectModel;
using System.Linq;
using BatchProcessingSoftware.Enum;
using BatchProcessingSoftware.Extensions;
using BatchProcessingSoftware.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BatchProcessingSoftware.ViewModel.PageViewModels;

public partial class ProcessPageViewModel(
    DataBaseService dataBaseService,
    DialogService dialogService,
    ActionService actionService) : PageViewModel(PageName.Process)
{
    #region Constructor

    // public ProcessPageViewModel(
    //     )
    //     : base(PageName.Process)
    // {
    //     _dataBaseService = dataBaseService;
    //     _dialogService = dialogService;
    //     _actionService = actionService;
    //
    //     // 初始化数据
    //     InitializationList();
    // }

    #endregion

    #region Members

    // private readonly DataBaseService _dataBaseService;
    //
    // private readonly DialogService _dialogService;
    //
    // private readonly ActionService _actionService;

    #endregion

    #region Properties

    [ObservableProperty] private SelectableItemListViewModel<ProcessViewModel>? _processList;

    [ObservableProperty] private ObservableCollection<AvailableActionItemViewModel>? _availableActionsList;

    #endregion

    #region Commands

    [RelayCommand]
    private void InitializationList()
    {
        ProcessList = new SelectableItemListViewModel<ProcessViewModel>(
            "是否删除流程项？",
            dialogService,
            () =>
            {
                var processes = dataBaseService.GetProcesses();

                // TODO:更新标题与描述

                return
                [
                    .. processes
                        .OrderBy(x => x.JobName)
                        .Select(x => x.ToViewModel())
                ];
            },
            () => new ProcessViewModel
            {
                Id = Guid.NewGuid().ToString("N"),
                IsNewItem = true,
                JobName = "新的文件信息"
            },
            id => { dataBaseService.DeleteProcessesItem(id); },
            item =>
            {
                dataBaseService.AddProcessesItem(
                    item.ToDataModel());
            },
            item =>
            {
                UpdateActionSortOrder();

                dataBaseService.UpdateProcessesItem(
                    item.ToDataModel());
            });

        AvailableActionsList = actionService.GetAvailableAction();

        ProcessList.FetchList();
    }

    /// <summary>
    ///     添加操作到当前流程。
    /// </summary>
    [RelayCommand]
    private void AddActionToProcess(AvailableActionItemViewModel item)
    {
        InsertActionToProcess(item, -1);
    }

    /// <summary>
    ///     插入操作并更新排序。
    /// </summary>
    public void InsertActionToProcess(AvailableActionItemViewModel item, int index)
    {
        var process = ProcessList?.SelectedItem;

        if (process == null)
            return;

        if (item.ActionViewModel == null)
            return;

        var copy = new AvailableActionItemViewModel();

        copy.RestoreSnapshot(item.CreateSnapshot());

        copy.ActionViewModel!.Id = Guid.NewGuid().ToString("N");

        if (index <= -1 || index > process.Actions.Count || process.Actions.Count == 0)
        {
            process.Actions.Add(copy.ActionViewModel);

            // 新添加的操作自动选中
            process.SelectedActionIndex = process.Actions.Count - 1;
        }
        else
        {
            process.Actions.Insert(index, copy.ActionViewModel);

            process.SelectedActionIndex = index;
        }

        UpdateActionSortOrder();
    }

    /// <summary>
    ///     更新当前流程中的操作排序。
    /// </summary>
    [RelayCommand]
    private void UpdateActionSortOrder()
    {
        var process = ProcessList?.SelectedItem;

        if (process == null)
            return;

        for (var i = 0; i < process.Actions.Count; i++)
            process.Actions[i].SortOrder = i;
    }

    /// <summary>
    ///     删除当前流程中的操作。
    ///     删除后自动选择合适的操作。
    /// </summary>
    [RelayCommand]
    private void DeleteActionFromProcess(ProcessActionViewModel item)
    {
        var process = ProcessList?.SelectedItem;

        if (process == null)
            return;

        var actions = process.Actions;

        var index = actions.IndexOf(item);

        if (index == -1)
            return;

        // 删除
        actions.RemoveAt(index);

        // 没有操作了
        if (actions.Count == 0)
        {
            process.SelectedActionIndex = -1;

            return;
        }

        if (index >= actions.Count)
            index = actions.Count - 1;

        process.SelectedActionIndex = index;

        UpdateActionSortOrder();
    }

    #endregion
}