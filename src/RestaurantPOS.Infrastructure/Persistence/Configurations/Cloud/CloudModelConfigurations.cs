using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RestaurantPOS.Domain.Entities.Audit;
using RestaurantPOS.Domain.Entities.Devices;
using RestaurantPOS.Domain.Entities.Identity;
using RestaurantPOS.Domain.Entities.Tenancy;
using BranchEntity = RestaurantPOS.Domain.Entities.Tenancy.Branch;

namespace RestaurantPOS.Infrastructure.Persistence.Configurations.Cloud;

internal sealed class OrganizationConfiguration : IEntityTypeConfiguration<Organization>
{
    public void Configure(EntityTypeBuilder<Organization> builder)
    {
        builder.ConfigureAuditableEntity();
        builder.Property(entity => entity.Name).HasMaxLength(200).IsRequired();
        builder.Property(entity => entity.Code).HasMaxLength(50).IsRequired();
        builder.Property(entity => entity.Gstin).HasMaxLength(20);
        builder.HasIndex(entity => entity.Code).IsUnique();
    }
}

internal sealed class BranchConfiguration : IEntityTypeConfiguration<BranchEntity>
{
    public void Configure(EntityTypeBuilder<BranchEntity> builder)
    {
        builder.ConfigureTenantEntity();
        builder.Property(entity => entity.Name).HasMaxLength(200).IsRequired();
        builder.Property(entity => entity.Code).HasMaxLength(50).IsRequired();
        builder.HasIndex(entity => new { entity.OrganizationId, entity.Code }).IsUnique();
        builder.HasOne(entity => entity.Organization)
            .WithMany(entity => entity.Branches)
            .HasForeignKey(entity => entity.OrganizationId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class UserAccountConfiguration : IEntityTypeConfiguration<UserAccount>
{
    public void Configure(EntityTypeBuilder<UserAccount> builder)
    {
        builder.ConfigureTenantEntity();
        builder.Property(entity => entity.Email).HasMaxLength(320).IsRequired();
        builder.Property(entity => entity.DisplayName).HasMaxLength(200).IsRequired();
        builder.Property(entity => entity.PasswordHash).HasMaxLength(500).IsRequired();
        builder.HasIndex(entity => new { entity.OrganizationId, entity.Email }).IsUnique();
        builder.HasOne(entity => entity.Branch)
            .WithMany()
            .HasForeignKey(entity => entity.BranchId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}

internal sealed class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ConfigureTenantEntity();
        builder.Property(entity => entity.Name).HasMaxLength(100).IsRequired();
        builder.HasIndex(entity => new { entity.OrganizationId, entity.Name }).IsUnique();
    }
}

internal sealed class PermissionConfiguration : IEntityTypeConfiguration<Permission>
{
    public void Configure(EntityTypeBuilder<Permission> builder)
    {
        builder.ConfigureAuditableEntity();
        builder.Property(entity => entity.Code).HasMaxLength(100).IsRequired();
        builder.Property(entity => entity.Name).HasMaxLength(200).IsRequired();
        builder.HasIndex(entity => entity.Code).IsUnique();
    }
}

internal sealed class UserRoleConfiguration : IEntityTypeConfiguration<UserRole>
{
    public void Configure(EntityTypeBuilder<UserRole> builder)
    {
        builder.HasKey(entity => new { entity.UserId, entity.RoleId });
        builder.HasOne(entity => entity.User).WithMany(entity => entity.UserRoles).HasForeignKey(entity => entity.UserId);
        builder.HasOne(entity => entity.Role).WithMany(entity => entity.UserRoles).HasForeignKey(entity => entity.RoleId);
    }
}

internal sealed class RolePermissionConfiguration : IEntityTypeConfiguration<RolePermission>
{
    public void Configure(EntityTypeBuilder<RolePermission> builder)
    {
        builder.HasKey(entity => new { entity.RoleId, entity.PermissionId });
        builder.HasOne(entity => entity.Role).WithMany(entity => entity.RolePermissions).HasForeignKey(entity => entity.RoleId);
        builder.HasOne(entity => entity.Permission).WithMany(entity => entity.RolePermissions).HasForeignKey(entity => entity.PermissionId);
    }
}

internal sealed class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.HasKey(entity => entity.Id);
        builder.Property(entity => entity.TokenHash).HasMaxLength(128).IsRequired();
        builder.HasIndex(entity => entity.TokenHash).IsUnique();
        builder.HasOne(entity => entity.User).WithMany(entity => entity.RefreshTokens).HasForeignKey(entity => entity.UserId);
    }
}

internal sealed class CloudDeviceConfiguration : IEntityTypeConfiguration<Device>
{
    public void Configure(EntityTypeBuilder<Device> builder)
    {
        builder.ConfigureBranchScopedEntity();
        builder.Property(entity => entity.Name).HasMaxLength(200).IsRequired();
        builder.Property(entity => entity.DeviceKey).HasMaxLength(100).IsRequired();
        builder.Property(entity => entity.Platform).HasMaxLength(50).IsRequired();
        builder.HasIndex(entity => new { entity.OrganizationId, entity.BranchId, entity.DeviceKey }).IsUnique();
    }
}

internal sealed class CloudAuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.ConfigureTenantEntity();
        builder.Property(entity => entity.Action).HasMaxLength(100).IsRequired();
        builder.Property(entity => entity.EntityType).HasMaxLength(100).IsRequired();
        builder.HasIndex(entity => new { entity.OrganizationId, entity.CreatedAtUtc });
    }
}