using System;
using System.Collections.ObjectModel;
using System.Drawing.Printing;
using BatchProcessingSoftware.ViewModel;

namespace BatchProcessingSoftware.Services;

/// <summary>
/// 打印机服务。
/// </summary>
public class PrinterService
{
    /// <summary>
    /// 默认打印机项名称。
    /// </summary>
    private const string DefaultOptionName = "(默认)";

    /// <summary>
    /// 打印机缓存。
    /// <para>
    /// 仅缓存打印机名称以及已经加载过详细信息的打印机，
    /// 避免每次打开窗口都重新遍历所有打印机。
    /// </para>
    /// </summary>
    private ObservableCollection<SystemPrinterViewModel>? _cachedPrinters;

    /// <summary>
    /// 获取所有可用打印机。
    /// <para>
    /// 第一次调用时扫描本地打印机并建立缓存，
    /// 后续直接返回缓存，提高打开窗口速度。
    /// </para>
    /// </summary>
    public ObservableCollection<SystemPrinterViewModel> GetAvailablePrinters()
    {
        return _cachedPrinters ??= LoadPrinterNames();
    }

    /// <summary>
    /// 刷新打印机缓存。
    /// <para>
    /// 当用户新增、删除或修改打印机后，
    /// 调用此方法重新扫描本地打印机。
    /// </para>
    /// </summary>
    public ObservableCollection<SystemPrinterViewModel> RefreshAvailablePrinters()
    {
        // 清空缓存
        _cachedPrinters = null;

        // 重新加载
        return GetAvailablePrinters();
    }

    /// <summary>
    /// 扫描本地打印机名称。
    /// <para>
    /// 这里只获取打印机名称，
    /// 不读取纸张大小和纸盒等耗时信息。
    /// </para>
    /// </summary>
    private ObservableCollection<SystemPrinterViewModel> LoadPrinterNames()
    {
        var printers = new ObservableCollection<SystemPrinterViewModel>();

        // 创建默认打印机项
        var defaultPrinter = new SystemPrinterViewModel
        {
            PrinterName = DefaultOptionName,

            // 默认项已经拥有纸张和纸盒，无需再次加载
            IsDetailsLoaded = true
        };

        // 添加默认纸张
        defaultPrinter.PaperSizes.Add(DefaultOptionName);

        // 添加默认纸盒
        defaultPrinter.SourceTrays.Add(DefaultOptionName);

        // 添加默认打印机
        printers.Add(defaultPrinter);

        // Windows 7 以下系统不支持获取打印机列表
        if (!OperatingSystem.IsWindowsVersionAtLeast(6, 1))
            return printers;

        // 遍历系统中的所有打印机
        foreach (string printerName in PrinterSettings.InstalledPrinters)
        {
            printers.Add(new SystemPrinterViewModel
            {
                PrinterName = printerName,

                // 尚未读取纸张和纸盒信息
                IsDetailsLoaded = false
            });
        }

        return printers;
    }

    /// <summary>
    /// 按需加载指定打印机的详细信息。
    /// <para>
    /// 首次选择某台打印机时读取：
    /// <list type="bullet">
    /// <item>纸张尺寸（PaperSizes）</item>
    /// <item>纸盒（PaperSources）</item>
    /// </list>
    /// 后续直接使用缓存，不再重复读取。
    /// </para>
    /// </summary>
    public void LoadPrinterDetails(SystemPrinterViewModel printer)
    {
        // 已经加载过则直接返回
        if (printer.IsDetailsLoaded)
            return;

        try
        {
            if (!OperatingSystem.IsWindowsVersionAtLeast(6, 1))
                return;

            // 创建打印文档对象
            using var printDocument = new PrintDocument();

            // 指定当前打印机
            printDocument.PrinterSettings.PrinterName = printer.PrinterName;

            // 清空旧数据
            printer.PaperSizes.Clear();
            printer.SourceTrays.Clear();

            // 添加默认纸张
            printer.PaperSizes.Add(DefaultOptionName);

            // 加载所有纸张尺寸
            foreach (PaperSize paperSize in printDocument.PrinterSettings.PaperSizes)
            {
                printer.PaperSizes.Add(paperSize.PaperName);
            }

            // 添加默认纸盒
            printer.SourceTrays.Add(DefaultOptionName);

            // 加载所有纸盒
            foreach (PaperSource paperSource in printDocument.PrinterSettings.PaperSources)
            {
                printer.SourceTrays.Add(paperSource.SourceName);
            }
        }
        catch
        {
            // 如果打印机驱动异常或无法访问，
            // 保证至少保留默认选项，避免界面报错。
            printer.PaperSizes.Clear();
            printer.SourceTrays.Clear();

            printer.PaperSizes.Add(DefaultOptionName);
            printer.SourceTrays.Add(DefaultOptionName);
        }

        // 标记已经加载完成
        printer.IsDetailsLoaded = true;
    }
}