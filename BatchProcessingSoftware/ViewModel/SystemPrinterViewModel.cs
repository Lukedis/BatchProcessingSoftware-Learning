using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace BatchProcessingSoftware.ViewModel;

/// <summary>
/// 打印机详情视图模型，从本地打印机返回的数据
/// </summary>
public partial class SystemPrinterViewModel : ViewModelBase
{
    [ObservableProperty] private string _id = string.Empty;

    [ObservableProperty] private string _printerName = string.Empty;

    [ObservableProperty] private ObservableCollection<string> _paperSizes = [];

    [ObservableProperty] private ObservableCollection<string> _sourceTrays = [];

    /// <summary>
    /// 是否已经加载详细信息
    /// </summary>
    [ObservableProperty]
    private bool _isDetailsLoaded ;
}