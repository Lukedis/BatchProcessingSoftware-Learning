using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace BatchProcessingSoftware.ViewModel.ActionsViewModel;

/// <summary>
///     打印机设置
/// </summary>
public partial class PrintSettingsProfileViewModel : ViewModelBase
{
    [ObservableProperty] private string _drawingColor = "(默认)";

    [ObservableProperty] private ObservableCollection<string> _drawingColorOptions =
    [
        "(默认)",
        "自动",
        "灰度模式",
        "黑白模式"
    ];

    [ObservableProperty] private double _height;

    [ObservableProperty] private string _id = "-1";

    [ObservableProperty] private string _orientation = "(默认)";

    [ObservableProperty] private ObservableCollection<string> _orientationOptions =
    [
        "(默认)",
        "横向",
        "纵向"
    ];

    [ObservableProperty] private string _paperSize = "(默认)";

    [ObservableProperty] private ObservableCollection<string> _paperSizeOptions = ["(默认)"];

    [ObservableProperty] private string _printerName = "(默认)";

    [ObservableProperty] private ObservableCollection<string> _printerNameOptions = ["(默认)"];

    [ObservableProperty] private bool _scaleToFit;

    [ObservableProperty] private string _sourceTray = "(默认)";

    [ObservableProperty] private ObservableCollection<string> _sourceTrayOptions =
    [
        "(默认)"
    ];

    [ObservableProperty] private string _type = "尺寸";

    [ObservableProperty] private double _width;
}