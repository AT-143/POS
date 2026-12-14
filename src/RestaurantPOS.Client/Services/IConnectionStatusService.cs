namespace RestaurantPOS.Client.Services;

public interface IConnectionStatusService
{
    ConnectionIndicatorState Indicator { get; }

    int PendingSyncCount { get; }

    string StatusLabel { get; }

    event EventHandler? Changed;

    void Update(ConnectionIndicatorState indicator, int pendingSyncCount, string? detail = null);
}