using RestaurantPOS.Contracts.Dining;

namespace RestaurantPOS.Application.Abstractions;

public interface IBranchTableOrderService
{
    Task<IReadOnlyList<DiningTableSummaryDto>> ListSummariesAsync(CancellationToken cancellationToken = default);

    Task<DiningTableOrderDto?> GetOrderAsync(int tableNumber, CancellationToken cancellationToken = default);

    Task<DiningTableOrderDto> UpsertOrderAsync(
        int tableNumber,
        UpsertDiningTableOrderRequest request,
        CancellationToken cancellationToken = default);

    Task<DiningTableOrderDto> AddLineAsync(
        int tableNumber,
        AddDiningTableLineRequest request,
        CancellationToken cancellationToken = default);

    Task ClearOrderAsync(int tableNumber, CancellationToken cancellationToken = default);
}