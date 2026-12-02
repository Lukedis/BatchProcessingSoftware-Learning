using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Platform.Storage;
using BatchProcessingSoftware.Enum;
using BatchProcessingSoftware.Extensions;
using BatchProcessingSoftware.Services;
using BatchProcessingSoftware.ViewModel.ActionsViewModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BatchProcessingSoftware.ViewModel.PageViewModels;

public partial class ActionsPageViewModel : PageViewModel
{
    #region Constructor

    public ActionsPageViewModel(
        DialogService dialogService,
        PrinterService printerService,
        DataBaseService dataBaseService,
        FileService fileService) : base(PageName.Actions)
    {
        // 把传入的服务实例赋值给私有只读字段
        _dialogService = dialogService;
        _printerService = printerService;
        _dataBaseService = dataBaseService;
        _fileService = fileService;

        InitializationList();

        // 初始化数据
        InitializeData();
    }

    #endregion

    #region Methods

    private void InitializationList()
    {
        FileInfos = new SelectableItemListViewModel<FileInfoViewModel>(
            "是否删除文件信息项？",
            _dialogService,
            () =>
            {
                var fileInfos = _dataBaseService.GetFileInfos();
                return
                [
                    .. fileInfos
                        .OrderBy(x => x.JobName)
                        .Select(x => x.ToViewModel())
                ];
            },
            () => new FileInfoViewModel
            {
                Id = Guid.NewGuid().ToString("N"),
                IsNewItem = true,
                JobName = "新的文件信息"
            },
            id => { _dataBaseService.DeleteFileInfo(id); },
            item => { _dataBaseService.AddFileInfo(item.ToDataModel()); },
            item => { _dataBaseService.UpdateFileInfo(item.ToDataModel()); });
    }

    #endregion

    [RelayCommand]
    public void RefreshActionsPage(ActionsTabName actionsPageName)
    {
        switch (actionsPageName)
        {
            case ActionsTabName.Print: FetchPrintJobs(); break;
            case ActionsTabName.CustomProperties: FetchCustomProperties(); break;
            case ActionsTabName.DrawingTemplate: FetchDrawingTemplates(); break;
            case ActionsTabName.FileInfo: FileInfos.FetchList(); break;
            case ActionsTabName.ImportFile: FetchImportFiles(); break;
            case ActionsTabName.Macros: FetchMacros(); break;
            case ActionsTabName.SaveDrawingAs: FetchSaveDrawings(); break;
            case ActionsTabName.SaveModelAs: FetchSaveModels(); break;
        }
    }

    private void InitializeData()
    {
        FetchPrintJobs();
        FetchCustomProperties();
        FileInfos.FetchList();
        FetchSaveModels();
        FetchSaveDrawings();
        FetchImportFiles();
        FetchDrawingTemplates();
        FetchMacros();
    }

    #region Private Members

    private readonly DialogService _dialogService;
    private readonly PrinterService _printerService;
    private readonly DataBaseService _dataBaseService;
    private readonly FileService _fileService;

    #endregion

    #region Properties

    #region Print

    [ObservableProperty] [NotifyPropertyChangedFor(nameof(HasPrintJobs))]
    private ObservableCollection<PrintJobViewModel> _printJobs = [];

    public bool HasPrintJobs => PrintJobs.Any();

    [ObservableProperty] private ObservableCollection<PrintSettingsViewModel> _printerSettings = [];

    [ObservableProperty] [NotifyPropertyChangedFor(nameof(SelectedPrintJob))]
    private string _selectedPrintJobId = "";

    public PrintJobViewModel? SelectedPrintJob =>
        PrintJobs.FirstOrDefault(printJob => printJob.Id == SelectedPrintJobId);

    #endregion

    #region Custom Properties

    [ObservableProperty] [NotifyPropertyChangedFor(nameof(HasCustomProperties))]
    private ObservableCollection<CustomPropertiesViewModel> _customProperties = [];

    public bool HasCustomProperties => CustomProperties.Any();

    [ObservableProperty] [NotifyPropertyChangedFor(nameof(SelectedCustomProperty))]
    private string _selectedCustomPropertyId = "";

    public CustomPropertiesViewModel? SelectedCustomProperty
        => CustomProperties.FirstOrDefault(viewModel => viewModel.Id == SelectedCustomPropertyId);

    public IReadOnlyList<CustomPropertiesRuleType> CustomPropertiesRuleTypes { get; } =
        System.Enum.GetValues<CustomPropertiesRuleType>();

    public IReadOnlyList<CustomPropertiesFileTypes> CustomPropertiesFileTypeOptions { get; } =
        System.Enum.GetValues<CustomPropertiesFileTypes>();

    #endregion

    #region File Info

    [ObservableProperty] private SelectableItemListViewModel<FileInfoViewModel> _fileInfos;

    #endregion

    #region Save Model

    [ObservableProperty] [NotifyPropertyChangedFor(nameof(HasSaveModel))]
    private ObservableCollection<SaveModelViewModel> _saveModels = [];

    public bool HasSaveModel => SaveModels.Any();

    [ObservableProperty] [NotifyPropertyChangedFor(nameof(SelectedSaveModel))]
    private string _selectedSaveModelId = "";

    public SaveModelViewModel? SelectedSaveModel =>
        SaveModels.FirstOrDefault(f => f.Id == SelectedSaveModelId);

    #endregion

    #region Save Drawing

    [ObservableProperty] [NotifyPropertyChangedFor(nameof(HasSaveDrawing))]
    private ObservableCollection<SaveDrawingViewModel> _saveDrawings = [];

    public bool HasSaveDrawing => SaveDrawings.Any();

    [ObservableProperty] [NotifyPropertyChangedFor(nameof(SelectedSaveDrawing))]
    private string _selectedSaveDrawingId = "";

    public SaveDrawingViewModel? SelectedSaveDrawing =>
        SaveDrawings.FirstOrDefault(f => f.Id == SelectedSaveDrawingId);

    #endregion

    #region Import File

    [ObservableProperty] [NotifyPropertyChangedFor(nameof(HasImportFile))]
    private ObservableCollection<ImportFileViewModel> _importFiles = [];

    public bool HasImportFile => ImportFiles.Any();

    [ObservableProperty] [NotifyPropertyChangedFor(nameof(SelectedImportFile))]
    private string _selectedImportFileId = "";

    public ImportFileViewModel? SelectedImportFile =>
        ImportFiles.FirstOrDefault(f => f.Id == SelectedImportFileId);

    #endregion

    #region Drawing Templates

    [ObservableProperty] [NotifyPropertyChangedFor(nameof(HasDrawingTemplate))]
    private ObservableCollection<DrawingTemplateViewModel> _drawingTemplates = [];

    public bool HasDrawingTemplate => DrawingTemplates.Any();

    [ObservableProperty] [NotifyPropertyChangedFor(nameof(SelectedDrawingTemplate))]
    private string _selectedDrawingTemplateId = "";

    public DrawingTemplateViewModel? SelectedDrawingTemplate =>
        DrawingTemplates.FirstOrDefault(f => f.Id == SelectedDrawingTemplateId);

    public IReadOnlyList<DrawingTemplateOperation> DrawingTemplateOperations { get; }
        = System.Enum.GetValues<DrawingTemplateOperation>();

    [ObservableProperty] private ObservableCollection<string> _selectedDrawingTemplatePaths = [];

    public ObservableCollection<string> DrawingTemplatePaths =>
        [.. _dataBaseService.GetSettings().DrawingTemplatePaths ?? []];

    #endregion

    #region Macros

    [ObservableProperty] [NotifyPropertyChangedFor(nameof(HasMacros))]
    private ObservableCollection<MacrosViewModel> _macros = [];

    public bool HasMacros => Macros.Any();

    [ObservableProperty] [NotifyPropertyChangedFor(nameof(SelectedMacros))]
    private string _selectedMacrosId = "";

    public MacrosViewModel? SelectedMacros =>
        Macros.FirstOrDefault(f => f.Id == SelectedMacrosId);

    #endregion

    #endregion

    #region Commands

    #region Print Settings

    private void FetchPrintSettings()
    {
        var printSettings = _dataBaseService.GetPrintSettings();

        PrinterSettings = printSettings.ToViewModels();
    }

    [RelayCommand]
    private async Task DeleteSelectedPrintSettingsAsync(string id)
    {
        if (PrinterSettings.All(x => x.Id != id))
            return;

        if (await DeleteSelectedPrintSettingsForUiAsync(id))
            _dataBaseService.DeletePrintSetting(id);
    }

    [RelayCommand]
    private async Task EditSelectedPrintSettingsAsync(string id)
    {
        var printSetting = PrinterSettings.FirstOrDefault(settings => settings.Id == id);

        if (printSetting is null)
            return;

        var editedPrintSettings = new PrintSettingsViewModel();

        var jsonString = printSetting.CreateSnapshot();

        editedPrintSettings.RestoreSnapshot(jsonString);

        InjectPrintDetails(editedPrintSettings);

        await _dialogService.ShowDialog(editedPrintSettings);

        if (!editedPrintSettings.IsConfirmed)
            return;

        printSetting.RestoreSnapshot(editedPrintSettings.CreateSnapshot());

        _dataBaseService.UpdatePrintSetting(editedPrintSettings.ToDataModel());
    }

    [RelayCommand]
    private async Task AddNewPrintSettingsAsync()
    {
        var newPrintSettings = new PrintSettingsViewModel
        {
            Name = "新的打印设置项...",
            PrinterSettingsProfiles =
                _dataBaseService.GetPrintDefaultProfiles().ToViewModels()
        };

        var jsonString = newPrintSettings.CreateSnapshot();

        newPrintSettings.RestoreSnapshot(jsonString);

        // 注入打印详情
        InjectPrintDetails(newPrintSettings);

        await _dialogService.ShowDialog(newPrintSettings);

        if (!newPrintSettings.IsConfirmed)
            return;

        PrinterSettings.Add(newPrintSettings);

        _dataBaseService.AddPrintSetting(newPrintSettings.ToDataModel());
    }

    private async Task<bool> DeleteSelectedPrintSettingsForUiAsync(string id, bool requiresConfirmation = true)
    {
        var selectedIndex = PrinterSettings.FindIndex(x => x.Id == id);

        if (selectedIndex == -1) return false;

        if (requiresConfirmation)
        {
            var confirmDialogViewModel = new ConfirmDialogViewModel
            {
                Title = "删除打印配置文件?",
                Message = $"你确定要删除该{PrinterSettings[selectedIndex].Name}项吗?",
                ConfirmText = "确认",
                CancelText = "取消",
                OnConfirm = async vm =>
                {
                    vm.ProgressText = "\xEEC2";

                    await Task.Delay(2000);

                    return true;
                }
            };

            await _dialogService.ShowDialog(confirmDialogViewModel);

            if (!confirmDialogViewModel.IsConfirmed)
                return false;
        }

        var deletedId = PrinterSettings[selectedIndex].Id;

        PrinterSettings.RemoveAt(selectedIndex);

        if (SelectedPrintJob?.PrinterSettingsId != deletedId)
            return true;

        if (PrinterSettings.Count == 0)
            // 没有配置了
            return true;

        var newIndex = Math.Min(selectedIndex, PrinterSettings.Count - 1);

        SelectedPrintJob.PrinterSettingsId = PrinterSettings[newIndex].Id;

        SavePrintJob();

        return true;
    }

    private void UpdatePaperSizeAndSourceTry(PrintSettingsProfileViewModel profileItem,
        ObservableCollection<SystemPrinterViewModel> systemPrinters)
    {
        var paperSize = profileItem.PaperSize;
        var sourceTray = profileItem.SourceTray;

        var selectedPrinter = systemPrinters.FirstOrDefault(printer => printer.PrinterName == profileItem.PrinterName);

        if (selectedPrinter is null)
            return;

        _printerService.LoadPrinterDetails(selectedPrinter);

        profileItem.PaperSizeOptions = selectedPrinter.PaperSizes;
        profileItem.SourceTrayOptions = selectedPrinter.SourceTrays;

        // 恢复纸张
        if (profileItem.PaperSizeOptions.Contains(paperSize))
            profileItem.PaperSize = paperSize;
        else if (profileItem.PaperSizeOptions.Count > 0) profileItem.PaperSize = profileItem.PaperSizeOptions[0];

        // 恢复纸盒
        if (profileItem.SourceTrayOptions.Contains(sourceTray))
            profileItem.SourceTray = sourceTray;
        else if (profileItem.SourceTrayOptions.Count > 0) profileItem.SourceTray = profileItem.SourceTrayOptions[0];
    }

    private void InjectPrintDetails(PrintSettingsViewModel printSettingsViewModel)
    {
        var systemPrinters = _printerService.GetAvailablePrinters();

        var allPrinterNameOptions =
            new ObservableCollection<string>(systemPrinters.Select(printer => printer.PrinterName));

        foreach (var printSettingsProfile in printSettingsViewModel.PrinterSettingsProfiles)
        {
            printSettingsProfile.PrinterNameOptions = allPrinterNameOptions;

            // 如果已有打印机，则初始化对应纸张和纸盒
            // 新建配置通常为空，不会立即读取打印驱动
            if (!string.IsNullOrWhiteSpace(printSettingsProfile.PrinterName))
                UpdatePaperSizeAndSourceTry(printSettingsProfile, systemPrinters);

            // 注册打印机切换事件
            // 先移除旧事件，避免重复注册
            printSettingsProfile.PropertyChanged -= OnPrintSettingProfilePropertyChanged;
            printSettingsProfile.PropertyChanged += OnPrintSettingProfilePropertyChanged;
        }
    }

    private void OnPrintSettingProfilePropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        // 仅处理打印机切换
        if (e.PropertyName != nameof(PrintSettingsProfileViewModel.PrinterName))
            return;

        if (sender is not PrintSettingsProfileViewModel profileItem)
            return;

        var availablePrinters = _printerService.GetAvailablePrinters();

        // 更新当前打印机对应的纸张和纸盒
        UpdatePaperSizeAndSourceTry(profileItem, availablePrinters);
    }

    #endregion

    #region Print Jobs

    [RelayCommand]
    private void FetchPrintJobs()
    {
        FetchPrintSettings();

        var printJobs = _dataBaseService.GetPrintJobs();

        PrintJobs =
        [
            .. printJobs.OrderBy(printJob => printJob.JobName).Select(printJob => printJob.ToViewModel())
        ];

        PrintJobs.CollectionChanged += (_, _) => OnPropertyChanged(nameof(HasPrintJobs));

        if (PrintJobs.Count <= 0) return;

        foreach (var printJob in PrintJobs)
            printJob.SaveSnapshot();

        SelectedPrintJobId = PrintJobs[0].Id;
    }

    [RelayCommand]
    private async Task DeleteSelectedPrintJobAsync(string id)
    {
        if (PrintJobs.All(x => x.Id != id))
            return;

        if (await DeletePrintJobFromUiAsync(id))
            _dataBaseService.DeletePrintJob(id);
    }

    [RelayCommand]
    private void AddNewPrintJob()
    {
        var printSettings = _dataBaseService.GetPrintSettings();

        var newPrintJob = new PrintJobViewModel
        {
            Id = Guid.NewGuid().ToString("N"),
            IsNewItem = true,
            JobName = "新的任务...",
            PrinterSettingsId = printSettings.FirstOrDefault()?.Id
        };

        PrintJobs.Add(newPrintJob);

        SelectedPrintJobId = newPrintJob.Id;
    }

    [RelayCommand]
    private async Task CancelPrintJobAsync()
    {
        if (SelectedPrintJob is null) return;

        if (SelectedPrintJob.IsNewItem)
            await DeletePrintJobFromUiAsync(SelectedPrintJob.Id, false);
        else
            SelectedPrintJob.RestoreSnapshot();
    }

    [RelayCommand]
    private void SavePrintJob()
    {
        if (SelectedPrintJob is null) return;

        if (SelectedPrintJob.IsNewItem)
            _dataBaseService.AddPrintJob(SelectedPrintJob.ToDataModel());
        else
            _dataBaseService.UpdatePrintJob(SelectedPrintJob.ToDataModel());

        SelectedPrintJob.IsNewItem = false;

        SelectedPrintJob.SaveSnapshot();
    }

    private async Task<bool> DeletePrintJobFromUiAsync(string id, bool requiresConfirmation = true)
    {
        var selectedIndex = PrintJobs.FindIndex(x => x.Id == id);

        if (selectedIndex == -1) return false;

        if (requiresConfirmation)
        {
            var confirmDialogViewModel = new ConfirmDialogViewModel
            {
                Title = $"删除{PrintJobs[selectedIndex].JobName}",
                Message = "你确定要删除该项吗?",
                ConfirmText = "确认",
                CancelText = "取消",
                OnConfirm = async vm =>
                {
                    vm.ProgressText = "\xEEC2";

                    await Task.Delay(2000);

                    return true;
                }
            };

            await _dialogService.ShowDialog(confirmDialogViewModel);

            if (!confirmDialogViewModel.IsConfirmed)
                return false;
        }

        PrintJobs.RemoveAt(selectedIndex);

        if (PrintJobs.Count <= 0) return true;

        var newIndex = Math.Min(selectedIndex, PrintJobs.Count - 1);

        SelectedPrintJobId = PrintJobs[newIndex].Id;

        return true;
    }

    #endregion

    #region Custom Properties

    [RelayCommand]
    private void FetchCustomProperties()
    {
        var customProperties = _dataBaseService.GetCustomProperties();

        CustomProperties =
        [
            .. customProperties.OrderBy(x => x.JobName).Select(x => x.ConvertToViewModel())
        ];

        CustomProperties.CollectionChanged += (_, _) => OnPropertyChanged(nameof(HasCustomProperties));

        if (CustomProperties.Count <= 0) return;

        SelectedCustomPropertyId = CustomProperties[0].Id;

        foreach (var customProperty in CustomProperties) customProperty.SaveSnapshot();
    }

    [RelayCommand]
    private void AddNewCustomProperty()
    {
        var newCustomProperty = new CustomPropertiesViewModel
        {
            Id = Guid.NewGuid().ToString("N"),
            IsNewItem = true,
            JobName = "新的自定义属性..."
        };

        CustomProperties.Add(newCustomProperty);

        SelectedCustomPropertyId = newCustomProperty.Id;
    }

    [RelayCommand]
    private async Task DeleteSelectedCustomPropertyAsync(string id)
    {
        if (CustomProperties.All(x => x.Id != id))
            return;

        if (await DeleteCustomPropertyFromUiAsync(id))
            _dataBaseService.DeleteCustomProperties(id);
    }

    [RelayCommand]
    private async Task CancelCustomPropertyAsync()
    {
        if (SelectedCustomProperty is null) return;

        if (SelectedCustomProperty.IsNewItem)
            await DeleteCustomPropertyFromUiAsync(SelectedCustomProperty.Id, false);
        else
            SelectedCustomProperty.RestoreSnapshot();
    }

    [RelayCommand]
    private void SaveCustomProperty()
    {
        if (SelectedCustomProperty is null) return;

        if (SelectedCustomProperty.IsNewItem)
            _dataBaseService.AddCustomProperties(SelectedCustomProperty.ConvertToDataModel());
        else
            _dataBaseService.UpdateCustomProperties(SelectedCustomProperty.ConvertToDataModel());

        SelectedCustomProperty.IsNewItem = false;

        SelectedCustomProperty.SaveSnapshot();
    }

    private async Task<bool> DeleteCustomPropertyFromUiAsync(string id, bool requiresConfirmation = true)
    {
        var selectedIndex = CustomProperties.FindIndex(x => x.Id == id);

        if (selectedIndex == -1) return false;

        if (requiresConfirmation)
        {
            var confirmDialogViewModel = new ConfirmDialogViewModel
            {
                Title = $"删除{CustomProperties[selectedIndex].JobName}",
                Message = "你确定要删除该项吗?",
                ConfirmText = "确认",
                CancelText = "取消",
                OnConfirm = async vm =>
                {
                    vm.ProgressText = "\xEEC2";

                    await Task.Delay(2000);

                    return true;
                }
            };

            await _dialogService.ShowDialog(confirmDialogViewModel);

            if (!confirmDialogViewModel.IsConfirmed)
                return false;
        }

        CustomProperties.RemoveAt(selectedIndex);

        if (selectedIndex > 0)
            selectedIndex--;

        if (CustomProperties.Count > 0)
            SelectedCustomPropertyId = CustomProperties[selectedIndex].Id;

        return true;
    }

    #endregion

    #region Save Model

    [RelayCommand]
    private void FetchSaveModels()
    {
        var saveModels = _dataBaseService.GetSaveModels();

        SaveModels =
        [
            .. saveModels
                .OrderBy(f => f.JobName)
                .Select(f => f.ToViewModel(SupportedExportFormats.Model))
        ];

        // Update SaveModelListHasItems when collection changes
        SaveModels.CollectionChanged += (_, _) => OnPropertyChanged(nameof(HasSaveModel));

        if (SaveModels.Count <= 0) return;

        // Select first item
        SelectedSaveModelId = SaveModels[0].Id;

        // Store last fetched database save states
        foreach (var saveModel in SaveModels)
            saveModel.SaveSnapshot();
    }

    [RelayCommand]
    private void AddNewSaveModel()
    {
        // Create a new item
        var newSaveModel = new SaveModelViewModel
        {
            Id = Guid.NewGuid().ToString("N"),
            IsNewItem = true,
            JobName = "新的保存模型任务",
            ExportFormats =
            [
                .. SupportedExportFormats.Model.Select(formats => new KeyValueViewModel<string, bool>(formats, false))
            ]
        };

        // Add to the print list
        SaveModels.Add(newSaveModel);

        // Select item
        SelectedSaveModelId = newSaveModel.Id;
    }

    [RelayCommand]
    private async Task DeleteSaveModelAsync(string id)
    {
        if (SaveModels.All(x => x.Id != id))
            return;

        // If user selected to remove from UI (via Confirm dialog)
        if (await DeleteSaveModelFromUIAsync(id))
            // Delete from database
            _dataBaseService.DeleteSaveModels(id);
    }

    [RelayCommand]
    private async Task CancelSaveModel()
    {
        // Ignore if nothing is selected
        if (SelectedSaveModel == null)
            return;

        // If the selected item is new, delete it
        // Otherwise, restore from save state
        if (SelectedSaveModel.IsNewItem)
            await DeleteSaveModelFromUIAsync(SelectedSaveModel.Id, false);
        else
            SelectedSaveModel.RestoreSnapshot();
    }

    [RelayCommand]
    private void SaveSaveModel()
    {
        // Ignore if no selection
        if (SelectedSaveModel == null)
            return;

        // If the selected item is new...
        if (SelectedSaveModel.IsNewItem)
            _dataBaseService.AddSaveModels(SelectedSaveModel.ToDataModel());
        else
            _dataBaseService.UpdateSaveModels(SelectedSaveModel.ToDataModel());

        // Flag new item as not new
        SelectedSaveModel.IsNewItem = false;
        SelectedSaveModel.SaveSnapshot();
    }

    // ReSharper disable once InconsistentNaming
    private async Task<bool> DeleteSaveModelFromUIAsync(string id, bool requiresConfirmation = true)
    {
        var index = SaveModels.FindIndex(x => x.Id == id);

        if (index == -1) return false;

        if (requiresConfirmation)
        {
            var confirmViewModel = new ConfirmDialogViewModel
            {
                Title = "删除保存的模型项?",
                Message = $"你确定要删除吗' {SaveModels[index].JobName}'?",
                CancelText = "取消",
                ConfirmText = "确定"
            };

            await _dialogService.ShowDialog(confirmViewModel);

            // Ignore if we clicked cancel
            if (!confirmViewModel.IsConfirmed)
                return false;
        }

        // Remove item
        SaveModels.RemoveAt(index);

        // Select the item below the deleted one
        if (index > 0) index--;

        if (SaveModels.Count > 0)
            SelectedSaveModelId = SaveModels[index].Id;

        return true;
    }

    #endregion

    #region Save Drawing

    [RelayCommand]
    private void FetchSaveDrawings()
    {
        var saveDrawings = _dataBaseService.GetSaveDrawings();

        SaveDrawings =
        [
            .. saveDrawings
                .OrderBy(f => f.JobName)
                .Select(f => f.ToViewModel(SupportedExportFormats.Drawing))
        ];

        // Update SaveModelListHasItems when collection changes
        SaveDrawings.CollectionChanged += (_, _) => OnPropertyChanged(nameof(HasSaveDrawing));

        if (SaveDrawings.Count == 0) return;

        // Select first item
        SelectedSaveDrawingId = SaveDrawings[0].Id;

        // Store last fetched database save states
        foreach (var saveDrawing in SaveDrawings)
            saveDrawing.SaveSnapshot();
    }

    [RelayCommand]
    private void AddNewSaveDrawing()
    {
        // Create a new item
        var newSaveDrawing = new SaveDrawingViewModel
        {
            Id = Guid.NewGuid().ToString("N"),
            IsNewItem = true,
            JobName = "新的保存绘制任务",
            ExportFormats =
            [
                .. SupportedExportFormats.Drawing.Select(format => new KeyValueViewModel<string, bool>(
                    format,
                    false))
            ]
        };

        // Add to the print list
        SaveDrawings.Add(newSaveDrawing);

        // Select item
        SelectedSaveDrawingId = newSaveDrawing.Id;
    }

    [RelayCommand]
    private async Task DeleteSaveDrawingAsync(string id)
    {
        if (SaveDrawings.All(x => x.Id != id))
            return;

        // If user selected to remove from UI (via Confirm dialog)
        if (await DeleteSaveDrawingFromUIAsync(id))
            // Delete from database
            _dataBaseService.DeleteSaveDrawing(id);
    }

    [RelayCommand]
    private async Task CancelSaveDrawingAsync()
    {
        // Ignore if nothing is selected
        if (SelectedSaveDrawing == null)
            return;

        // If the selected item is new, delete it
        // Otherwise, restore from save state
        if (SelectedSaveDrawing.IsNewItem)
            await DeleteSaveDrawingFromUIAsync(SelectedSaveDrawing.Id, false);
        else
            SelectedSaveDrawing.RestoreSnapshot();
    }

    [RelayCommand]
    private void SaveSaveDrawing()
    {
        // Ignore if no selection
        if (SelectedSaveDrawing == null)
            return;

        // If the selected item is new...
        if (SelectedSaveDrawing.IsNewItem)
            _dataBaseService.AddSaveDrawing(SelectedSaveDrawing.ToDataModel());
        else
            _dataBaseService.UpdateSaveDrawing(SelectedSaveDrawing.ToDataModel());

        // Flag new item as not new
        SelectedSaveDrawing.IsNewItem = false;
        SelectedSaveDrawing.SaveSnapshot();
    }

    // ReSharper disable once InconsistentNaming
    private async Task<bool> DeleteSaveDrawingFromUIAsync(string id, bool requiresConfirmation = true)
    {
        var index = SaveDrawings.FindIndex(x => x.Id == id);

        if (index == -1) return false;

        if (requiresConfirmation)
        {
            var confirmViewModel = new ConfirmDialogViewModel
            {
                Title = "删除保存模型项?",
                Message = $"你确定要删除吗' {SaveDrawings[index].JobName}'?",
                CancelText = "取消",
                ConfirmText = "确定"
            };

            await _dialogService.ShowDialog(confirmViewModel);

            // Ignore if we clicked cancel
            if (!confirmViewModel.IsConfirmed)
                return false;
        }

        // Remove item
        SaveDrawings.RemoveAt(index);

        // Select the item below the deleted one
        if (index > 0) index--;

        if (SaveDrawings.Count > 0)
            SelectedSaveDrawingId = SaveDrawings[index].Id;

        return true;
    }

    #endregion

    #region Import File

    [RelayCommand]
    private void FetchImportFiles()
    {
        var importFiles = _dataBaseService.GetImportFiles();

        ImportFiles =
        [
            .. importFiles.OrderBy(f => f.JobName).Select(f => f.ToViewModel())
        ];

        // Update SaveModelListHasItems when collection changes
        ImportFiles.CollectionChanged += (_, _) => OnPropertyChanged(nameof(HasImportFile));

        if (ImportFiles.Count <= 0) return;

        // Select first item
        SelectedImportFileId = ImportFiles[0].Id;

        // Store last fetched database save states
        foreach (var importFile in ImportFiles)
            importFile.SaveSnapshot();
    }

    [RelayCommand]
    private void AddNewImportFile()
    {
        // Create a new item
        var newImportFile = new ImportFileViewModel
        {
            Id = Guid.NewGuid().ToString("N"),
            IsNewItem = true,
            JobName = "新的导入文件操作"
        };

        // Add to the print list
        ImportFiles.Add(newImportFile);

        // Select item
        SelectedImportFileId = newImportFile.Id;
    }

    [RelayCommand]
    private async Task DeleteImportFileAsync(string id)
    {
        if (ImportFiles.All(x => x.Id != id))
            return;

        // If user selected to remove from UI (via Confirm dialog)
        if (await DeleteImportFileFromUIAsync(id))
            // Delete from database
            _dataBaseService.DeleteImportFile(id);
    }

    [RelayCommand]
    private async Task CancelImportFileAsync()
    {
        // Ignore if nothing is selected
        if (SelectedImportFile == null)
            return;

        // If the selected item is new, delete it
        // Otherwise, restore from save state
        if (SelectedImportFile.IsNewItem)
            await DeleteImportFileFromUIAsync(SelectedImportFile.Id, false);
        else
            SelectedImportFile.RestoreSnapshot();
    }

    [RelayCommand]
    private void SaveImportFile()
    {
        // Ignore if no selection
        if (SelectedImportFile == null)
            return;

        // If the selected item is new...
        if (SelectedImportFile.IsNewItem)
            _dataBaseService.AddImportFile(SelectedImportFile.ToDataModel());
        else
            _dataBaseService.UpdateImportFile(SelectedImportFile.ToDataModel());

        // Flag new item as not new
        SelectedImportFile.IsNewItem = false;
        SelectedImportFile.SaveSnapshot();
    }

    // ReSharper disable once InconsistentNaming
    private async Task<bool> DeleteImportFileFromUIAsync(string id, bool requiresConfirmation = true)
    {
        var index = ImportFiles.FindIndex(x => x.Id == id);

        if (index == -1) return false;

        if (requiresConfirmation)
        {
            var confirmViewModel = new ConfirmDialogViewModel
            {
                Title = "删除已保存模型项?",
                Message = $"您确定要删除吗' {ImportFiles[index].JobName}'?",
                CancelText = "取消",
                ConfirmText = "确定"
            };

            await _dialogService.ShowDialog(confirmViewModel);

            // Ignore if we clicked cancel
            if (!confirmViewModel.IsConfirmed)
                return false;
        }

        // Remove item
        ImportFiles.RemoveAt(index);

        // Select the item below the deleted one
        if (index > 0) index--;

        if (ImportFiles.Count > 0)
            SelectedImportFileId = ImportFiles[index].Id;

        return true;
    }

    #endregion

    #region Drawing Template

    [RelayCommand]
    private void FetchDrawingTemplates()
    {
        var drawingTemplates = _dataBaseService.GetDrawingTemplates();

        DrawingTemplates =
        [
            .. drawingTemplates
                .OrderBy(f => f.JobName)
                .Select(f => f.ToViewModel())
        ];

        // Update SaveModelListHasItems when collection changes
        DrawingTemplates.CollectionChanged += (_, _) => OnPropertyChanged(nameof(HasDrawingTemplate));

        if (DrawingTemplates.Count <= 0) return;

        // Select first item
        SelectedDrawingTemplateId = DrawingTemplates[0].Id;

        // Store last fetched database save states
        foreach (var drawingTemplate in DrawingTemplates)
            drawingTemplate.SaveSnapshot();
    }

    [RelayCommand]
    private void AddNewDrawingTemplate()
    {
        // Create a new item
        var newDrawingTemplate = new DrawingTemplateViewModel
        {
            Id = Guid.NewGuid().ToString("N"),
            IsNewItem = true,
            JobName = "新的绘制任务"
        };

        // Add to the print list
        DrawingTemplates.Add(newDrawingTemplate);

        // Select item
        SelectedDrawingTemplateId = newDrawingTemplate.Id;
    }

    [RelayCommand]
    private async Task DeleteDrawingTemplateAsync(string id)
    {
        if (DrawingTemplates.All(x => x.Id != id))
            return;

        // If user selected to remove from UI (via Confirm dialog)
        if (await DeleteDrawingTemplateFromUIAsync(id))
            // Delete from database
            _dataBaseService.DeleteDrawingTemplate(id);
    }

    [RelayCommand]
    private async Task CancelDrawingTemplateAsync()
    {
        if (SelectedDrawingTemplate == null)
            return;

        if (SelectedDrawingTemplate.IsNewItem)
            await DeleteDrawingTemplateFromUIAsync(SelectedDrawingTemplate.Id, false);
        else
            SelectedDrawingTemplate.RestoreSnapshot();
    }

    [RelayCommand]
    private void SaveDrawingTemplate()
    {
        // Ignore if no selection
        if (SelectedDrawingTemplate == null)
            return;

        // If the selected item is new...
        if (SelectedDrawingTemplate.IsNewItem)
            _dataBaseService.AddDrawingTemplate(SelectedDrawingTemplate.ToDataModel());
        else
            _dataBaseService.UpdateDrawingTemplate(SelectedDrawingTemplate.ToDataModel());

        // Flag new item as not new
        SelectedDrawingTemplate.IsNewItem = false;
        SelectedDrawingTemplate.SaveSnapshot();
    }

    // ReSharper disable once InconsistentNaming
    private async Task<bool> DeleteDrawingTemplateFromUIAsync(string id, bool requiresConfirmation = true)
    {
        var index = DrawingTemplates.FindIndex(x => x.Id == id);

        if (index == -1) return false;

        if (requiresConfirmation)
        {
            var confirmViewModel = new ConfirmDialogViewModel
            {
                Title = "删除保存的模型项?",
                Message = $"你确定要删除吗' {DrawingTemplates[index].JobName}'?",
                CancelText = "取消",
                ConfirmText = "确定"
            };

            await _dialogService.ShowDialog(confirmViewModel);

            // Ignore if we clicked cancel
            if (!confirmViewModel.IsConfirmed)
                return false;
        }

        // Remove item
        DrawingTemplates.RemoveAt(index);

        // Select the item below the deleted one
        if (index > 0) index--;

        if (DrawingTemplates.Count > 0)
            SelectedDrawingTemplateId = DrawingTemplates[index].Id;

        return true;
    }

    [RelayCommand]
    private async Task AddDrawingTemplatePathsAsync()
    {
        var paths = await _fileService.FilePicker(
            "请选择绘制模板",
            true,
            [new FilePickerFileType("绘制模板") { Patterns = ["*.slddrt"] }]);

        _dataBaseService.AddDrawingTemplates(paths);

        RaiseOnPropertyChanged(nameof(DrawingTemplatePaths));
    }

    [RelayCommand]
    private void DeleteSelectedDrawingTemplatePaths()
    {
        if (SelectedDrawingTemplatePaths.Count == 0)
            return;

        _dataBaseService.DeleteDrawingTemplatePaths([.. SelectedDrawingTemplatePaths]);

        RaiseOnPropertyChanged(nameof(DrawingTemplatePaths));
    }

    #endregion

    #region Macros

    [RelayCommand]
    private void FetchMacros()
    {
        var macros = _dataBaseService.GetMacros();

        Macros =
        [
            .. macros
                .OrderBy(f => f.JobName)
                .Select(f => f.ToViewModel())
        ];

        // Update SaveModelListHasItems when collection changes
        Macros.CollectionChanged += (_, _) => OnPropertyChanged(nameof(HasMacros));

        if (Macros.Count <= 0) return;

        // Select first item
        SelectedMacrosId = Macros[0].Id;

        // Store last fetched database save states
        foreach (var macrosViewModel in Macros)
            macrosViewModel.SaveSnapshot();
    }

    [RelayCommand]
    private void AddNewMacros()
    {
        // Create a new item
        var newMacros = new MacrosViewModel
        {
            Id = Guid.NewGuid().ToString("N"),
            IsNewItem = true,
            JobName = "新的宏操作任务"
        };

        // Add to the print list
        Macros.Add(newMacros);

        // Select item
        SelectedMacrosId = newMacros.Id;
    }

    [RelayCommand]
    private async Task DeleteMacrosAsync(string id)
    {
        if (Macros.Count(x => x.Id == id) != 1)
            // TODO: Throw/Warn?
            return;

        // If user selected to remove from UI (via Confirm dialog)
        if (await DeleteMacrosFromUIAsync(id))
            // Delete from database
            _dataBaseService.DeleteMacros(id);
    }

    [RelayCommand]
    private async Task CancelMacrosAsync()
    {
        // Ignore if nothing is selected
        if (SelectedMacros == null)
            return;

        // If the selected item is new, delete it
        // Otherwise, restore from save state
        if (SelectedMacros.IsNewItem)
            await DeleteMacrosFromUIAsync(SelectedMacros.Id, false);
        else
            SelectedMacros.RestoreSnapshot();
    }

    [RelayCommand]
    private void SaveMacros()
    {
        // Ignore if no selection
        if (SelectedMacros == null)
            return;

        // If the selected item is new...
        if (SelectedMacros.IsNewItem)
            _dataBaseService.AddMacros(SelectedMacros.ToDataModel());
        else
            _dataBaseService.UpdateMacros(SelectedMacros.ToDataModel());

        // Flag new item as not new
        SelectedMacros.IsNewItem = false;
        SelectedMacros.SaveSnapshot();
    }

    // ReSharper disable once InconsistentNaming
    private async Task<bool> DeleteMacrosFromUIAsync(string id, bool requiresConfirmation = true)
    {
        var index = Macros.FindIndex(x => x.Id == id);

        if (index == -1) return false;

        if (requiresConfirmation)
        {
            var confirmViewModel = new ConfirmDialogViewModel
            {
                Title = "删除保存的模型项?",
                Message = $"你确定要删除吗' {Macros[index].JobName}'?",
                CancelText = "取消",
                ConfirmText = "确定"
            };

            await _dialogService.ShowDialog(confirmViewModel);

            // Ignore if we clicked cancel
            if (!confirmViewModel.IsConfirmed)
                return false;
        }

        // Remove item
        Macros.RemoveAt(index);

        // Select the item below the deleted one
        if (index > 0) index--;

        if (Macros.Count > 0)
            SelectedMacrosId = Macros[index].Id;

        return true;
    }

    #endregion

    #endregion
}