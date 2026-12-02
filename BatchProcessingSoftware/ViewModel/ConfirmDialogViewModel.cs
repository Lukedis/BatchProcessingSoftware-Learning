using System;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BatchProcessingSoftware.ViewModel;

public partial class ConfirmDialogViewModel : DialogViewModel
{
    [ObservableProperty] private string _cancelText = "Cancel";
    [ObservableProperty] private string _confirmText = "Confirm";
    [ObservableProperty] private double _dialogHeight = double.NaN;
    [ObservableProperty] private double _dialogWidth = double.NaN;
    [ObservableProperty] private string _iconText = "\xF624;";

    /// <summary>
    ///     是否在处理中
    /// </summary>
    [ObservableProperty] private bool _isProcessing;

    [ObservableProperty] private string _message =
        "You have made modifications that have not yet been saved to disk. " +
        "If you close this window now, all of your recent edits will be permanently discarded and cannot be recovered." +
        " Please take a moment to save your work before proceeding, or confirm that you are willing to lose these changes.";

    [ObservableProperty] private string _progressText = "";
    [ObservableProperty] private string _statusText = "";
    [ObservableProperty] private string _title = "Unexpected Error Occurred!";

    /// <summary>
    ///     确认操作的回调异步逻辑。返回 true 表示成功并关闭弹窗，返回 false 表示失败保留弹窗。
    /// </summary>
    [JsonIgnore]
    public Func<ConfirmDialogViewModel, Task<bool>> OnConfirm { get; init; } = _ => Task.FromResult(true);

    // 是否确认
    public bool IsConfirmed { get; private set; }

    [RelayCommand]
    private async Task ConfirmAsync()
    {
        if (IsProcessing) return;

        IsProcessing = true;

        StatusText = "";

        try
        {
            // 执行调用的确认逻辑
            var result = await OnConfirm(this);

            if (!result) return;

            IsConfirmed = true;

            await Close();
        }
        catch (Exception ex)
        {
            // 捕获异常，防止弹窗崩溃，并在界面展示
            StatusText = ex.Message;
        }
        finally
        {
            IsProcessing = false;
        }
    }

    [RelayCommand]
    private async Task Cancel()
    {
        IsConfirmed = false;

        await Close();
    }
}