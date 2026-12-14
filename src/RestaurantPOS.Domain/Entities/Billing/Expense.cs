using RestaurantPOS.Domain.Common;

namespace RestaurantPOS.Domain.Entities.Billing;

public sealed class Expense : BranchScopedEntity
{
    public string Category { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public DateTimeOffset ExpenseDateUtc { get; set; }
}