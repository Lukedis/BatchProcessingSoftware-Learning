using System;
using BatchProcessingSoftware.Enum;
using CommunityToolkit.Mvvm.ComponentModel;

namespace BatchProcessingSoftware.ViewModel;

public partial class JobsItemViewModel : ViewModelBase
{
    /// <summary>
    ///     已完成文件数
    /// </summary>
    [ObservableProperty] private int _completedFiles;

    /// <summary>
    ///     UI 显示的时间文本
    /// </summary>
    [ObservableProperty] private string _dateText = "";

    /// <summary>
    ///     作业描述
    /// </summary>
    [ObservableProperty] private string _description = "";

    /// <summary>
    ///     已运行时间
    /// </summary>
    [ObservableProperty] private long _elapsedMs;

    /// <summary>
    ///     作业名称
    /// </summary>
    [ObservableProperty] private string _jobName = "";

    /// <summary>
    ///     当前状态
    /// </summary>
    [ObservableProperty] private JobStatus _status;

    /// <summary>
    ///     文件总数
    /// </summary>
    [ObservableProperty] private int _totalFiles;

    /// <summary>
    ///     创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    /// <summary>
    ///     完成时间
    /// </summary>
    public DateTime? CompletedAt { get; set; }


    /// <summary>
    ///     状态文本
    /// </summary>
    public string StatusText => Status switch
    {
        JobStatus.Running => "Running",
        JobStatus.Failed => "Failed",
        JobStatus.Paused => "Paused",
        JobStatus.Success => "Success",
        _ => "Unknown"
    };


    /// <summary>
    ///     已运行时间文本
    /// </summary>
    public string ElapsedText
    {
        get
        {
            var time = TimeSpan.FromMilliseconds(ElapsedMs);

            if (time.TotalHours >= 1)
                return $"{(int)time.TotalHours}h " +
                       $"{time.Minutes}m " +
                       $"{time.Seconds}s";

            if (time.TotalMinutes >= 1)
                return $"{time.Minutes}m " +
                       $"{time.Seconds}s";

            return $"{time.TotalSeconds:0.0}s";
        }
    }


    /// <summary>
    ///     百分比进度
    /// </summary>
    public double ProgressPercentage =>
        TotalFiles > 0
            ? (double)CompletedFiles / TotalFiles * 100
            : 0;


    /// <summary>
    ///     0~1 进度
    /// </summary>
    public double ProgressFraction =>
        TotalFiles > 0
            ? (double)CompletedFiles / TotalFiles
            : 0;


    /// <summary>
    ///     进度文本
    /// </summary>
    public string ProgressText =>
        $"{CompletedFiles} / {TotalFiles} files · {ProgressPercentage:0}%";


    partial void OnElapsedMsChanged(long value)
    {
        OnPropertyChanged(nameof(ElapsedText));
    }


    partial void OnCompletedFilesChanged(int value)
    {
        OnPropertyChanged(nameof(ProgressPercentage));
        OnPropertyChanged(nameof(ProgressFraction));
        OnPropertyChanged(nameof(ProgressText));
    }


    partial void OnTotalFilesChanged(int value)
    {
        OnPropertyChanged(nameof(ProgressPercentage));
        OnPropertyChanged(nameof(ProgressFraction));
        OnPropertyChanged(nameof(ProgressText));
    }


    partial void OnStatusChanged(JobStatus value)
    {
        OnPropertyChanged(nameof(StatusText));
    }
}