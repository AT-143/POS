using RestaurantPOS.Domain.Enums;

namespace RestaurantPOS.Domain.Common;

public abstract class AuditableEntity
{
    public Guid Id { get; set; }

    public DateTimeOffset CreatedAtUtc { get; set; }

    public DateTimeOffset UpdatedAtUtc { get; set; }

    public long Version { get; set; }

    public SyncStatus SyncStatus { get; set; } = SyncStatus.Pending;
}

public abstract class TenantEntity : AuditableEntity
{
    public Guid OrganizationId { get; set; }
}

public abstract class BranchScopedEntity : TenantEntity
{
    public Guid BranchId { get; set; }
}

public static class MoneyPrecision
{
    public const int AmountScale = 4;
    public const int RateScale = 6;
}