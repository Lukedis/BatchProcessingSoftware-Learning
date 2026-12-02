using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace BatchProcessingSoftware.ViewModel.ActionsViewModel;

public partial class SaveModelViewModel : ActionViewModel
{
    [ObservableProperty] [NotifyPropertyChangedFor(nameof(HasChanged))]
    private string _fileName = string.Empty;

    [ObservableProperty] [NotifyPropertyChangedFor(nameof(HasChanged))]
    private bool _saveAllConfigurations;

    [ObservableProperty] [NotifyPropertyChangedFor(nameof(HasChanged))]
    private string _saveLocation = string.Empty;

    public ObservableCollection<KeyValueViewModel<string, bool>> ExportFormats
    {
        get;
        set
        {
            // 判断新的值是否相等
            if (ReferenceEquals(field, value))
                return;

            // 取消订阅导出格式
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

    private void SubscribeExportFormats(ObservableCollection<KeyValueViewModel<string, bool>> exportFormats)
    {
        // 监听集合本身。
        exportFormats.CollectionChanged += ExportFormatsOnCollectionChanged;

        // 监听集合中的每一个元素。
        foreach (var format in exportFormats)
            format.PropertyChanged += ExportFormatOnPropertyChanged;
    }

    /// <summary>
    ///     停止监听 SupportedExportFormats。
    /// </summary>
    private void UnsubscribeExportFormats(ObservableCollection<KeyValueViewModel<string, bool>> exportFormats)
    {
        // 停止监听集合。
        exportFormats.CollectionChanged -= ExportFormatsOnCollectionChanged;

        // 停止监听集合中的元素。
        foreach (var format in exportFormats)
            format.PropertyChanged -= ExportFormatOnPropertyChanged;
    }

    /// <summary>
    ///     SupportedExportFormats 集合发生变化。
    /// </summary>
    private void ExportFormatsOnCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        // 移除元素。
        if (e.OldItems is not null)
            foreach (var item in e.OldItems)
                if (item is KeyValueViewModel<string, bool> exportFormat)
                    exportFormat.PropertyChanged -= ExportFormatOnPropertyChanged;

        // 新增元素。
        if (e.NewItems is not null)
            foreach (var item in e.NewItems)
                if (item is KeyValueViewModel<string, bool> format)
                    format.PropertyChanged += ExportFormatOnPropertyChanged;

        // 集合发生变化。
        OnPropertyChanged(nameof(HasChanged));
    }

    // 当集合中的元素发生变化
    private void ExportFormatOnPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        OnPropertyChanged(nameof(HasChanged));
    }
}