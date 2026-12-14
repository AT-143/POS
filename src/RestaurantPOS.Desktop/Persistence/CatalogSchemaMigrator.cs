using Microsoft.EntityFrameworkCore;

namespace RestaurantPOS.Desktop.Persistence;

internal static class CatalogSchemaMigrator
{
    public static async Task EnsureDualMenuPricingAsync(LocalPosDbContext db, CancellationToken cancellationToken = default)
    {
        await TryAddColumnAsync(
            db,
            "ALTER TABLE CachedProducts ADD COLUMN DineInUnitPrice REAL NOT NULL DEFAULT 0",
            cancellationToken).ConfigureAwait(false);
        await TryAddColumnAsync(
            db,
            "ALTER TABLE CachedProducts ADD COLUMN TakeawayUnitPrice REAL NOT NULL DEFAULT 0",
            cancellationToken).ConfigureAwait(false);

        await EnsureCategoryIsActiveColumnAsync(db, cancellationToken).ConfigureAwait(false);

        await db.Database.ExecuteSqlRawAsync(
            """
            UPDATE CachedProducts
            SET DineInUnitPrice = UnitPrice
            WHERE DineInUnitPrice = 0
            """,
            cancellationToken).ConfigureAwait(false);

        await db.Database.ExecuteSqlRawAsync(
            """
            UPDATE CachedProducts
            SET TakeawayUnitPrice = UnitPrice
            WHERE TakeawayUnitPrice = 0
            """,
            cancellationToken).ConfigureAwait(false);
    }

    public static async Task EnsureCategoryIsActiveColumnAsync(
        LocalPosDbContext db,
        CancellationToken cancellationToken = default)
    {
        await TryAddColumnAsync(
            db,
            "ALTER TABLE CachedCategories ADD COLUMN IsActive INTEGER NOT NULL DEFAULT 1",
            cancellationToken).ConfigureAwait(false);
    }

    private static async Task TryAddColumnAsync(
        LocalPosDbContext db,
        string sql,
        CancellationToken cancellationToken)
    {
        try
        {
            await db.Database.ExecuteSqlRawAsync(sql, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception ex) when (IsDuplicateColumn(ex))
        {
        }
    }

    private static bool IsDuplicateColumn(Exception ex)
    {
        for (var current = ex; current is not null; current = current.InnerException)
        {
            if (current.Message.Contains("duplicate column", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }
}