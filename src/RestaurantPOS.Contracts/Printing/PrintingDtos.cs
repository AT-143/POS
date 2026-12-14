namespace RestaurantPOS.Contracts.Printing;

public sealed record PrinterDto(
    Guid Id,
    string Name,
    string ConnectionType,
    string Address,
    int PaperWidthMm,
    bool IsBillingPrinter,
    bool IsKitchenPrinter,
    Guid? KitchenStationId,
    bool SupportsCashDrawer,
    bool OpenCashDrawerOnReceipt,
    bool IsActive,
    string? LastStatus);

public sealed record UpsertPrinterRequest(
    string Name,
    string ConnectionType,
    string Address,
    int PaperWidthMm,
    bool IsBillingPrinter,
    bool IsKitchenPrinter,
    Guid? KitchenStationId,
    bool SupportsCashDrawer,
    bool OpenCashDrawerOnReceipt,
    bool IsActive);

public sealed record KitchenStationDto(Guid Id, string Name, string Code, Guid? DefaultPrinterId, bool IsActive);

public sealed record UpsertKitchenStationRequest(string Name, string Code, Guid? DefaultPrinterId, bool IsActive);

public sealed record CategoryPrintRouteDto(Guid CategoryId, Guid? KitchenStationId, Guid? PrinterId);

public sealed record PrintJobDto(
    Guid Id,
    Guid PrinterId,
    string JobType,
    string Status,
    int AttemptCount,
    string? LastError,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset? CompletedAtUtc,
    string IdempotencyKey);

public sealed record TestPrintRequest(Guid PrinterId);

public sealed record KotSendLineDto(
    Guid ProductId,
    Guid CategoryId,
    string ProductName,
    decimal Quantity,
    string? Notes);

public sealed record KotSendRequest(
    string IdempotencyKey,
    string BillNumber,
    string? TokenNumber,
    string OrderType,
    IReadOnlyList<KotSendLineDto> Lines);

public sealed record KotSendResponse(
    Guid OrderId,
    IReadOnlyList<KotTicketSummaryDto> Tickets,
    IReadOnlyList<Guid> PrintJobIds);

public sealed record KotTicketSummaryDto(
    Guid TicketId,
    string TicketNumber,
    string Status,
    Guid? PrinterId,
    Guid? KitchenStationId,
    bool IsIncremental,
    IReadOnlyList<KotTicketLineDto> Lines);

public sealed record KotTicketLineDto(string ItemName, decimal Quantity, bool IsCancelled, bool IsIncremental, string? Notes);

public sealed record BillReprintRequest(string BillNumber, Guid PrinterId, string IdempotencyKey);