using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;

namespace BatchProcessingSoftware.ViewModel;

public partial class DialogViewModel : ViewModelBase
{
    private TaskCompletionSource _closeTask = new();

    [ObservableProperty] private bool _isOpenDialog;

    public Func<Task>? ExitAnimationAsync { get; set; }

    public void Show()
    {
        _closeTask = new TaskCompletionSource();

        IsOpenDialog = true;
    }

    public Task WaitAsync()
    {
        return _closeTask.Task;
    }

    public async Task Close()
    {
        // 防止重复关闭
        if (!IsOpenDialog)
            return;

        // 先执行退出动画
        if (ExitAnimationAsync is not null)
        {
            await ExitAnimationAsync();
        }

        // 再改变显示状态
        IsOpenDialog = false;

        // 通知 DialogService
        _closeTask.TrySetResult();
    }
}