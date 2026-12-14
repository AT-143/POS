using RestaurantPOS.Domain.Common;

namespace RestaurantPOS.Domain.Entities.Audit;

public sealed class AuditLog : TenantEntity
{
    public Guid? BranchId { get; set; }

    public Guid? UserId { get; set; }

    public string Action { get; set; } = string.Empty;

    public string EntityType { get; set; } = string.Empty;

    public Guid? EntityId { get; set; }

    public string DetailsJson { get; set; } = "{}";
}