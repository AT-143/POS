using Microsoft.EntityFrameworkCore;
using RestaurantPOS.Desktop.Models;
using RestaurantPOS.Desktop.Persistence;

namespace RestaurantPOS.Desktop.Services;

public interface ILocalExpenseStore
{
    Task<IReadOnlyList<ExpenseRecord>> ListBetweenLocalDatesAsync(
        DateOnly startLocalInclusive,
        DateOnly endLocalInclusive,
        CancellationToken cancellationToken = default);

    Task<ExpenseRecord> AddAsync(ExpenseRecord record, CancellationToken cancellationToken = default);

    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);

    Task MarkSyncedToBranchAsync(Guid id, CancellationToken cancellationToken = default);

    Task MarkSyncedToCloudAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ExpenseRecord>> ListUnsyncedToBranchAsync(int take, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ExpenseRecord>> ListUnsyncedToCloudAsync(int take, CancellationToken cancellationToken = default);

    Task<int> CountAllAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ExpenseRecord>> ListPagedAsync(
        int pageIndex,
        int pageSize,
        CancellationToken cancellationToken = default);
}

public sealed class LocalExpenseStore(IDbContextFactory<LocalPosDbContext> dbFactory) : ILocalExpenseStore
{
    /// <summary>
    /// SQLite + EF cannot translate DateTimeOffset filters or ordering — load once, query in memory.
    /// </summary>
    private static async Task<List<ExpenseRecord>> LoadAllAsync(
        LocalPosDbContext db,
        CancellationToken cancellationToken)
    {
        return await db.Expenses
            .AsNoTracking()
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<IReadOnlyList<ExpenseRecord>> ListBetweenLocalDatesAsync(
        DateOnly startLocalInclusive,
        DateOnly endLocalInclusive,
        CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var rows = await LoadAllAsync(db, cancellationToken).ConfigureAwait(false);
        return rows
            .Where(expense =>
            {
                var day = ExpensePeriodRangeCalculator.ToLocalExpenseDate(expense.ExpenseDateUtc);
                return day >= startLocalInclusive && day <= endLocalInclusive;
            })
            .OrderByDescending(expense => expense.ExpenseDateUtc)
            .ToList();
    }

    public async Task<ExpenseRecord> AddAsync(ExpenseRecord record, CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        db.Expenses.Add(record);
        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return record;
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var entity = await db.Expenses.FirstOrDefaultAsync(expense => expense.Id == id, cancellationToken).ConfigureAwait(false);
        if (entity is null)
        {
            return;
        }

        db.Expenses.Remove(entity);
        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task MarkSyncedToBranchAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var entity = await db.Expenses.FirstOrDefaultAsync(expense => expense.Id == id, cancellationToken).ConfigureAwait(false);
        if (entity is null)
        {
            return;
        }

        entity.SyncedToBranch = true;
        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task MarkSyncedToCloudAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var entity = await db.Expenses.FirstOrDefaultAsync(expense => expense.Id == id, cancellationToken).ConfigureAwait(false);
        if (entity is null)
        {
            return;
        }

        entity.SyncedToCloud = true;
        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task<IReadOnlyList<ExpenseRecord>> ListUnsyncedToBranchAsync(int take, CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var rows = await LoadAllAsync(db, cancellationToken).ConfigureAwait(false);
        return rows
            .Where(expense => !expense.SyncedToBranch)
            .OrderBy(expense => expense.ExpenseDateUtc)
            .Take(take)
            .ToList();
    }

    public async Task<IReadOnlyList<ExpenseRecord>> ListUnsyncedToCloudAsync(int take, CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var rows = await LoadAllAsync(db, cancellationToken).ConfigureAwait(false);
        return rows
            .Where(expense => !expense.SyncedToCloud)
            .OrderBy(expense => expense.ExpenseDateUtc)
            .Take(take)
            .ToList();
    }

    public async Task<int> CountAllAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        return await db.Expenses.CountAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task<IReadOnlyList<ExpenseRecord>> ListPagedAsync(
        int pageIndex,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        if (pageIndex < 0 || pageSize <= 0)
        {
            return [];
        }

        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var rows = await LoadAllAsync(db, cancellationToken).ConfigureAwait(false);
        return rows
            .OrderByDescending(expense => expense.ExpenseDateUtc)
            .ThenByDescending(expense => expense.Id)
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToList();
    }
}