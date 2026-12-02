using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BatchProcessingSoftware.DataModels;

public class SettingsDataModel
{
    [MaxLength(1000)] public string Id { get; set; } = Guid.NewGuid().ToString("N");

    // 资源路径
    public List<string>? LocalResourcePaths { get; set; }

    // 通用设置
    public bool SkipReadOnlyFiles { get; set; }

    public bool AllowDuplicateFiles { get; set; }

    // SolidWorks
    public List<string>? SolidWorksHosts { get; set; }

    [MaxLength(1000)] public string SolidWorksHost { get; set; } = string.Empty;

    // PDM
    public List<string>? PdmVaultNames { get; set; }

    [MaxLength(1000)] public string PdmVaultName { get; set; } = string.Empty;

    // 账号
    [MaxLength(100)] public string PdmAccount { get; set; } = string.Empty;

    [MaxLength(100)] public string PdmPassword { get; set; } = string.Empty;

    public List<string> DrawingTemplatePaths { get; set; } = [];
}