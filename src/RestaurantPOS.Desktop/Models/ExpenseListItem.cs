using System.Globalization;
using RestaurantPOS.Desktop.Persistence;

namespace RestaurantPOS.Desktop.Models;

public sealed class ExpenseListItem
{
    public Guid Id { get; init; }

    public string Category { get; init; } = string.Empty;

    public string Description { get; init; } = string.Empty;

    public decimal Amount { get; init; }

    public DateTimeOffset ExpenseDateUtc { get; init; }

    public string? Vendor { get; init; }

    public string WhenLabel { get; init; } = string.Empty;

    public static ExpenseListItem FromRecord(ExpenseRecord row) => new()
    {
        Id = row.Id,
        Category = row.Category,
        Description = row.Description,
        Amount = row.Amount,
        ExpenseDateUtc = row.ExpenseDateUtc,
        Vendor = row.Vendor,
        WhenLabel = row.ExpenseDateUtc.ToLocalTime().ToString("dd MMM yyyy, hh:mm tt", CultureInfo.GetCultureInfo("en-IN")),
    };
}