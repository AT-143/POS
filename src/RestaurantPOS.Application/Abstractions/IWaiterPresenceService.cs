using RestaurantPOS.Contracts.Waiters;

namespace RestaurantPOS.Application.Abstractions;

public interface IWaiterPresenceService
{
    Task<IReadOnlyList<WaiterPresenceDto>> ListAsync(CancellationToken cancellationToken = default);

    Task<WaiterPresenceDto> RecordHeartbeatAsync(
        WaiterPresenceHeartbeatRequest request,
        CancellationToken cancellationToken = default);
}