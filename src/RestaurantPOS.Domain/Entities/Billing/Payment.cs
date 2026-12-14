using RestaurantPOS.Domain.Common;
using RestaurantPOS.Domain.Enums;

namespace RestaurantPOS.Domain.Entities.Billing;

public sealed class Payment : BranchScopedEntity
{
    public Guid BillId { get; set; }

    public PaymentMethod Method { get; set; }

    public PaymentEntryType EntryType { get; set; } = PaymentEntryType.Sale;

    public decimal Amount { get; set; }

    public DateTimeOffset? RecordedAtUtc { get; set; }

    public string? Reference { get; set; }

    public Bill Bill { get; set; } = null!;
}