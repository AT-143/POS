using RestaurantPOS.Desktop.Models;

namespace RestaurantPOS.Desktop.Services;

public interface ITableOrderStore
{
    const int TableCount = 8;

    Task<TableOrderState?> GetAsync(int tableNumber, CancellationToken cancellationToken = default);

    Task SaveAsync(TableOrderState state, CancellationToken cancellationToken = default);

    Task ClearAsync(int tableNumber, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TableOrderSummary>> ListSummariesAsync(CancellationToken cancellationToken = default);
}