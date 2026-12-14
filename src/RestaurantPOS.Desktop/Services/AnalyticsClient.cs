using System.Net.Http.Headers;
using System.Net.Http.Json;
using RestaurantPOS.Contracts.Analytics;

namespace RestaurantPOS.Desktop.Services;

public interface IAnalyticsClient
{
    Task<AnalyticsReportDto?> GetReportAsync(AnalyticsQueryRequest request, CancellationToken cancellationToken = default);

    Task<AnalyticsExportResult?> ExportAsync(AnalyticsExportRequest request, CancellationToken cancellationToken = default);
}

public sealed class AnalyticsClient(IHttpClientFactory httpClientFactory, IApiSession session) : IAnalyticsClient
{
    public async Task<AnalyticsReportDto?> GetReportAsync(AnalyticsQueryRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var client = CreateClient();
            var response = await client.PostAsJsonAsync("/api/v1/analytics/report", request, cancellationToken).ConfigureAwait(false);
            return response.IsSuccessStatusCode
                ? await response.Content.ReadFromJsonAsync<AnalyticsReportDto>(cancellationToken).ConfigureAwait(false)
                : null;
        }
        catch (HttpRequestException)
        {
            return null;
        }
        catch (TaskCanceledException)
        {
            return null;
        }
    }

    public async Task<AnalyticsExportResult?> ExportAsync(AnalyticsExportRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var client = CreateClient();
            var response = await client.PostAsJsonAsync("/api/v1/analytics/export", request, cancellationToken).ConfigureAwait(false);
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            var bytes = await response.Content.ReadAsByteArrayAsync(cancellationToken).ConfigureAwait(false);
            var fileName = response.Content.Headers.ContentDisposition?.FileName?.Trim('"') ?? "report.csv";
            var contentType = response.Content.Headers.ContentType?.MediaType ?? "application/octet-stream";
            return new AnalyticsExportResult(fileName, contentType, bytes);
        }
        catch (HttpRequestException)
        {
            return null;
        }
        catch (TaskCanceledException)
        {
            return null;
        }
    }

    private HttpClient CreateClient()
    {
        var client = httpClientFactory.CreateClient("BranchApi");
        if (session.IsAuthenticated)
        {
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", session.AccessToken);
        }

        return client;
    }
}