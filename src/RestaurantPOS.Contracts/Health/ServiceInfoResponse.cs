namespace RestaurantPOS.Contracts.Health;

public sealed record ServiceInfoResponse(
    string Service,
    string Version,
    string Role,
    string Environment);