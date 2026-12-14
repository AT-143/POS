namespace RestaurantPOS.Contracts.Health;

public sealed record HealthResponse(
    string Status,
    string Service,
    string Environment,
    DateTimeOffset TimestampUtc);