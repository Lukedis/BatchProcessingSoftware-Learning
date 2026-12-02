using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Media.Transformation;
using Avalonia.Threading;

namespace BatchProcessingSoftware.Controls;

public class SlideTabControl : TabControl
{
    private Border? _capsuleSlider;

    private ItemsPresenter? _itemsPresenter;

    // 更新待处理状态
    private bool _updatePending;

    // 是否已经完成首次定位
    private bool _indicatorInitialized;

    // 应用模板时
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        // 防止模板重新应用时重复订阅
        SelectionChanged -= OnTabSelectionChanged;
        Loaded -= OnLoaded;

        base.OnApplyTemplate(e);

        _capsuleSlider = e.NameScope.Find<Border>("PART_Indicator");
        _itemsPresenter = e.NameScope.Find<ItemsPresenter>("PART_ItemsPresenter");

        // 新模板重新应用后，需要重新初始化
        _indicatorInitialized = false;

        SelectionChanged += OnTabSelectionChanged;
        Loaded += OnLoaded;

        ScheduleUpdate();
    }

    private void OnLoaded(object? sender, RoutedEventArgs e) => ScheduleUpdate();
    private void OnTabSelectionChanged(object? sender, SelectionChangedEventArgs e) => ScheduleUpdate();
    
    protected override void OnSizeChanged(SizeChangedEventArgs e)
    {
        base.OnSizeChanged(e);

        ScheduleUpdate();
    }

    private void ScheduleUpdate()
    {
        if (_updatePending)
            return;

        _updatePending = true;

        Dispatcher.UIThread.Post(() =>
        {
            _updatePending = false;

            UpdateIndicatorPosition();
        }, DispatcherPriority.Loaded);
    }

    private void UpdateIndicatorPosition()
    {
        if (_capsuleSlider is null || _itemsPresenter is null || SelectedIndex < 0)
        {
            return;
        }

        var selectedTabItem = GetSelectedTabItem();

        if (selectedTabItem is null)
            return;

        var bounds = selectedTabItem.Bounds;

        // 布局尚未完成
        if (bounds.Width <= 0 || bounds.Height <= 0)
        {
            Dispatcher.UIThread.Post(UpdateIndicatorPosition,DispatcherPriority.Render);

            return;
        }

        var targetX = bounds.X;
        var targetWidth = bounds.Width;
        
        // 第一次渲染：临时移除Transition，直接设置位置与宽度，避免入场动画
        if (!_indicatorInitialized)
        {
            var transitions = _capsuleSlider.Transitions;
            
            // 仅当不为null时才操作，避免不必要赋值
            if(transitions != null)
            {
                _capsuleSlider.Transitions = null;
            }

            _capsuleSlider.Width = targetWidth;
            
            _capsuleSlider.RenderTransform = TransformOperations.Parse($"translateX({targetX}px)");

            if(transitions != null)
            {
                _capsuleSlider.Transitions = transitions;
            }

            _indicatorInitialized = true;
            
            return;
        }
        
        // 后续切换：正常播放动画
        _capsuleSlider.RenderTransform = TransformOperations.Parse($"translateX({targetX}px)");

        _capsuleSlider.Width = targetWidth;
    }

    private TabItem? GetSelectedTabItem()
    {
        // 1. XAML 中直接定义的 TabItem
        if (SelectedItem is TabItem directTab)
            return directTab;

        // 2. 根据索引获取 Container
        if (ContainerFromIndex(SelectedIndex) is TabItem tabByIndex)
        {
            return tabByIndex;
        }

        // 3. 根据数据对象获取 Container
        if (SelectedItem != null && ContainerFromItem(SelectedItem) is TabItem tabByItem)
        {
            return tabByItem;
        }

        // 4. 从 ItemsPresenter 中兜底查找
        if (_itemsPresenter?.Panel is { } panel &&
            SelectedIndex < panel.Children.Count)
        {
            return panel.Children[SelectedIndex]
                as TabItem;
        }

        return null;
    }
}