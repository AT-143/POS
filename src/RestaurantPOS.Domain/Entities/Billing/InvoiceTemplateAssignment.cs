using RestaurantPOS.Domain.Common;
using RestaurantPOS.Domain.Enums;

namespace RestaurantPOS.Domain.Entities.Billing;

public sealed class InvoiceTemplateAssignment : BranchScopedEntity
{
    public Guid InvoiceTemplateId { get; set; }

    public OrderType? OrderType { get; set; }

    public bool IsActive { get; set; } = true;

    public InvoiceTemplate InvoiceTemplate { get; set; } = null!;
}