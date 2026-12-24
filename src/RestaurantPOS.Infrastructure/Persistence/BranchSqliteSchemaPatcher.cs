using Microsoft.EntityFrameworkCore;

namespace RestaurantPOS.Infrastructure.Persistence;

/// <summary>
/// Branch SQLite files created with <see cref="DatabaseFacade.EnsureCreatedAsync"/> skip EF migrations;
/// patch missing tables/indexes needed for dine-in table sync.
/// </summary>
internal static class BranchSqliteSchemaPatcher
{
    public static async Task ApplyAsync(BranchDbContext dbContext, CancellationToken cancellationToken = default)
    {
        if (!IsSqlite(dbContext))
        {
            return;
        }

        await dbContext.Database.ExecuteSqlRawAsync(
            """
            CREATE TABLE IF NOT EXISTS "TableOpenOrders" (
                "Id" TEXT NOT NULL CONSTRAINT "PK_TableOpenOrders" PRIMARY KEY,
                "TableNumber" INTEGER NOT NULL,
                "PayloadJson" TEXT NOT NULL,
                "UpdatedAtUtc" TEXT NOT NULL,
                "CreatedAtUtc" TEXT NOT NULL,
                "Version" INTEGER NOT NULL,
                "SyncStatus" INTEGER NOT NULL,
                "OrganizationId" TEXT NOT NULL,
                "BranchId" TEXT NOT NULL
            );
            CREATE UNIQUE INDEX IF NOT EXISTS "IX_TableOpenOrders_BranchId_TableNumber"
                ON "TableOpenOrders" ("BranchId", "TableNumber");
            CREATE INDEX IF NOT EXISTS "IX_TableOpenOrders_OrganizationId"
                ON "TableOpenOrders" ("OrganizationId");
            CREATE INDEX IF NOT EXISTS "IX_TableOpenOrders_OrganizationId_BranchId"
                ON "TableOpenOrders" ("OrganizationId", "BranchId");
            """,
            cancellationToken).ConfigureAwait(false);
    }

    private static bool IsSqlite(DbContext dbContext) =>
        dbContext.Database.ProviderName?.Contains("Sqlite", StringComparison.OrdinalIgnoreCase) == true;
}