using System.Net.Http.Headers;
using System.Net.Http.Json;
using RestaurantPOS.Contracts.Printing;

namespace RestaurantPOS.Desktop.Services;

public interface IBranchKitchenClient
{
    Task<KotSendResponse?> SendKotAsync(KotSendRequest request, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<KotTicketSummaryDto>> GetLiveTicketsAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PrinterDto>> GetPrintersAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<string>> DiscoverWindowsPrintersAsync(CancellationToken cancellationToken = default);

    Task<PrintJobDto?> TestPrintAsync(Guid printerId, CancellationToken cancellationToken = default);

    Task<PrinterDto?> SavePrinterAsync(UpsertPrinterRequest request, Guid? printerId = null, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PrintJobDto>> GetPrintJobsAsync(CancellationToken cancellationToken = default);

    Task<bool> UpdateKotStatusAsync(Guid ticketId, string status, CancellationToken cancellationToken = default);
}

public sealed class BranchKitchenClient(IHttpClientFactory httpClientFactory, IApiSession session) : IBranchKitchenClient
{
    public async Task<KotSendResponse?> SendKotAsync(KotSendRequest request, CancellationToken cancellationToken = default)
    {
        var client = CreateClient();
        var response = await client.PostAsJsonAsync("/api/v1/kot/send", request, cancellationToken).ConfigureAwait(false);
        return response.IsSuccessStatusCode
            ? await response.Content.ReadFromJsonAsync<KotSendResponse>(cancellationToken).ConfigureAwait(false)
            : null;
    }

    public async Task<IReadOnlyList<KotTicketSummaryDto>> GetLiveTicketsAsync(CancellationToken cancellationToken = default)
    {
        var client = CreateClient();
        var items = await client.GetFromJsonAsync<List<KotTicketSummaryDto>>("/api/v1/kot/live", cancellationToken)
            .ConfigureAwait(false);
        return items ?? [];
    }

    public async Task<IReadOnlyList<PrinterDto>> GetPrintersAsync(CancellationToken cancellationToken = default)
    {
        var client = CreateClient();
        var items = await client.GetFromJsonAsync<List<PrinterDto>>("/api/v1/printers", cancellationToken).ConfigureAwait(false);
        return items ?? [];
    }

    public async Task<IReadOnlyList<string>> DiscoverWindowsPrintersAsync(CancellationToken cancellationToken = default)
    {
        var client = CreateClient();
        var items = await client.GetFromJsonAsync<List<string>>("/api/v1/printers/discover/windows", cancellationToken)
            .ConfigureAwait(false);
        return items ?? [];
    }

    public async Task<PrintJobDto?> TestPrintAsync(Guid printerId, CancellationToken cancellationToken = default)
    {
        var client = CreateClient();
        var response = await client.PostAsync($"/api/v1/printers/{printerId}/test", null, cancellationToken).ConfigureAwait(false);
        return response.IsSuccessStatusCode
            ? await response.Content.ReadFromJsonAsync<PrintJobDto>(cancellationToken).ConfigureAwait(false)
            : null;
    }

    public async Task<PrinterDto?> SavePrinterAsync(UpsertPrinterRequest request, Guid? printerId = null, CancellationToken cancellationToken = default)
    {
        var client = CreateClient();
        var response = printerId is null
            ? await client.PostAsJsonAsync("/api/v1/printers", request, cancellationToken).ConfigureAwait(false)
            : await client.PutAsJsonAsync($"/api/v1/printers/{printerId}", request, cancellationToken).ConfigureAwait(false);
        return response.IsSuccessStatusCode
            ? await response.Content.ReadFromJsonAsync<PrinterDto>(cancellationToken).ConfigureAwait(false)
            : null;
    }

    public async Task<IReadOnlyList<PrintJobDto>> GetPrintJobsAsync(CancellationToken cancellationToken = default)
    {
        var client = CreateClient();
        var items = await client.GetFromJsonAsync<List<PrintJobDto>>("/api/v1/print-jobs", cancellationToken).ConfigureAwait(false);
        return items ?? [];
    }

    public async Task<bool> UpdateKotStatusAsync(Guid ticketId, string status, CancellationToken cancellationToken = default)
    {
        var client = CreateClient();
        var response = await client.PatchAsync(
                $"/api/v1/kot/tickets/{ticketId}/status?status={Uri.EscapeDataString(status)}",
                null,
                cancellationToken)
            .ConfigureAwait(false);
        return response.IsSuccessStatusCode;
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