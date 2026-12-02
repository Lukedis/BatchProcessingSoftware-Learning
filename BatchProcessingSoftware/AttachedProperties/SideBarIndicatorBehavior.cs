using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media.Transformation;
using Avalonia.Threading;
using Avalonia.VisualTree;
using BatchProcessingSoftware.TemplateControls;

namespace BatchProcessingSoftware.AttachedProperties;

public class SideBarIndicatorBehavior
{
    public static readonly AttachedProperty<Border?> IndicatorProperty =
        AvaloniaProperty.RegisterAttached<SideBarIndicatorBehavior, Panel, Border?>(
            "Indicator");


    private static Panel? _navigationContainer;

    private static Border? _indicator;

    private static readonly List<NavigationButton> NavigationButtons = [];

    private static NavigationButton? _selectedButton;

    private static bool _isUpdatePending;


    static SideBarIndicatorBehavior()
    {
        IndicatorProperty.Changed.AddClassHandler<Panel>(OnIndicatorChanged);
    }

    public static void SetIndicator(Panel element, Border? value)
    {
        element.SetValue(IndicatorProperty, value);
    }

    public static Border? GetIndicator(Panel element)
    {
        return element.GetValue(IndicatorProperty);
    }


    private static void OnIndicatorChanged(Panel navigationContainer, AvaloniaPropertyChangedEventArgs e)
    {
        Cleanup();

        if (e.NewValue is not Border indicator)
            return;

        _navigationContainer = navigationContainer;
        _indicator = indicator;

        navigationContainer.Loaded += OnNavigationContainerLoaded;
        navigationContainer.Unloaded += OnNavigationContainerUnloaded;
        navigationContainer.SizeChanged += OnNavigationContainerSizeChanged;

        if (navigationContainer.IsLoaded)
            Initialize();
    }


    private static void OnNavigationContainerLoaded(
        object? sender,
        RoutedEventArgs e)
    {
        Initialize();
    }


    private static void OnNavigationContainerUnloaded(
        object? sender,
        RoutedEventArgs e)
    {
        DetachNavigationButtonEvents();

        _selectedButton = null;
        _isUpdatePending = false;

        if (_indicator is not null)
            _indicator.Opacity = 0;
    }


    private static void OnNavigationContainerSizeChanged(
        object? sender,
        SizeChangedEventArgs e)
    {
        RequestUpdate();
    }


    private static void Initialize()
    {
        if (_navigationContainer is null ||
            _indicator is null)
            return;

        AttachNavigationButtonEvents();

        RequestUpdate();
    }


    private static void AttachNavigationButtonEvents()
    {
        if (_navigationContainer is null)
            return;

        DetachNavigationButtonEvents();

        NavigationButtons.AddRange(
            _navigationContainer
                .GetVisualDescendants()
                .OfType<NavigationButton>());

        foreach (var button in NavigationButtons)
        {
            button.PropertyChanged += OnNavigationButtonPropertyChanged;
            button.AttachedToVisualTree += OnNavigationButtonAttached;
            button.DetachedFromVisualTree += OnNavigationButtonDetached;
        }

        _selectedButton =
            NavigationButtons.FirstOrDefault(button => button.IsSelected);
    }


    private static void DetachNavigationButtonEvents()
    {
        foreach (var button in NavigationButtons)
        {
            button.PropertyChanged -= OnNavigationButtonPropertyChanged;
            button.AttachedToVisualTree -= OnNavigationButtonAttached;
            button.DetachedFromVisualTree -= OnNavigationButtonDetached;
        }

        NavigationButtons.Clear();
    }


    private static void OnNavigationButtonAttached(
        object? sender,
        VisualTreeAttachmentEventArgs e)
    {
        RequestUpdate();
    }


    private static void OnNavigationButtonDetached(
        object? sender,
        VisualTreeAttachmentEventArgs e)
    {
        if (sender is NavigationButton button &&
            _selectedButton == button)
            _selectedButton =
                NavigationButtons.FirstOrDefault(x => x.IsSelected);

        RequestUpdate();
    }


    private static void OnNavigationButtonPropertyChanged(
        object? sender,
        AvaloniaPropertyChangedEventArgs e)
    {
        if (sender is not NavigationButton button)
            return;

        if (e.Property == NavigationButton.IsSelectedProperty)
        {
            if (button.IsSelected)
                _selectedButton = button;
            else if (_selectedButton == button)
                _selectedButton =
                    NavigationButtons.FirstOrDefault(x => x.IsSelected);

            RequestUpdate();
        }
    }


    private static void RequestUpdate()
    {
        if (_navigationContainer is null ||
            _indicator is null ||
            _isUpdatePending)
            return;

        _isUpdatePending = true;

        Dispatcher.UIThread.Post(
            () =>
            {
                _isUpdatePending = false;
                UpdateIndicator();
            },
            DispatcherPriority.Render);
    }


    private static void UpdateIndicator()
    {
        if (_navigationContainer is null ||
            _indicator is null)
            return;

        if (!_navigationContainer.IsLoaded ||
            !_navigationContainer.IsVisible)
        {
            _indicator.Opacity = 0;
            return;
        }

        if (_selectedButton is null ||
            !_selectedButton.IsVisible)
        {
            _indicator.Opacity = 0;
            return;
        }

        var point = _selectedButton.TranslatePoint(
            new Point(),
            _navigationContainer);

        if (point is null)
        {
            _indicator.Opacity = 0;
            return;
        }

        var bounds = _selectedButton.Bounds;

        if (bounds.Width <= 0 ||
            bounds.Height <= 0)
        {
            _indicator.Opacity = 0;
            return;
        }

        // Indicator 与当前选中按钮保持完全一致的尺寸。
        _indicator.Width = bounds.Width;
        _indicator.Height = bounds.Height;

        // 移动到选中按钮所在位置。
        _indicator.RenderTransform =
            TransformOperations.Parse(
                $"translate({point.Value.X}px,{point.Value.Y}px)");

        _indicator.Opacity = 1;
    }


    private static void Cleanup()
    {
        if (_navigationContainer is not null)
        {
            _navigationContainer.Loaded -= OnNavigationContainerLoaded;
            _navigationContainer.Unloaded -= OnNavigationContainerUnloaded;
            _navigationContainer.SizeChanged -= OnNavigationContainerSizeChanged;
        }

        DetachNavigationButtonEvents();

        _navigationContainer = null;
        _indicator = null;
        _selectedButton = null;
        _isUpdatePending = false;
    }
}