using System;
using System.Collections.Generic;
using System.Linq;
using BatchProcessingSoftware.DataModels;
using Microsoft.EntityFrameworkCore;

namespace BatchProcessingSoftware.Services;

public class DataBaseService(ApplicationDataContext dataContext) : IDisposable
{
    #region Methods

    public void ApplyMigrations()
    {
        dataContext.Database.EnsureCreated();
    }

    public void Dispose()
    {
        dataContext.Dispose();
    }

    #endregion

    #region ActionPage

    #region PrintSettings

    public List<PrintSettingsProfileDataModel> GetPrintDefaultProfiles()
    {
        return
        [
            new PrintSettingsProfileDataModel { Type = "A0尺寸" },
            new PrintSettingsProfileDataModel { Type = "A1尺寸" },
            new PrintSettingsProfileDataModel { Type = "A2尺寸" },
            new PrintSettingsProfileDataModel { Type = "A3尺寸" },
            new PrintSettingsProfileDataModel { Type = "A4尺寸" },
            new PrintSettingsProfileDataModel { Type = "A5尺寸" },
            new PrintSettingsProfileDataModel { Type = "A6尺寸" },
            new PrintSettingsProfileDataModel { Type = "A7尺寸" },
            new PrintSettingsProfileDataModel { Type = "A8尺寸" },
            new PrintSettingsProfileDataModel { Type = "A9尺寸" },
            new PrintSettingsProfileDataModel { Type = "A10尺寸" }
        ];
    }

    public List<PrintSettingsDataModel> GetPrintSettings()
    {
        var printSettings = dataContext.PrintSettings
            .Include(x => x.Profiles)
            .ToList();

        if (printSettings.Count != 0)
            return printSettings;

        // 添加默认的数据到数据库
        dataContext.PrintSettings.Add(new PrintSettingsDataModel
        {
            JobName = "(默认)",
            Description = "所有设置使用默认",
            Copies = 1,
            Profiles = GetPrintDefaultProfiles()
        });

        // 提交到数据库
        dataContext.SaveChanges();

        // 重新从数据库获取最新数据
        return
        [
            .. dataContext.PrintSettings.Include(x => x.Profiles)
        ];
    }

    public void AddPrintSetting(PrintSettingsDataModel printSetting)
    {
        dataContext.PrintSettings.Add(printSetting);

        dataContext.SaveChanges();
    }

    public void UpdatePrintSetting(PrintSettingsDataModel printSetting)
    {
        // 判断是否可以编辑
        if (!printSetting.CanEdit)
            throw new InvalidOperationException(
                $"这些打印设置不可编辑,{printSetting.JobName}");

        // 删除旧数据，但暂时不保存
        DeletePrintSetting(printSetting.Id, true, false);

        // 添加新数据并保存
        AddPrintSetting(printSetting);
    }

    public void DeletePrintSetting(string id, bool isByPass = false, bool isSaveChanges = true)
    {
        var existingPrintSettings = dataContext.PrintSettings.Find(id);

        if (existingPrintSettings == null)
            return;

        // 判断是否可以删除
        if (!isByPass && !existingPrintSettings.CanDelete)
            throw new InvalidOperationException(
                $"这些打印设置不可删除,{existingPrintSettings.JobName}");

        dataContext.PrintSettings.Remove(existingPrintSettings);

        if (isSaveChanges)
            dataContext.SaveChanges();
    }

    #endregion

    #region PrintJobs

    /// <summary>
    ///     获取所有打印任务。
    /// </summary>
    public List<PrintJobDataModel> GetPrintJobs()
    {
        var printJobs = dataContext.PrintJobs
            .ToList();

        if (printJobs.Count != 0)
            return printJobs;

        // 确保打印设置存在
        GetPrintSettings();

        // 添加默认打印任务
        dataContext.PrintJobs.Add(new PrintJobDataModel
        {
            JobName = "仅打印图纸",
            Description = "仅打印图纸文件",
            PrintDrawingRange = "0, 5, 7-8",
            PrintDrawings = true,
            DrawingExclusionList =
                $"Some Item 1 {Environment.NewLine}" +
                $"Some Item 2 {Environment.NewLine}" +
                $"Some Item 3 {Environment.NewLine}",
            PrintSettingsId = dataContext.PrintSettings.First().Id
        });

        // 提交到数据库
        dataContext.SaveChanges();

        // 返回最新数据
        return [.. dataContext.PrintJobs];
    }

    /// <summary>
    ///     添加打印任务。
    /// </summary>
    public void AddPrintJob(PrintJobDataModel printJob)
    {
        dataContext.PrintJobs.Add(printJob);

        dataContext.SaveChanges();
    }

    /// <summary>
    ///     更新打印任务。
    /// </summary>
    public void UpdatePrintJob(PrintJobDataModel printJob)
    {
        DeletePrintJob(printJob.Id);

        AddPrintJob(printJob);
    }

    /// <summary>
    ///     删除打印任务。
    /// </summary>
    public void DeletePrintJob(string id)
    {
        var printJob = dataContext.PrintJobs.Find(id);

        if (printJob == null)
            return;

        dataContext.PrintJobs.Remove(printJob);

        dataContext.SaveChanges();
    }

    #endregion

    #region CustomProperties

    /// <summary>
    ///     获取所有打印任务。
    /// </summary>
    public List<CustomPropertiesDataModel> GetCustomProperties()
    {
        return [.. dataContext.CustomProperties];
    }

    /// <summary>
    ///     添加打印任务。
    /// </summary>
    public void AddCustomProperties(CustomPropertiesDataModel customProperties)
    {
        dataContext.CustomProperties.Add(customProperties);

        dataContext.SaveChanges();
    }

    /// <summary>
    ///     更新打印任务。
    /// </summary>
    public void UpdateCustomProperties(CustomPropertiesDataModel customProperties)
    {
        DeleteCustomProperties(customProperties.Id);

        AddCustomProperties(customProperties);
    }

    /// <summary>
    ///     删除打印任务。
    /// </summary>
    public void DeleteCustomProperties(string id)
    {
        var customProperties = dataContext.CustomProperties.Find(id);

        if (customProperties == null)
            return;

        dataContext.CustomProperties.Remove(customProperties);

        dataContext.SaveChanges();
    }

    #endregion

    #region FileInfo

    public List<FileInfoDataModel> GetFileInfos()
    {
        return [.. dataContext.FileInfos];
    }

    public void AddFileInfo(FileInfoDataModel fileInfo)
    {
        dataContext.FileInfos.Add(fileInfo);

        dataContext.SaveChanges();
    }

    public void UpdateFileInfo(FileInfoDataModel fileInfo)
    {
        DeleteFileInfo(fileInfo.Id);

        AddFileInfo(fileInfo);
    }

    public void DeleteFileInfo(string id)
    {
        var fileInfo = dataContext.FileInfos.Find(id);

        if (fileInfo == null)
            return;

        dataContext.FileInfos.Remove(fileInfo);

        dataContext.SaveChanges();
    }

    #endregion

    #region SaveModel

    public List<SaveModelDataModel> GetSaveModels()
    {
        return [.. dataContext.SaveModels];
    }

    public void AddSaveModels(SaveModelDataModel saveModel)
    {
        dataContext.SaveModels.Add(saveModel);

        dataContext.SaveChanges();
    }

    public void UpdateSaveModels(SaveModelDataModel fileInfo)
    {
        DeleteSaveModels(fileInfo.Id);

        AddSaveModels(fileInfo);
    }

    public void DeleteSaveModels(string id)
    {
        var saveModel = dataContext.SaveModels.Find(id);

        if (saveModel == null)
            return;

        dataContext.SaveModels.Remove(saveModel);

        dataContext.SaveChanges();
    }

    #endregion

    #region SaveDrawing

    public List<SaveDrawingDataModel> GetSaveDrawings()
    {
        return [.. dataContext.SaveDrawings];
    }

    public void AddSaveDrawing(SaveDrawingDataModel saveDrawing)
    {
        dataContext.SaveDrawings.Add(saveDrawing);
        dataContext.SaveChanges();
    }

    public void UpdateSaveDrawing(SaveDrawingDataModel saveDrawing)
    {
        // Remove existing
        DeleteSaveDrawing(saveDrawing.Id);

        // Add new
        AddSaveDrawing(saveDrawing);
    }

    public void DeleteSaveDrawing(string id)
    {
        // Remove existing
        var existingItem = dataContext.SaveDrawings.FirstOrDefault(f => f.Id == id);

        if (existingItem == null)
            return;

        dataContext.SaveDrawings.Remove(existingItem);
        dataContext.SaveChanges();
    }

    #endregion

    #region ImportFile

    public List<ImportFileDataModel> GetImportFiles()
    {
        return [.. dataContext.ImportFiles];
    }

    public void AddImportFile(ImportFileDataModel importFile)
    {
        dataContext.ImportFiles.Add(importFile);
        dataContext.SaveChanges();
    }

    public void UpdateImportFile(ImportFileDataModel importFile)
    {
        // Remove existing
        DeleteImportFile(importFile.Id);

        // Add new
        AddImportFile(importFile);
    }

    public void DeleteImportFile(string id)
    {
        // Remove existing
        var existingItem = dataContext.ImportFiles.FirstOrDefault(f => f.Id == id);

        if (existingItem == null)
            return;

        dataContext.ImportFiles.Remove(existingItem);
        dataContext.SaveChanges();
    }

    #endregion

    #region DrawingTemplate

    public List<DrawingTemplateDataModel> GetDrawingTemplates()
    {
        return [.. dataContext.DrawingTemplates];
    }

    public void AddDrawingTemplate(DrawingTemplateDataModel drawingTemplate)
    {
        dataContext.DrawingTemplates.Add(drawingTemplate);
        dataContext.SaveChanges();
    }

    public void UpdateDrawingTemplate(DrawingTemplateDataModel drawingTemplate)
    {
        // Remove existing
        DeleteDrawingTemplate(drawingTemplate.Id);

        // Add new
        AddDrawingTemplate(drawingTemplate);
    }

    public void DeleteDrawingTemplate(string id)
    {
        // Remove existing
        var existingItem = dataContext.DrawingTemplates.FirstOrDefault(f => f.Id == id);

        if (existingItem == null)
            return;

        dataContext.DrawingTemplates.Remove(existingItem);
        dataContext.SaveChanges();
    }

    public void AddDrawingTemplates(string[] paths)
    {
        // Ignore empty
        if (paths.Length == 0)
            return;

        // Get existing paths
        var settings = GetSettings();

        var existingPaths = settings.DrawingTemplatePaths;

        // Add if not already in the list
        foreach (var path in paths)
            if (!existingPaths.Any(f => string.Equals(f, path, StringComparison.InvariantCultureIgnoreCase)))
                existingPaths.Add(path);

        // Sort alphabetically
        settings.DrawingTemplatePaths = [.. existingPaths.Order()];

        // Save settings
        SaveSettings(settings);
    }

    public void DeleteDrawingTemplatePaths(string[] paths)
    {
        // Get settings
        var settings = GetSettings();

        // Get paths to keep
        var filteredPathsToKeep = settings.DrawingTemplatePaths.Where(p =>
            paths.All(f => !string.Equals(f, p, StringComparison.InvariantCultureIgnoreCase)));

        // Update paths
        settings.DrawingTemplatePaths = [.. filteredPathsToKeep];

        // Save
        SaveSettings(settings);
    }

    #endregion

    #region Macros

    public List<MacrosDataModel> GetMacros()
    {
        return [.. dataContext.Macros];
    }

    public void AddMacros(MacrosDataModel macros)
    {
        dataContext.Macros.Add(macros);
        dataContext.SaveChanges();
    }

    public void UpdateMacros(MacrosDataModel macros)
    {
        // Remove existing
        DeleteMacros(macros.Id);

        // Add new
        AddMacros(macros);
    }

    public void DeleteMacros(string id)
    {
        // Remove existing
        var existingItem = dataContext.Macros.FirstOrDefault(f => f.Id == id);

        if (existingItem == null)
            return;

        dataContext.Macros.Remove(existingItem);
        dataContext.SaveChanges();
    }

    #endregion

    #endregion

    #region SettingsPage

    public SettingsDataModel GetSettings()
    {
        var settings = dataContext.Settings.FirstOrDefault();

        if (settings != null)
            return settings;

        // 如果没有数据，创建默认设置
        var defaultSettings = new SettingsDataModel
        {
            SkipReadOnlyFiles = false,
            AllowDuplicateFiles = false
        };

        // 保存到数据库
        SaveSettings(defaultSettings);

        // 返回最新数据
        return defaultSettings;
    }

    public void SaveSettings(SettingsDataModel settings)
    {
        var existingSettings = dataContext.Settings
            .FirstOrDefault(x => x.Id == settings.Id);

        if (existingSettings == null)
            dataContext.Settings.Add(settings);
        else
            dataContext.Entry(existingSettings).CurrentValues.SetValues(settings);

        dataContext.SaveChanges();
    }

    #endregion

    #region ProcessPage

    public List<ProcessDataModel> GetProcesses()
    {
        return
        [
            .. dataContext.Processes
                .Include(f => f.Actions)
        ];
    }

    public void AddProcessesItem(ProcessDataModel process)
    {
        dataContext.Processes.Add(process);

        dataContext.SaveChanges();
    }

    public void DeleteProcessesItem(string id)
    {
        var existingItem = dataContext.Processes.FirstOrDefault(x => x.Id == id);

        if (existingItem == null)
            return;

        dataContext.Processes.Remove(existingItem);

        dataContext.SaveChanges();
    }

    public void UpdateProcessesItem(ProcessDataModel process)
    {
        DeleteProcessesItem(process.Id);
        AddProcessesItem(process);
    }

    #endregion
}