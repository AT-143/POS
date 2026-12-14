using System.Globalization;
using System.Text;
using ClosedXML.Excel;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using RestaurantPOS.Application.Abstractions;
using RestaurantPOS.Contracts.Analytics;

namespace RestaurantPOS.Infrastructure.Services.Analytics;

public sealed class AnalyticsExportService(IAnalyticsService analyticsService) : IAnalyticsExportService
{
    public async Task<AnalyticsExportResult> ExportAsync(
        AnalyticsExportRequest request,
        CancellationToken cancellationToken = default)
    {
        var report = await analyticsService.GetReportAsync(request.Query, cancellationToken).ConfigureAwait(false);
        var title = request.ReportTitle ?? $"RestaurantPOS Report {report.Range.LocalStart:yyyy-MM-dd}";

        return request.Format switch
        {
            ReportExportFormat.Csv => Csv(title, report),
            ReportExportFormat.Excel => Excel(title, report),
            ReportExportFormat.Pdf => Pdf(title, report),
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
        sb.AppendLine($"Dashboard,Refunds,{report.Dashboard.Refunds.ToString(CultureInfo.InvariantCulture)}");
        sb.AppendLine($"Financial,Collections,{report.Financial.GrossCollections.ToString(CultureInfo.InvariantCulture)}");
        sb.AppendLine($"Business,Estimated Profit,{report.Business.EstimatedProfit.ToString(CultureInfo.InvariantCulture)}");

        foreach (var product in report.Products.TopByRevenue)
        {
            sb.AppendLine($"Top Product,{product.ProductName},{product.Revenue.ToString(CultureInfo.InvariantCulture)}");
        }

        var bytes = Encoding.UTF8.GetBytes(sb.ToString());
        return new AnalyticsExportResult(SanitizeFileName(title) + ".csv", "text/csv", bytes);
    }

    private static AnalyticsExportResult Excel(string title, AnalyticsReportDto report)
    {
        using var workbook = new XLWorkbook();
        var dashboard = workbook.Worksheets.Add("Dashboard");
        dashboard.Cell(1, 1).Value = "Metric";
        dashboard.Cell(1, 2).Value = "Value";
        dashboard.Cell(2, 1).Value = "Gross sales";
        dashboard.Cell(2, 2).Value = report.Dashboard.GrossSales;
        dashboard.Cell(3, 1).Value = "Net sales";
        dashboard.Cell(3, 2).Value = report.Dashboard.NetSales;
        dashboard.Cell(4, 1).Value = "Orders";
        dashboard.Cell(4, 2).Value = report.Dashboard.TotalOrders;
        dashboard.Cell(5, 1).Value = "Tax collected";
        dashboard.Cell(5, 2).Value = report.Dashboard.TaxCollected;

        var products = workbook.Worksheets.Add("Top products");
        products.Cell(1, 1).Value = "Product";
        products.Cell(1, 2).Value = "Revenue";
        var row = 2;
        foreach (var item in report.Products.TopByRevenue)
        {
            products.Cell(row, 1).Value = item.ProductName;
            products.Cell(row, 2).Value = item.Revenue;
            row++;
        }

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return new AnalyticsExportResult(SanitizeFileName(title) + ".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", stream.ToArray());
    }

    private static AnalyticsExportResult Pdf(string title, AnalyticsReportDto report)
    {
        QuestPDF.Settings.License = LicenseType.Community;
        var bytes = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Margin(30);
                page.Header().Text(title).SemiBold().FontSize(16);
                page.Content().Column(column =>
                {
                    column.Spacing(8);
                    column.Item().Text($"Period: {report.Range.LocalStart:dd MMM yyyy} – {report.Range.LocalEnd:dd MMM yyyy} ({report.Range.TimeZoneId})");
                    column.Item().Text($"Gross sales: {report.Dashboard.GrossSales:F2}");
                    column.Item().Text($"Net sales: {report.Dashboard.NetSales:F2}");
                    column.Item().Text($"Tax collected: {report.Dashboard.TaxCollected:F2}");
                    column.Item().Text($"Collections: {report.Financial.GrossCollections:F2}");
                    column.Item().Text($"Estimated profit: {report.Business.EstimatedProfit:F2}");
                    column.Item().Text("Definitions:").SemiBold();
                    column.Item().Text(report.Dashboard.Definitions.NetSales);
                    column.Item().Text(report.Dashboard.Definitions.EstimatedProfit);
                });
                page.Footer().AlignCenter().Text(text => text.CurrentPageNumber());
            });
        }).GeneratePdf();

        return new AnalyticsExportResult(SanitizeFileName(title) + ".pdf", "application/pdf", bytes);
    }

    private static string SanitizeFileName(string name)
    {
        foreach (var invalid in Path.GetInvalidFileNameChars())
        {
            name = name.Replace(invalid, '-');
        }

        return name;
    }
}