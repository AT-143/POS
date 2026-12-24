using Microsoft.EntityFrameworkCore;

namespace RestaurantPOS.Desktop.Persistence;

public sealed class LocalPosDbContext(DbContextOptions<LocalPosDbContext> options) : DbContext(options)
{
    public DbSet<HeldOrderRecord> HeldOrders => Set<HeldOrderRecord>();

    public DbSet<PendingTransactionRecord> PendingTransactions => Set<PendingTransactionRecord>();

    public DbSet<CachedCategoryRecord> CachedCategories => Set<CachedCategoryRecord>();

    public DbSet<CachedProductRecord> CachedProducts => Set<CachedProductRecord>();

    public DbSet<TableOrderRecord> TableOrders => Set<TableOrderRecord>();

    public DbSet<CompletedBillRecord> CompletedBills => Set<CompletedBillRecord>();

    public DbSet<ExpenseRecord> Expenses => Set<ExpenseRecord>();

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
            entity.Property(record => record.IdempotencyKey).HasMaxLength(100).IsRequired();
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
            entity.Property(record => record.DineInUnitPrice).HasPrecision(18, 4);
            entity.Property(record => record.TakeawayUnitPrice).HasPrecision(18, 4);
        });

        modelBuilder.Entity<TableOrderRecord>(entity =>
        {
            entity.HasKey(record => record.TableNumber);
            entity.Property(record => record.PayloadJson).IsRequired();
        });

        modelBuilder.Entity<CompletedBillRecord>(entity =>
        {
            entity.HasKey(record => record.Id);
            entity.HasIndex(record => record.BillNumber).IsUnique();
            entity.Property(record => record.BillNumber).HasMaxLength(80).IsRequired();
            entity.Property(record => record.PaymentMethod).HasMaxLength(40).IsRequired();
            entity.Property(record => record.GrandTotal).HasPrecision(18, 4);
        });

        modelBuilder.Entity<ExpenseRecord>(entity =>
        {
            entity.HasKey(record => record.Id);
            entity.Property(record => record.Category).HasMaxLength(120).IsRequired();
            entity.Property(record => record.Description).HasMaxLength(500).IsRequired();
            entity.Property(record => record.Vendor).HasMaxLength(200);
            entity.Property(record => record.Amount).HasPrecision(18, 4);
        });
    }
}

public sealed class ExpenseRecord
{
    public Guid Id { get; set; }

    public string Category { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public DateTimeOffset ExpenseDateUtc { get; set; }

    public string? Vendor { get; set; }

    public bool SyncedToBranch { get; set; }

    public bool SyncedToCloud { get; set; }
}

public sealed class CompletedBillRecord
{
    public Guid Id { get; set; }

    public string BillNumber { get; set; } = string.Empty;

    public string? TokenNumber { get; set; }

    public string PaymentMethod { get; set; } = string.Empty;

    public decimal GrandTotal { get; set; }

    public DateTimeOffset CompletedAtUtc { get; set; }

    public string? PreviewWithGst { get; set; }

    public string? PreviewWithoutGst { get; set; }

    public string? ReplayJson { get; set; }

    public string? TaxSnapshotJson { get; set; }

    public bool SyncedToCloud { get; set; }

    public bool SyncedToBranch { get; set; }

    public int BranchSyncAttempts { get; set; }
}

public sealed class TableOrderRecord
{
    public int TableNumber { get; set; }

    public string PayloadJson { get; set; } = "{}";

    public DateTimeOffset UpdatedAtUtc { get; set; }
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

    public bool IsActive { get; set; } = true;
}

public sealed class CachedProductRecord
{
    public Guid Id { get; set; }

    public Guid CategoryId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Sku { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal DineInUnitPrice { get; set; }

    public decimal TakeawayUnitPrice { get; set; }

    public string CategoryName { get; set; } = string.Empty;

    public bool IsAvailable { get; set; } = true;
}