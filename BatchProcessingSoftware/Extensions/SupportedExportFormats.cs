namespace BatchProcessingSoftware.Extensions;

/// <summary>
/// 软件支持的导出文件格式。
/// </summary>
public static class SupportedExportFormats
{
    /// <summary>
    /// 工程图支持的导出格式。
    /// </summary>
    public static readonly string[] Drawing =
    [
        "Detached Drawing (*.slddrw)",
        "DXF (*.dxf)",
        "DWG (*.dwg)",
        "Photoshop File (*.psd)",
        "Illustrator File (*.ai)",
        "PDF (*.pdf)",
        "eDrawing (*.edrw)",
        "JPEG (*.jpg)",
        "Tif (*.tif)"
    ];

    /// <summary>
    /// 模型支持的导出格式。
    /// </summary>
    public static readonly string[] Model =
    [
        "Lib Feat Part (*.sldfp)",
        "Assembly file to Part (*.sldprt)",
        "Part Templates (*.prtdot)",
        "Assembly Templates (*.asmdot)",
        "Form Tool (*.sldftp)",
        "Parasolid (*.x_t)",
        "Parasolid Binary (*.x_b)",
        "DXF (*.dxf)",
        "DWG (*.dwg)",
        "IGES (*.igs)",
        "STEP (*.step)",
        "ACIS (*.sat)",
        "VDAFS (*.vda)",
        "VRML (*.wrl)",
        "STL (*.stl)",
        "eDrawings Part (*.eprt)",
        "eDrawings Assembly (*.easm)",
        "Adobe PDF (*.pdf)",
        "Universal 3D (*.u3d)",
        "3D XML (*.3dxml)",
        "Adobe Photoshop (*.psd)",
        "Adobe Illustrator (*.ai)",
        "Microsoft XAML (*.xaml)",
        "Catia Graphics (*.cgr)",
        "ProE Part (*.prt)",
        "ProE Assembly (*.asm)",
        "JPEG (*.jpg)",
        "HCG (*.hcg)",
        "HOOPS HSF (*.hsf)",
        "Tif (*.tif)"
    ];
}