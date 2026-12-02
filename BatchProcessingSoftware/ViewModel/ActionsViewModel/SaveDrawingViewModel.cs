using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace BatchProcessingSoftware.ViewModel.ActionsViewModel;

public partial class SaveDrawingViewModel : ActionViewModel
{
    [ObservableProperty] [NotifyPropertyChangedFor(nameof(HasChanged))]
    private string _fileName = string.Empty;

    [ObservableProperty] [NotifyPropertyChangedFor(nameof(HasChanged))]
    private string _saveLocation = string.Empty;

    [ObservableProperty] [NotifyPropertyChangedFor(nameof(HasChanged))]
    private string _sheetsFilter = string.Empty;

    [ObservableProperty] [NotifyPropertyChangedFor(nameof(HasChanged))]
    private bool _singleDwgDxf;

    [ObservableProperty] [NotifyPropertyChangedFor(nameof(HasChanged))]
    private bool _singleEDrawing;

    [ObservableProperty] [NotifyPropertyChangedFor(nameof(HasChanged))]
    private bool _singlePdf;

    /// <summary>
    ///     导出格式。
    ///     Key：
    ///     导出格式名称。
    ///     Value：
    ///     是否选择该格式。
    ///     集合发生变化或者集合中的元素发生变化时，
    ///     都会通知 HasChanged。
    /// </summary>
    public ObservableCollection<KeyValueViewModel<string, bool>> ExportFormats
    {
        get;
        set
        {
            if (ReferenceEquals(field, value))
                return;

            // 取消旧集合的事件监听。
            UnsubscribeExportFormats(field);

            // 设置新集合。
            field = value;

            // 监听新集合。
            SubscribeExportFormats(field);

            // 通知 SupportedExportFormats 属性发生变化。
            OnPropertyChanged();

            // 通知 HasChanged。
            OnPropertyChanged(nameof(HasChanged));
        }
    } = [];

    /// <summary>
    ///     开始监听 SupportedExportFormats。
    /// </summary>
    private void SubscribeExportFormats(ObservableCollection<KeyValueViewModel<string, bool>> formats)
    {
        // 监听集合本身。
        formats.CollectionChanged += ExportFormats_CollectionChanged;

        // 监听集合中的每一个元素。
        foreach (var item in formats)
            item.PropertyChanged += ExportFormat_PropertyChanged;
    }

    /// <summary>
    ///     停止监听 SupportedExportFormats。
    /// </summary>
    private void UnsubscribeExportFormats(ObservableCollection<KeyValueViewModel<string, bool>> formats)
    {
        // 停止监听集合。
        formats.CollectionChanged -= ExportFormats_CollectionChanged;

        // 停止监听集合中的元素。
        foreach (var item in formats)
            item.PropertyChanged -= ExportFormat_PropertyChanged;
    }

    /// <summary>
    ///     SupportedExportFormats 集合发生变化。
    /// </summary>
    private void ExportFormats_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        // 移除元素。
        if (e.OldItems is not null)
            foreach (var item in e.OldItems)
                if (item is KeyValueViewModel<string, bool> format)
                    format.PropertyChanged -= ExportFormat_PropertyChanged;

        // 新增元素。
        if (e.NewItems is not null)
            foreach (var item in e.NewItems)
                if (item is KeyValueViewModel<string, bool> format)
                    format.PropertyChanged += ExportFormat_PropertyChanged;

        // 集合发生变化。
        OnPropertyChanged(nameof(HasChanged));
    }

    /// <summary>
    ///     SupportedExportFormats 中某一个元素发生变化。
    ///     例如：
    ///     PDF:
    ///     false -> true
    ///     此时需要通知 HasChanged。
    /// </summary>
    private void ExportFormat_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        OnPropertyChanged(nameof(HasChanged));
    }
}