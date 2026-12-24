using System.Net.Http.Headers;
using System.Net.Http.Json;
using RestaurantPOS.Contracts.Dining;
using RestaurantPOS.Desktop.Models;

namespace RestaurantPOS.Desktop.Services;

public interface IBranchTableOrderClient
{
    Task<IReadOnlyList<TableOrderSummary>?> ListSummariesAsync(CancellationToken cancellationToken = default);

    Task<TableOrderState?> GetAsync(int tableNumber, CancellationToken cancellationToken = default);

    Task<bool> UpsertAsync(TableOrderState state, bool merge, CancellationToken cancellationToken = default);

    Task<bool> ClearAsync(int tableNumber, CancellationToken cancellationToken = default);
}

public sealed class BranchTableOrderClient(IHttpClientFactory httpClientFactory, IApiSession session) : IBranchTableOrderClient
{
    public async Task<IReadOnlyList<TableOrderSummary>?> ListSummariesAsync(CancellationToken cancellationToken = default)
    {
        if (!session.IsAuthenticated)
        {
            return null;
        }

        try
        {
            var client = CreateClient();
            var response = await client.GetAsync("/api/v1/dining/tables", cancellationToken).ConfigureAwait(false);
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            var items = await response.Content.ReadFromJsonAsync<List<DiningTableSummaryDto>>(cancellationToken)
                .ConfigureAwait(false);
            return items?.Select(ToSummary).ToList();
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

    public async Task<TableOrderState?> GetAsync(int tableNumber, CancellationToken cancellationToken = default)
    {
        if (!session.IsAuthenticated)
        {
            return null;
        }

        try
        {
            var client = CreateClient();
            var response = await client.GetAsync($"/api/v1/dining/tables/{tableNumber}/order", cancellationToken)
                .ConfigureAwait(false);
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return null;
            }

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            var dto = await response.Content.ReadFromJsonAsync<DiningTableOrderDto>(cancellationToken).ConfigureAwait(false);
            return dto is null ? null : ToState(dto);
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

    public async Task<bool> UpsertAsync(TableOrderState state, bool merge, CancellationToken cancellationToken = default)
    {
        if (!session.IsAuthenticated)
        {
            return false;
        }

        try
        {
            var client = CreateClient();
            var request = new UpsertDiningTableOrderRequest(
                state.Lines.Select(line => new DiningTableLineDto(
                    line.ProductId,
                    line.ProductName,
                    line.UnitPrice,
                    line.Quantity,
                    line.Notes)).ToList(),
                Merge: merge,
                DiscountAmount: state.DiscountAmount,
                IsGstEnabled: state.IsGstEnabled,
                BillNumber: state.BillNumber,
                TokenNumber: state.TokenNumber);

            var response = await client.PutAsJsonAsync(
                $"/api/v1/dining/tables/{state.TableNumber}/order",
                request,
                cancellationToken).ConfigureAwait(false);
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

    public async Task<bool> ClearAsync(int tableNumber, CancellationToken cancellationToken = default)
    {
        if (!session.IsAuthenticated)
        {
            return false;
        }

        try
        {
            var client = CreateClient();
            var response = await client.DeleteAsync($"/api/v1/dining/tables/{tableNumber}/order", cancellationToken)
                .ConfigureAwait(false);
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

    private static TableOrderSummary ToSummary(DiningTableSummaryDto dto) =>
        new()
        {
            TableNumber = dto.TableNumber,
            IsOccupied = dto.IsOccupied,
            ItemCount = dto.ItemCount,
            GrandTotal = dto.GrandTotal,
            ItemNames = dto.ItemNames.ToList(),
        };

    private static TableOrderState ToState(DiningTableOrderDto dto) =>
        new()
        {
            TableNumber = dto.TableNumber,
            BillNumber = dto.BillNumber ?? string.Empty,
            TokenNumber = dto.TokenNumber ?? string.Empty,
            DiscountAmount = dto.DiscountAmount,
            IsGstEnabled = dto.IsGstEnabled,
            Lines = dto.Lines.Select(line => new TableOrderLine
            {
                ProductId = line.ProductId,
                ProductName = line.ProductName,
                UnitPrice = line.UnitPrice,
                Quantity = line.Quantity,
                Notes = line.Notes,
            }).ToList(),
        };
}