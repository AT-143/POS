using Microsoft.EntityFrameworkCore;

namespace RestaurantPOS.Client.Persistence;

public sealed class MobilePosDbContext(DbContextOptions<MobilePosDbContext> options) : DbContext(options)
{
    public DbSet<HeldOrderRecord> HeldOrders => Set<HeldOrderRecord>();

    public DbSet<PendingTransactionRecord> PendingTransactions => Set<PendingTransactionRecord>();

    public DbSet<CachedCategoryRecord> CachedCategories => Set<CachedCategoryRecord>();

    public DbSet<CachedProductRecord> CachedProducts => Set<CachedProductRecord>();

    public DbSet<OrderHistoryRecord> OrderHistory => Set<OrderHistoryRecord>();

    public DbSet<DeviceSettingsRecord> DeviceSettings => Set<DeviceSettingsRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<HeldOrderRecord>(entity =>
        {
            entity.HasKey(record => record.Id);
            entity.Property(record => record.PayloadJson).IsRequired();
            entity.Property(record => record.Label).HasMaxLength(200);
        });

        modelBuilder.Entity<PendingTransactionRecord>(entity =>
        {
            entity.HasKey(record => record.Id);
            entity.Property(record => record.OperationType).HasMaxLength(100).IsRequired();
            entity.Property(record => record.PayloadJson).IsRequired();
            entity.Property(record => record.IdempotencyKey).HasMaxLength(200).IsRequired();
        });

        modelBuilder.Entity<CachedCategoryRecord>(entity =>
        {
            entity.HasKey(record => record.Id);
            entity.Property(record => record.Name).HasMaxLength(200).IsRequired();
        });

        modelBuilder.Entity<CachedProductRecord>(entity =>
        {
            entity.HasKey(record => record.Id);
            entity.Property(record => record.Name).HasMaxLength(200).IsRequired();
            entity.Property(record => record.UnitPrice).HasPrecision(18, 4);
        });

        modelBuilder.Entity<OrderHistoryRecord>(entity =>
        {
            entity.HasKey(record => record.Id);
            entity.Property(record => record.BillNumber).HasMaxLength(50).IsRequired();
            entity.Property(record => record.PayloadJson).IsRequired();
        });

        modelBuilder.Entity<DeviceSettingsRecord>(entity =>
        {
            entity.HasKey(record => record.Key);
            entity.Property(record => record.Key).HasMaxLength(100);
            entity.Property(record => record.Value).HasMaxLength(2000);
        });
    }
}

public sealed class HeldOrderRecord
{
    public Guid Id { get; set; }

    public string Label { get; set; } = string.Empty;

    public string PayloadJson { get; set; } = "{}";

    public DateTimeOffset HeldAtUtc { get; set; }
}

public sealed class PendingTransactionRecord
{
    public Guid Id { get; set; }

    public string OperationType { get; set; } = string.Empty;

    public string PayloadJson { get; set; } = "{}";

    public string IdempotencyKey { get; set; } = string.Empty;

    public DateTimeOffset CreatedAtUtc { get; set; }

    public DateTimeOffset? SyncedAtUtc { get; set; }
}

public sealed class CachedCategoryRecord
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public int SortOrder { get; set; }
}

public sealed class CachedProductRecord
{
    public Guid Id { get; set; }

    public Guid CategoryId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Sku { get; set; }

    public decimal UnitPrice { get; set; }

    public string CategoryName { get; set; } = string.Empty;

    public string? TaxProfileJson { get; set; }
}

public sealed class OrderHistoryRecord
{
    public Guid Id { get; set; }

    public string BillNumber { get; set; } = string.Empty;

    public string TokenNumber { get; set; } = string.Empty;

    public decimal GrandTotal { get; set; }

    public string PaymentMethod { get; set; } = string.Empty;

    public string PayloadJson { get; set; } = "{}";

    public DateTimeOffset CompletedAtUtc { get; set; }

    public bool SyncedToBranch { get; set; }
}

public sealed class DeviceSettingsRecord
{
    public string Key { get; set; } = string.Empty;

    public string Value { get; set; } = string.Empty;
}