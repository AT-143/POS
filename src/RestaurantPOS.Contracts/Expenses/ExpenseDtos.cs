namespace RestaurantPOS.Contracts.Expenses;

public sealed record ExpenseDto(
    Guid Id,
    string Category,
    string Description,
    decimal Amount,
    DateTimeOffset ExpenseDateUtc,
    string? Vendor);

public sealed record CreateExpenseRequest(
    Guid Id,
    string Category,
    string Description,
    decimal Amount,
    DateTimeOffset ExpenseDateUtc,
    string? Vendor);

public sealed record ExpenseListResponse(IReadOnlyList<ExpenseDto> Items);