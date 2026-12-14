using RestaurantPOS.Contracts.Analytics;

namespace RestaurantPOS.Application.Abstractions;

public interface IAnalyticsService
{
    Task<AnalyticsReportDto> GetReportAsync(AnalyticsQueryRequest request, CancellationToken cancellationToken = default);
}

public interface IAnalyticsExportService
{
    Task<AnalyticsExportResult> ExportAsync(AnalyticsExportRequest request, CancellationToken cancellationToken = default);
}