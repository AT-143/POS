using System.Globalization;
using System.IO;
using System.Text;
using ClosedXML.Excel;
using RestaurantPOS.Contracts.Analytics;

namespace RestaurantPOS.Desktop.Services;

public interface ILocalAnalyticsExportService
{
    AnalyticsExportResult Export(AnalyticsExportRequest request, AnalyticsReportDto report);
}

public sealed class LocalAnalyticsExportService : ILocalAnalyticsExportService
{
    public AnalyticsExportResult Export(AnalyticsExportRequest request, AnalyticsReportDto report)
    {
        var title = request.ReportTitle ?? $"RestaurantPOS Report {report.Range.LocalStart:yyyy-MM-dd}";
        return request.Format switch
        {
            ReportExportFormat.Excel => Excel(title, report),
            ReportExportFormat.Pdf => Csv(title, report),
            _ => Csv(title, report),
        };
    }

    private static AnalyticsExportResult Csv(string title, AnalyticsReportDto report)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Section,Metric,Value");
        sb.AppendLine($"Dashboard,Gross Sales,{report.Dashboard.GrossSales.ToString(CultureInfo.InvariantCulture)}");
        sb.AppendLine($"Dashboard,Net Sales,{report.Dashboard.NetSales.ToString(CultureInfo.InvariantCulture)}");
        sb.AppendLine($"Dashboard,Total Orders,{report.Dashboard.TotalOrders}");
        sb.AppendLine($"Dashboard,Tax Collected,{report.Dashboard.TaxCollected.ToString(CultureInfo.InvariantCulture)}");
        sb.AppendLine($"Financial,Collections,{report.Financial.GrossCollections.ToString(CultureInfo.InvariantCulture)}");

        var bytes = Encoding.UTF8.GetBytes(sb.ToString());
        return new AnalyticsExportResult(SanitizeFileName(title) + ".csv", "text/csv", bytes);
    }

    private static AnalyticsExportResult Excel(string title, AnalyticsReportDto report)
    {
        using var workbook = new XLWorkbook();
        var sheet = workbook.Worksheets.Add("Dashboard");
        sheet.Cell(1, 1).Value = "Metric";
        sheet.Cell(1, 2).Value = "Value";
        sheet.Cell(2, 1).Value = "Gross sales";
        sheet.Cell(2, 2).Value = report.Dashboard.GrossSales;
        sheet.Cell(3, 1).Value = "Net sales";
        sheet.Cell(3, 2).Value = report.Dashboard.NetSales;
        sheet.Cell(4, 1).Value = "Orders";
        sheet.Cell(4, 2).Value = report.Dashboard.TotalOrders;
        sheet.Cell(5, 1).Value = "Tax collected";
        sheet.Cell(5, 2).Value = report.Dashboard.TaxCollected;

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return new AnalyticsExportResult(
            SanitizeFileName(title) + ".xlsx",
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            stream.ToArray());
    }

    private static string SanitizeFileName(string name)
    {
        foreach (var c in Path.GetInvalidFileNameChars())
        {
            name = name.Replace(c, '_');
        }

        return name;
    }
}