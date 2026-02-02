namespace MyUtilityLibrary;

/// <summary>
/// 示例：Excel 处理工具类
/// </summary>
public class ExcelHelper
{
    /// <summary>
    /// 读取 Excel 文件并转换为对象列表
    /// </summary>
    /// <typeparam name="T">目标类型</typeparam>
    /// <param name="filePath">Excel 文件路径</param>
    /// <param name="sheetName">工作表名称（可选）</param>
    /// <returns>对象列表</returns>
    public static List<T> ReadExcel<T>(string filePath, string? sheetName = null) where T : new()
    {
        // TODO: 实现 Excel 读取逻辑
        // 使用 EPPlus 或 NPOI 等库
        throw new NotImplementedException("Excel reading logic to be implemented");
    }

    /// <summary>
    /// 将对象列表写入 Excel 文件
    /// </summary>
    /// <typeparam name="T">对象类型</typeparam>
    /// <param name="data">数据列表</param>
    /// <param name="filePath">输出文件路径</param>
    /// <param name="sheetName">工作表名称</param>
    public static void WriteExcel<T>(IEnumerable<T> data, string filePath, string sheetName = "Sheet1")
    {
        // TODO: 实现 Excel 写入逻辑
        throw new NotImplementedException("Excel writing logic to be implemented");
    }
}

/// <summary>
/// 示例：PDF 处理工具类
/// </summary>
public class PdfHelper
{
    /// <summary>
    /// 生成 PDF 报表
    /// </summary>
    /// <param name="data">报表数据</param>
    /// <param name="templatePath">模板文件路径</param>
    /// <param name="outputPath">输出文件路径</param>
    public static void GenerateReport(object data, string templatePath, string outputPath)
    {
        // TODO: 实现 PDF 生成逻辑
        // 使用 iTextSharp 或 QuestPDF 等库
        throw new NotImplementedException("PDF generation logic to be implemented");
    }
}

/// <summary>
/// 示例：字符串扩展方法
/// </summary>
public static class StringExtensions
{
    /// <summary>
    /// 判断字符串是否为空或仅包含空白字符
    /// </summary>
    public static bool IsNullOrWhiteSpace(this string? value)
    {
        return string.IsNullOrWhiteSpace(value);
    }

    /// <summary>
    /// 将字符串转换为标题格式（首字母大写）
    /// </summary>
    public static string ToTitleCase(this string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return value;

        return char.ToUpper(value[0]) + (value.Length > 1 ? value[1..].ToLower() : "");
    }
}
