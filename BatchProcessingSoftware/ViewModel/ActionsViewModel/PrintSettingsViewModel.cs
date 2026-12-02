using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace BatchProcessingSoftware.ViewModel.ActionsViewModel;

/// <summary>
///     打印机配置文件
/// </summary>
public partial class PrintSettingsViewModel : ConfirmDialogViewModel
{
    [ObservableProperty] private bool _canDelete = true;

    [ObservableProperty] private bool _canEdit = true;

    [ObservableProperty] private int _copies;

    [ObservableProperty] private string _description = "";

    [ObservableProperty] private string _id = Guid.NewGuid().ToString("N");

    [ObservableProperty] private string _name = "";

    [ObservableProperty] private ObservableCollection<PrintSettingsProfileViewModel> _printerSettingsProfiles = [];

    public PrintSettingsViewModel()
    {
        if (Avalonia.Controls.Design.IsDesignMode)
        {
            OnDesignTimeData();
        }
    }

    private void OnDesignTimeData()
    {
        // 打印机详细信息项
        var printSettingItem = new PrintSettingsProfileViewModel
        {
            Id = "2",
            Width = 200,
            Height = 140,
            ScaleToFit = true
        };

        // 打印机详细信息列表
        PrinterSettingsProfiles =
        [
            printSettingItem,
            printSettingItem,
            printSettingItem,
            printSettingItem,
            printSettingItem,
            printSettingItem,
            printSettingItem,
            printSettingItem,
            printSettingItem
        ];
    }
}