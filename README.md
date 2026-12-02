# 学习项目｜Avalonia 批量处理软件

跟教程练手的一个桌面端项目：基于 **Avalonia 12 + .NET 10**，把 SolidWorks 的「打印 / 导出模型 /
导出图纸 / 写自定义属性 / 跑宏」编成动作，对一批文件批量执行。

> 学习用途，不追求功能完整。参考项目：<https://gitee.com/lekuKYJGH/batch-processing-software>

## 截图

| 控制台 | 任务管理 |
| :---: | :---: |
| ![控制台](docs/screenshots/01-console.png) | ![任务](docs/screenshots/02-jobs.png) |

## 技术栈

C# / .NET 10 / Avalonia 12 / CommunityToolkit.Mvvm / EF Core + SQLite / Microsoft.Extensions.DI /
Xaml.Behaviors.Avalonia

## 结构

```
BatchProcessingSoftware/        客户端（View / ViewModel / 数据模型 / 服务）
BatchProcessingSoftwareHost/    本地宿主（提供文件列表与作业执行接口）
```

包含 Host 是为了让 `BatchProcessingSoftware.sln` 能直接构建。

## 运行

```powershell
dotnet build .\BatchProcessingSoftware\BatchProcessingSoftware.sln
dotnet run --project .\BatchProcessingSoftware
```

无 SolidWorks 环境时，客户端可用内置的虚拟文件列表（`SolidWorks/VirtualSolidWorkFiles`）走通界面流程。

## 说明

代码为学习期间跟随教程的实现，版权归原作者；本仓库仅用于个人练习与记录，请勿商用。
