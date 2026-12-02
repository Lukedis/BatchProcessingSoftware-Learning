using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using BatchProcessingSoftware.Enum;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BatchProcessingSoftware.ViewModel;

/// <summary>
///     Jobs 页面排序列
/// </summary>
public enum JobSortColumn
{
    Name,
    Description,
    Progress,
    Status,
    Date
}

public partial class JobsPageViewModel : PageViewModel
{
    #region Constructor

    public JobsPageViewModel() : base(PageName.Job)
    {
        InitializeVirtualData();

        UpdateSortIndicators();
        UpdateSummaryCards();
        ApplyFilter();
    }

    #endregion

    private void InitializeVirtualData()
    {
        AllJobs =
        [
            new JobsItemViewModel
            {
                JobName = "零件批处理",
                Description = "批量处理 SolidWorks 零件文件",
                Status = JobStatus.Running,
                TotalFiles = 100,
                CompletedFiles = 65,
                DateText = "2026-08-29 19:20",
                ElapsedMs = 125000
            },

            new JobsItemViewModel
            {
                JobName = "大型装配体处理",
                Description = "批量处理大型 SolidWorks 装配体及其关联零件",
                Status = JobStatus.Running,
                TotalFiles = 320,
                CompletedFiles = 187,
                DateText = "2026-08-29 19:05",
                ElapsedMs = 486000
            },

            new JobsItemViewModel
            {
                JobName = "自定义属性同步",
                Description = "同步模型中的自定义属性和配置属性",
                Status = JobStatus.Running,
                TotalFiles = 240,
                CompletedFiles = 96,
                DateText = "2026-08-29 18:55",
                ElapsedMs = 312000
            },

            new JobsItemViewModel
            {
                JobName = "STEP 文件转换",
                Description = "将 SolidWorks 模型批量转换为 STEP 格式",
                Status = JobStatus.Running,
                TotalFiles = 180,
                CompletedFiles = 45,
                DateText = "2026-08-29 18:42",
                ElapsedMs = 208000
            },

            new JobsItemViewModel
            {
                JobName = "产品模型批量导出",
                Description = "导出产品模型并生成对应的外部 CAD 文件",
                Status = JobStatus.Running,
                TotalFiles = 75,
                CompletedFiles = 18,
                DateText = "2026-08-29 18:15",
                ElapsedMs = 154000
            },

            // =========================================================
            // Success
            // =========================================================

            new JobsItemViewModel
            {
                JobName = "装配体转换",
                Description = "批量转换装配体文件",
                Status = JobStatus.Success,
                TotalFiles = 50,
                CompletedFiles = 50,
                DateText = "2026-08-29 18:30",
                ElapsedMs = 256000
            },

            new JobsItemViewModel
            {
                JobName = "工程图 PDF 导出",
                Description = "批量导出 PDF 工程图并保存到指定目录",
                Status = JobStatus.Success,
                TotalFiles = 120,
                CompletedFiles = 120,
                DateText = "2026-08-29 17:50",
                ElapsedMs = 365000
            },

            new JobsItemViewModel
            {
                JobName = "BOM 数据生成",
                Description = "根据装配体结构生成物料清单",
                Status = JobStatus.Success,
                TotalFiles = 86,
                CompletedFiles = 86,
                DateText = "2026-08-29 17:20",
                ElapsedMs = 198000
            },

            new JobsItemViewModel
            {
                JobName = "模型检查",
                Description = "检查模型属性、配置以及自定义属性",
                Status = JobStatus.Success,
                TotalFiles = 64,
                CompletedFiles = 64,
                DateText = "2026-08-29 16:40",
                ElapsedMs = 142000
            },

            new JobsItemViewModel
            {
                JobName = "设计文件归档",
                Description = "将已经完成的设计文件移动到归档目录",
                Status = JobStatus.Success,
                TotalFiles = 210,
                CompletedFiles = 210,
                DateText = "2026-08-29 15:55",
                ElapsedMs = 524000
            },

            new JobsItemViewModel
            {
                JobName = "零件缩略图生成",
                Description = "为所有零件生成预览缩略图",
                Status = JobStatus.Success,
                TotalFiles = 156,
                CompletedFiles = 156,
                DateText = "2026-08-29 15:30",
                ElapsedMs = 287000
            },

            // =========================================================
            // Failed
            // =========================================================

            new JobsItemViewModel
            {
                JobName = "工程图导出",
                Description = "批量导出 PDF 工程图",
                Status = JobStatus.Failed,
                TotalFiles = 30,
                CompletedFiles = 12,
                DateText = "2026-08-29 17:45",
                ElapsedMs = 98000
            },

            new JobsItemViewModel
            {
                JobName = "模型格式转换",
                Description = "将旧版本模型转换为当前 SolidWorks 格式",
                Status = JobStatus.Failed,
                TotalFiles = 95,
                CompletedFiles = 37,
                DateText = "2026-08-29 16:55",
                ElapsedMs = 175000
            },

            new JobsItemViewModel
            {
                JobName = "批量打印任务",
                Description = "将工程图发送到默认打印机进行批量打印",
                Status = JobStatus.Failed,
                TotalFiles = 42,
                CompletedFiles = 8,
                DateText = "2026-08-29 15:40",
                ElapsedMs = 87000
            },

            new JobsItemViewModel
            {
                JobName = "属性导入",
                Description = "从 Excel 文件读取并导入模型自定义属性",
                Status = JobStatus.Failed,
                TotalFiles = 68,
                CompletedFiles = 0,
                DateText = "2026-08-29 14:25",
                ElapsedMs = 12000
            },

            // =========================================================
            // Paused
            // =========================================================

            new JobsItemViewModel
            {
                JobName = "模型批量重建",
                Description = "重新计算所有模型的特征和配置",
                Status = JobStatus.Paused,
                TotalFiles = 200,
                CompletedFiles = 75,
                DateText = "2026-08-29 16:10",
                ElapsedMs = 180000
            },

            new JobsItemViewModel
            {
                JobName = "PDF 批量导出",
                Description = "批量生成工程图 PDF 文件",
                Status = JobStatus.Paused,
                TotalFiles = 150,
                CompletedFiles = 91,
                DateText = "2026-08-29 14:50",
                ElapsedMs = 412000
            },

            new JobsItemViewModel
            {
                JobName = "装配体数据分析",
                Description = "分析大型装配体中的零件数量和层级关系",
                Status = JobStatus.Paused,
                TotalFiles = 36,
                CompletedFiles = 14,
                DateText = "2026-08-29 13:30",
                ElapsedMs = 93000
            },

            // =========================================================
            // Long Text
            // =========================================================

            new JobsItemViewModel
            {
                JobName = "这是一个非常非常长的批处理任务名称用于测试作业名称列的文本截断效果",
                Description = "这是一个特别长的任务描述，用来测试当前表格在窗口尺寸较小或者描述内容特别长的时候是否能够正确显示省略号，而不会影响其他列的布局",
                Status = JobStatus.Running,
                TotalFiles = 500,
                CompletedFiles = 278,
                DateText = "2026-08-29 12:15",
                ElapsedMs = 856000
            },

            new JobsItemViewModel
            {
                JobName = "超长装配体模型自动化批处理任务",
                Description = "处理包含大量零件、多个配置以及复杂特征树的大型装配体文件",
                Status = JobStatus.Success,
                TotalFiles = 430,
                CompletedFiles = 430,
                DateText = "2026-08-29 11:40",
                ElapsedMs = 1245000
            },

            // =========================================================
            // Edge Cases
            // =========================================================

            new JobsItemViewModel
            {
                JobName = "空任务测试",
                Description = "用于测试零文件任务的显示效果",
                Status = JobStatus.Success,
                TotalFiles = 1,
                CompletedFiles = 1,
                DateText = "2026-08-29 10:20",
                ElapsedMs = 3000
            },

            new JobsItemViewModel
            {
                JobName = "等待处理任务",
                Description = "任务已经创建，等待开始处理",
                Status = JobStatus.Paused,
                TotalFiles = 1000,
                CompletedFiles = 0,
                DateText = "2026-08-29 09:45",
                ElapsedMs = 0
            }
        ];
    }

    #region Search

    [ObservableProperty]
    private string _searchText = "";

    partial void OnSearchTextChanged(string value) => ApplyFilter();

    #endregion

    #region Jobs

    [ObservableProperty]
    private ObservableCollection<JobsItemViewModel> _allJobs = [];

    [ObservableProperty]
    private ObservableCollection<JobsItemViewModel> _filteredJobs = [];

    #endregion

    #region Summary

    [ObservableProperty]
    private int _totalJobs;

    [ObservableProperty]
    private int _failedJobs;

    [ObservableProperty]
    private int _successfulJobs;

    [ObservableProperty]
    private string _totalRunTime = "0h 0m";

    [ObservableProperty]
    private string _failuresJobs = "0 error";

    [ObservableProperty]
    private string _successRate = "0% success rate";

    [ObservableProperty]
    private string _currentlyRunningJobs = "0 running";

    private void UpdateSummaryCards()
    {
        TotalJobs = AllJobs.Count;
        SuccessfulJobs = AllJobs.Count(x => x.Status == JobStatus.Success);
        FailedJobs = AllJobs.Count(x => x.Status == JobStatus.Failed);

        var runningCount = AllJobs.Count(x => x.Status == JobStatus.Running);
        var pausedCount = AllJobs.Count(x => x.Status == JobStatus.Paused);
        CurrentlyRunningJobs = $"{runningCount} running";
        SuccessRate = TotalJobs > 0
                ? $"{(double)SuccessfulJobs / TotalJobs * 100:0}% success rate"
                : "0% success rate";
        FailuresJobs = $"{pausedCount} paused, {FailedJobs} error";
        var totalMilliseconds = AllJobs.Sum(x => x.ElapsedMs);
        var totalTime = TimeSpan.FromMilliseconds(totalMilliseconds);
        TotalRunTime = totalTime.TotalHours >= 1
                ? $"{(int)totalTime.TotalHours}h {totalTime.Minutes}m"
                : $"{totalTime.Minutes}m {totalTime.Seconds}s";
    }

    #endregion

    #region Job State

    public void SetJobStatus(JobsItemViewModel job, JobStatus status)
    {
        job.Status = status;

        if (status is JobStatus.Success or JobStatus.Failed)
        {
            job.CompletedAt = DateTime.Now;

            job.DateText =
                $"Completed {DateTime.Now:yyyy-MM-dd HH:mm}";
        }

        UpdateSummaryCards();
        ApplyFilter();
    }

    #endregion

    #region Filter

    [ObservableProperty]
    private string _activeFilter = "All";

    [ObservableProperty]
    private bool _isFilterAll = true;

    [ObservableProperty]
    private bool _isFilterRunning;

    [ObservableProperty]
    private bool _isFilterSuccessful;

    [ObservableProperty]
    private bool _isFilterFailed;

    [ObservableProperty]
    private bool _isFilterPaused;

    partial void OnActiveFilterChanged(string value)
    {
        IsFilterAll = value == "All";
        IsFilterRunning = value == "Running";
        IsFilterSuccessful = value == "Successful";
        IsFilterFailed = value == "Failed";
        IsFilterPaused = value == "Paused";

        ApplyFilter();
    }

    [RelayCommand]
    private void SetFilter(string filter)
    {
        if (string.IsNullOrWhiteSpace(filter))
            return;

        ActiveFilter = filter;
    }

    #endregion

    #region Sort

    [ObservableProperty]
    private JobSortColumn _currentSortColumn = JobSortColumn.Date;

    [ObservableProperty]
    private bool _isSortAscending;

    [ObservableProperty]
    private bool _isSortByName;

    [ObservableProperty]
    private bool _isSortByDescription;

    [ObservableProperty]
    private bool _isSortByProgress;

    [ObservableProperty]
    private bool _isSortByStatus;

    [ObservableProperty]
    private bool _isSortByDate = true;

    [ObservableProperty]
    private string _sortArrowName = "";

    [ObservableProperty]
    private string _sortArrowDescription = "";

    [ObservableProperty]
    private string _sortArrowProgress = "";

    [ObservableProperty]
    private string _sortArrowStatus = "";

    [ObservableProperty]
    private string _sortArrowDate = "▼";

    [RelayCommand]
    private void SortBy(string columnName)
    {
        var column = columnName switch
        {
            "Name" => JobSortColumn.Name,
            "Description" => JobSortColumn.Description,
            "Progress" => JobSortColumn.Progress,
            "Status" => JobSortColumn.Status,
            "Date" => JobSortColumn.Date,
            _ => JobSortColumn.Date
        };

        if (CurrentSortColumn == column)
        {
            IsSortAscending = !IsSortAscending;
        }
        else
        {
            CurrentSortColumn = column;
            IsSortAscending = true;
        }

        UpdateSortIndicators();

        ApplyFilter();
    }

    private void UpdateSortIndicators()
    {
        var arrow = IsSortAscending ? "▲" : "▼";

        IsSortByName = CurrentSortColumn == JobSortColumn.Name;
        IsSortByDescription = CurrentSortColumn == JobSortColumn.Description;
        IsSortByProgress = CurrentSortColumn == JobSortColumn.Progress;
        IsSortByStatus = CurrentSortColumn == JobSortColumn.Status;
        IsSortByDate = CurrentSortColumn == JobSortColumn.Date;

        SortArrowName = IsSortByName ? arrow : "";
        SortArrowDescription = IsSortByDescription ? arrow : "";
        SortArrowProgress = IsSortByProgress ? arrow : "";
        SortArrowStatus = IsSortByStatus ? arrow : "";
        SortArrowDate = IsSortByDate ? arrow : "";
    }

    #endregion

    #region Filter + Search + Sort

    private void ApplyFilter()
    {
        IEnumerable<JobsItemViewModel> jobs = AllJobs;

        // Filter
        if (ActiveFilter != "All")
        {
            var status = ActiveFilter switch
            {
                "Running" => JobStatus.Running,

                "Successful" => JobStatus.Success,

                "Failed" => JobStatus.Failed,

                "Paused" => JobStatus.Paused,

                _ => (JobStatus?)null
            };

            if (status.HasValue)
            {
                jobs = jobs.Where(x => x.Status == status.Value);
            }
        }

        // Search
        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            var search = SearchText.Trim();

            jobs = jobs.Where(job =>
                    FuzzyMatch(job.JobName, search) ||
                    FuzzyMatch(job.Description, search) ||
                    FuzzyMatch(job.StatusText, search) ||
                    FuzzyMatch(job.DateText, search) ||
                    FuzzyMatch(job.ProgressText, search));
        }

        // Sort
        jobs = CurrentSortColumn switch
        {
            JobSortColumn.Name => IsSortAscending
                ? jobs.OrderBy(x => x.JobName, StringComparer.OrdinalIgnoreCase)
                : jobs.OrderByDescending(x => x.JobName, StringComparer.OrdinalIgnoreCase),

            JobSortColumn.Description => IsSortAscending
                    ? jobs.OrderBy(x => x.Description, StringComparer.OrdinalIgnoreCase)
                    : jobs.OrderByDescending(x => x.Description, StringComparer.OrdinalIgnoreCase),

            JobSortColumn.Progress => IsSortAscending
                    ? jobs.OrderBy(x => x.ProgressPercentage)
                    : jobs.OrderByDescending(x => x.ProgressPercentage),

            JobSortColumn.Status => IsSortAscending
                    ? jobs.OrderBy(x => x.Status)
                    : jobs.OrderByDescending(x => x.Status),

            JobSortColumn.Date => IsSortAscending
                    ? jobs.OrderBy(x => x.CreatedAt)
                    : jobs.OrderByDescending(x => x.CreatedAt),

            _ => jobs
        };

        FilteredJobs = [.. jobs];
    }

    private static bool FuzzyMatch(string text,string search)
    {
        if (string.IsNullOrEmpty(search))
            return true;

        if (text.Contains(search, StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        var textLower = text.ToLowerInvariant();
        var searchLower = search.ToLowerInvariant();

        var textIndex = 0;

        foreach (var character in searchLower)
        {
            var found = false;

            while (textIndex < textLower.Length)
            {
                if (textLower[textIndex] == character)
                {
                    textIndex++;
                    found = true;
                    break;
                }

                textIndex++;
            }

            if (!found)
                return false;
        }

        return true;
    }

    #endregion

    #region Job Management

    /// <summary>
    ///     添加任务
    ///     当前用于测试 UI，后续可以替换成打开创建任务窗口。
    /// </summary>
    [RelayCommand]
    private void AddJob()
    {
        var now = DateTime.Now;

        var job = new JobsItemViewModel
        {
            JobName = $"新建批处理任务 #{AllJobs.Count + 1}",
            Description = "这是通过添加按钮创建的测试任务",
            TotalFiles = 100,
            CompletedFiles = 0,
            Status = JobStatus.Running,
            CreatedAt = now,
            DateText = now.ToString("yyyy-MM-dd HH:mm"),
            ElapsedMs = 0
        };

        AllJobs.Insert(0, job);

        // 添加后自动回到所有任务
        ActiveFilter = "All";

        UpdateSummaryCards();
        ApplyFilter();
    }


    /// <summary>
    ///     删除任务
    /// </summary>
    [RelayCommand]
    private void RemoveJob(JobsItemViewModel? job)
    {
        if (job is null)
            return;

        AllJobs.Remove(job);

        UpdateSummaryCards();
        ApplyFilter();
    }


    /// <summary>
    ///     清空任务
    /// </summary>
    [RelayCommand]
    private void ClearJobs()
    {
        AllJobs.Clear();

        UpdateSummaryCards();
        ApplyFilter();
    }

    #endregion
}