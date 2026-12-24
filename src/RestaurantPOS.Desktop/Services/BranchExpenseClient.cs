using System.Net.Http.Headers;
using System.Net.Http.Json;
using RestaurantPOS.Contracts.Expenses;
using RestaurantPOS.Desktop.Persistence;

namespace RestaurantPOS.Desktop.Services;

public interface IBranchExpenseClient
{
    Task<bool> PushAsync(ExpenseRecord record, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}

public sealed class BranchExpenseClient(IHttpClientFactory httpClientFactory, IApiSession session) : IBranchExpenseClient
{
    public async Task<bool> PushAsync(ExpenseRecord record, CancellationToken cancellationToken = default)
    {
        if (!session.IsAuthenticated)
        {
            return false;
        }

        try
        {
            var client = CreateClient();
            var request = new CreateExpenseRequest(
                record.Id,
                record.Category,
                record.Description,
                record.Amount,
                record.ExpenseDateUtc,
                record.Vendor);
            var response = await client.PostAsJsonAsync("/api/v1/expenses", request, cancellationToken).ConfigureAwait(false);
            return response.IsSuccessStatusCode;
        }
        catch (HttpRequestException)
        {
            return false;
        }
        catch (TaskCanceledException)
        {
            return false;
        }
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        if (!session.IsAuthenticated)
        {
            return false;
        }

        try
        {
            var client = CreateClient();
            var response = await client.DeleteAsync($"/api/v1/expenses/{id}", cancellationToken).ConfigureAwait(false);
            return response.IsSuccessStatusCode;
        }
        catch (HttpRequestException)
        {
            return false;
        }
        catch (TaskCanceledException)
        {
            return false;
        }
    }

    private HttpClient CreateClient()
    {
        var client = httpClientFactory.CreateClient("BranchApi");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", session.AccessToken);
        return client;
    }
}