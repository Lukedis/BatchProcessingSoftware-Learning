using System;
using System.Threading.Tasks;
using Avalonia.Animation;
using Avalonia.Animation.Easings;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Styling;
using BatchProcessingSoftware.ViewModel;
using BatchProcessingSoftware.ViewModel.ActionsViewModel;

namespace BatchProcessingSoftware.View.ActionsView;

public partial class PrintSettingsView : UserControl
{
    public PrintSettingsView()
    {
        InitializeComponent();
    }
    
    /// <summary>
    /// 控件加载完成。
    /// 将退出动画注册到 ViewModel，
    /// 当 ViewModel 调用 Close() 时会先执行该动画，再关闭对话框。
    /// </summary>
    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);

        if (DataContext is PrintSettingsViewModel printSettingsViewModel)
        {
            // 加载完控件，挂载退出动画
            printSettingsViewModel.ExitAnimationAsync = PlayExitAnimationAsync;
        }
    }
    
    /// <summary>
    /// 控件卸载时取消动画注册，
    /// 避免 ViewModel 持有 View 的引用，防止内存泄漏。
    /// </summary>
    protected override void OnUnloaded(RoutedEventArgs e)
    {
        if (DataContext is ConfirmDialogViewModel viewModel)
        {
            // 卸载动画
            viewModel.ExitAnimationAsync = null;
        }

        base.OnUnloaded(e);
    }
    
    private async Task PlayExitAnimationAsync()
    {
        var animation = new Animation
        {
            Duration = TimeSpan.FromMilliseconds(220),
            FillMode = FillMode.Forward,
            Easing = new SineEaseOut(),
            Children =
            {
                new KeyFrame
                {
                    Cue = new Cue(0),
                    Setters =
                    {
                        new Setter(OpacityProperty, 1d),
                        new Setter(ScaleTransform.ScaleXProperty, 1d),
                        new Setter(ScaleTransform.ScaleYProperty, 1d),
                        new Setter(TranslateTransform.YProperty, 0d)
                    }
                },
                new KeyFrame
                {
                    Cue = new Cue(1),
                    Setters =
                    {
                        new Setter(OpacityProperty, 0d),
                        new Setter(ScaleTransform.ScaleXProperty, 0.97d),
                        new Setter(ScaleTransform.ScaleYProperty, 0.97d),
                        new Setter(TranslateTransform.YProperty, 10d)
                    }
                }
            }
        };

        await animation.RunAsync(MinBorder);
    }
}