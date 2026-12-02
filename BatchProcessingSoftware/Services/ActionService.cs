using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using BatchProcessingSoftware.DataModels;
using BatchProcessingSoftware.ViewModel;

namespace BatchProcessingSoftware.Services;

public class ActionService(DataBaseFactory dataBaseFactory)
{
    public ObservableCollection<AvailableActionItemViewModel> GetAvailableAction()
    {
        // 重数据库中拉取最新的数据
        using var dataBaseService = dataBaseFactory.GetDataBaseService();

        var prints =
            ToAvailableActionList("打印任务", "\xF028", dataBaseService.GetPrintJobs());

        var customProperties =
            ToAvailableActionList("自定义属性", "\xF10B", dataBaseService.GetCustomProperties());

        var fileInfos =
            ToAvailableActionList("文件信息", "\xECF8", dataBaseService.GetFileInfos());

        var saveModels =
            ToAvailableActionList("保存模型", "\xF5F6", dataBaseService.GetSaveModels());

        var saveDrawings =
            ToAvailableActionList("保存绘制", "\xF35F", dataBaseService.GetSaveDrawings());

        var importFiles =
            ToAvailableActionList("导入文件", "\xECD8", dataBaseService.GetImportFiles());

        var drawingTemplates =
            ToAvailableActionList("绘制模板", "\xEEE9", dataBaseService.GetDrawingTemplates());

        var macros =
            ToAvailableActionList("宏操作", "\xEDC1", dataBaseService.GetMacros());

        return
        [
            .. prints
                .Concat(customProperties)
                .Concat(fileInfos)
                .Concat(saveModels)
                .Concat(saveDrawings)
                .Concat(importFiles)
                .Concat(drawingTemplates)
                .Concat(macros)
        ];

        List<AvailableActionItemViewModel> ToAvailableActionList<T>(string category, string iconPath, List<T> list)
            where T : ActionDataModel
        {
            List<AvailableActionItemViewModel> returnList =
            [
                new() { Category = category, IconPath = iconPath },

                .. list.Select(f => new AvailableActionItemViewModel
                {
                    ActionViewModel = f.ToProcessActionViewModel(),
                    Category = category
                })
            ];

            return returnList;
        }
    }
}