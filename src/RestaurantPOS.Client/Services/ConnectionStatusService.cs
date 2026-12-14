namespace RestaurantPOS.Client.Services;

public sealed class ConnectionStatusService : IConnectionStatusService
{
    public ConnectionIndicatorState Indicator { get; private set; } = ConnectionIndicatorState.BranchDisconnected;

    public int PendingSyncCount { get; private set; }

    public string StatusLabel { get; private set; } = "Checking branch server…";

    public event EventHandler? Changed;

    public void Update(ConnectionIndicatorState indicator, int pendingSyncCount, string? detail = null)
    {
        Indicator = indicator;
        PendingSyncCount = pendingSyncCount;
        StatusLabel = detail ?? indicator switch
        {
            ConnectionIndicatorState.BranchConnected => "Connected to branch server",
            ConnectionIndicatorState.BranchDisconnected => "Disconnected from branch server",
            ConnectionIndicatorState.CloudSyncPending => $"Cloud sync pending ({pendingSyncCount})",
            ConnectionIndicatorState.FullySynchronized => "Fully synchronized",
            _ => StatusLabel,
        };

        Changed?.Invoke(this, EventArgs.Empty);
    }
}