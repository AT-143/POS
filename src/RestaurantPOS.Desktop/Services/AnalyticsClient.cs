using RestaurantPOS.Contracts.Analytics;

namespace RestaurantPOS.Desktop.Services;

public readonly record struct AnalyticsClientResult<T>(bool Success, T? Data, string? ErrorMessage)
{
    public static AnalyticsClientResult<T> Ok(T data) => new(true, data, null);

    public static AnalyticsClientResult<T> Fail(string message) => new(false, default, message);
}

public interface IAnalyticsClient
{
    Task<AnalyticsClientResult<AnalyticsReportDto>> GetReportAsync(
        AnalyticsQueryRequest request,
        CancellationToken cancellationToken = default);

    Task<AnalyticsClientResult<AnalyticsExportResult>> ExportAsync(
        AnalyticsExportRequest request,
        CancellationToken cancellationToken = default);
}

/// <summary>Reports from local <c>pos-local.db</c> (completed bills + expenses); cloud ingest is best-effort when online.</summary>
public sealed class AnalyticsClient(
    ILocalAnalyticsReportService localAnalytics,
    ILocalAnalyticsExportService localExport,
    ICloudBillLocalIngestService cloudIngest) : IAnalyticsClient
{
    public async Task<AnalyticsClientResult<AnalyticsReportDto>> GetReportAsync(
        AnalyticsQueryRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _ = await cloudIngest.TryIngestRecentCloudBillsAsync(cancellationToken).ConfigureAwait(false);
            var report = await localAnalytics.GetReportAsync(request, cancellationToken).ConfigureAwait(false);
            return AnalyticsClientResult<AnalyticsReportDto>.Ok(report);
        }
        catch (OperationCanceledException)
        {
            return AnalyticsClientResult<AnalyticsReportDto>.Fail("Analytics request timed out.");
        }
        catch (Exception ex)
        {
            return AnalyticsClientResult<AnalyticsReportDto>.Fail($"Local analytics error: {ex.Message}");
        }
    }

    public async Task<AnalyticsClientResult<AnalyticsExportResult>> ExportAsync(
        AnalyticsExportRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var report = await localAnalytics.GetReportAsync(request.Query, cancellationToken).ConfigureAwait(false);
            var file = localExport.Export(request, report);
            return AnalyticsClientResult<AnalyticsExportResult>.Ok(file);
        }
        catch (Exception ex)
        {
            return AnalyticsClientResult<AnalyticsExportResult>.Fail($"Export failed: {ex.Message}");
        }
    }
}