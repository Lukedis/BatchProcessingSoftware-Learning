using System;
using System.Threading.Tasks;
using Avalonia.Animation;
using Avalonia.Animation.Easings;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Styling;
using BatchProcessingSoftware.ViewModel;

namespace BatchProcessingSoftware.View;

public partial class ConfirmDialogView : UserControl
{
    public ConfirmDialogView()
    {
        InitializeComponent();
    }


    /// <summary>
    ///     控件加载完成。
    ///     将退出动画注册到 ViewModel，
    ///     当 ViewModel 调用 Close() 时会先执行退出动画，再关闭对话框。
    /// </summary>
    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);

        if (DataContext is ConfirmDialogViewModel dialogViewModel)
            dialogViewModel.ExitAnimationAsync = PlayExitAnimationAsync;
    }


    /// <summary>
    ///     控件卸载时取消动画注册，
    ///     避免 ViewModel 持有 View 的引用。
    /// </summary>
    protected override void OnUnloaded(RoutedEventArgs e)
    {
        if (DataContext is ConfirmDialogViewModel viewModel) viewModel.ExitAnimationAsync = null;

        base.OnUnloaded(e);
    }

    /// <summary>
    ///     播放退出动画
    /// </summary>
    public async Task PlayExitAnimationAsync()
    {
        if (DialogContainer is null)
            return;

        var animation = new Animation
        {
            Duration = TimeSpan.FromMilliseconds(180),
            Easing = new CubicEaseIn(),
            FillMode = FillMode.Forward
        };

        animation.Children.Add(
            new KeyFrame
            {
                Cue = new Cue(0d),
                Setters =
                {
                    new Setter(OpacityProperty, 1d),
                    new Setter(ScaleTransform.ScaleXProperty, 1d),
                    new Setter(ScaleTransform.ScaleYProperty, 1d)
                }
            });

        animation.Children.Add(
            new KeyFrame
            {
                Cue = new Cue(0.55d),
                Setters =
                {
                    new Setter(OpacityProperty, 0.45d),
                    new Setter(ScaleTransform.ScaleXProperty, 0.97d),
                    new Setter(ScaleTransform.ScaleYProperty, 0.97d)
                }
            });

        animation.Children.Add(
            new KeyFrame
            {
                Cue = new Cue(1d),
                Setters =
                {
                    new Setter(OpacityProperty, 0d),
                    new Setter(ScaleTransform.ScaleXProperty, 0.94d),
                    new Setter(ScaleTransform.ScaleYProperty, 0.94d)
                }
            });

        await animation.RunAsync(DialogContainer);
    }
}