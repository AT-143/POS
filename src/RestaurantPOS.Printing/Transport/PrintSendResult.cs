namespace RestaurantPOS.Printing.Transport;

public sealed record PrintSendResult(bool Success, string? ErrorMessage = null, string? StatusDetail = null);