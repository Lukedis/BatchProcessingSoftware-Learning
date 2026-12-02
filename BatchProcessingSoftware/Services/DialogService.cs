using System.Threading.Tasks;
using BatchProcessingSoftware.AttachedProperties;
using BatchProcessingSoftware.ViewModel;
using BatchProcessingSoftware.ViewModel.ActionsViewModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace BatchProcessingSoftware.Services;

public partial class DialogService(SoundService soundService) : ViewModelBase
{
    [ObservableProperty]
    private DialogViewModel? _currentDialog;
    
    public async Task ShowDialog(DialogViewModel dialogViewModel)
    {
        // 如果不是设计时
        if (!Avalonia.Controls.Design.IsDesignMode)
        {
            if (dialogViewModel is not PrintSettingsViewModel)
            {
                soundService.PlayConfirmSound();
            }

            CurrentDialog = dialogViewModel;

            dialogViewModel.Show();

            await dialogViewModel.WaitAsync();

            CurrentDialog = null;

            return;
        }

        // 设计时
        var designTimeDialogView = new ViewModelLocator().Build(dialogViewModel);
        // 显示UI
        if (DialogInjector.TryShow(designTimeDialogView))
        {
            dialogViewModel.Show();

            await dialogViewModel.WaitAsync();

            await dialogViewModel.Close();

            //await Task.Delay(50);

            DialogInjector.Close();
        }
    }
}