using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RestaurantPOS.Domain.Common;

namespace RestaurantPOS.Infrastructure.Persistence;

internal static class ModelBuilderExtensions
{
    public static void ConfigureAuditableEntity<TEntity>(this EntityTypeBuilder<TEntity> builder)
        where TEntity : AuditableEntity
    {
        builder.HasKey(entity => entity.Id);
        builder.Property(entity => entity.CreatedAtUtc).IsRequired();
        builder.Property(entity => entity.UpdatedAtUtc).IsRequired();
        builder.Property(entity => entity.Version).IsRequired();
        builder.Property(entity => entity.SyncStatus).IsRequired();
    }

    public static void ConfigureTenantEntity<TEntity>(this EntityTypeBuilder<TEntity> builder)
        where TEntity : TenantEntity
    {
        builder.ConfigureAuditableEntity();
        builder.Property(entity => entity.OrganizationId).IsRequired();
        builder.HasIndex(entity => entity.OrganizationId);
    }

    public static void ConfigureBranchScopedEntity<TEntity>(this EntityTypeBuilder<TEntity> builder)
        where TEntity : BranchScopedEntity
    {
        builder.ConfigureTenantEntity();
        builder.Property(entity => entity.BranchId).IsRequired();
        builder.HasIndex(entity => new { entity.OrganizationId, entity.BranchId });
    }

    public static PropertyBuilder<decimal> AsMoney(this PropertyBuilder<decimal> builder) =>
        builder.HasPrecision(18, MoneyPrecision.AmountScale);

    public static PropertyBuilder<decimal> AsRate(this PropertyBuilder<decimal> builder) =>
        builder.HasPrecision(18, MoneyPrecision.RateScale);
}