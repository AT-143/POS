namespace RestaurantPOS.Contracts.Waiters;

public sealed record WaiterPairingPayload(
    int Version,
    string BranchUrl,
    string CloudUrl,
    string? VenueName);

public sealed record WaiterPresenceHeartbeatRequest(
    string DeviceKey,
    string DisplayName);

public sealed record WaiterPresenceDto(
    string DeviceKey,
    string DisplayName,
    DateTimeOffset LastSeenUtc,
    bool IsConnected);