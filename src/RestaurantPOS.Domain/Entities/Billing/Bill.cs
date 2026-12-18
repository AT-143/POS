using RestaurantPOS.Domain.Common;
using RestaurantPOS.Domain.Enums;

namespace RestaurantPOS.Domain.Entities.Billing;

public sealed class Bill : BranchScopedEntity
{
    public string BillNumber { get; set; } = string.Empty;

    /// <summary>Daily counter token (e.g. T001); not unique — <see cref="BillNumber"/> is the bill identity.</summary>
    public string? TokenNumber { get; set; }

    public bool IsFinalized { get; set; }

    public BillStatus Status { get; set; } = BillStatus.Draft;

    public DateTimeOffset? FinalizedAtUtc { get; set; }

    public decimal RefundTotal { get; set; }

    public Guid? CashierUserId { get; set; }

    public Guid? OrderId { get; set; }

    public decimal Subtotal { get; set; }

    public decimal DiscountTotal { get; set; }

    public decimal TaxTotal { get; set; }

    public decimal GrandTotal { get; set; }

    public string TaxSnapshotJson { get; set; } = "{}";

    public Guid? InvoiceTemplateId { get; set; }

    public int? InvoiceTemplateVersion { get; set; }

    public string InvoiceTemplateSnapshotJson { get; set; } = "{}";

    public ICollection<BillItem> Items { get; set; } = [];

    public ICollection<Payment> Payments { get; set; } = [];
}