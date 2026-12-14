using Microsoft.EntityFrameworkCore;
using RestaurantPOS.Application.Abstractions;
using RestaurantPOS.Domain.Common;
using RestaurantPOS.Infrastructure.Persistence;

namespace RestaurantPOS.Infrastructure.Services;

public sealed class BranchCrudService<TEntity>(BranchDbContext dbContext, ITenantContext tenantContext)
    : IBranchCrudService<TEntity>
    where TEntity : BranchScopedEntity, new()
{
    private IQueryable<TEntity> ScopedQuery =>
        dbContext.Set<TEntity>().Where(entity =>
            entity.OrganizationId == tenantContext.OrganizationId
            && entity.BranchId == tenantContext.BranchId);

    public async Task<IReadOnlyList<TEntity>> ListAsync(CancellationToken cancellationToken = default)
    {
        EnsureTenant();
        return await ScopedQuery.AsNoTracking().OrderBy(entity => entity.Id).ToListAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<TEntity?> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        EnsureTenant();
        return await ScopedQuery.AsNoTracking().FirstOrDefaultAsync(entity => entity.Id == id, cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<TEntity> CreateAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        EnsureTenant();
        entity.OrganizationId = tenantContext.OrganizationId!.Value;
        entity.BranchId = tenantContext.BranchId!.Value;

        dbContext.Set<TEntity>().Add(entity);
        await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return entity;
    }

    public async Task<TEntity?> UpdateAsync(Guid id, Action<TEntity> update, CancellationToken cancellationToken = default)
    {
        EnsureTenant();
        var entity = await ScopedQuery.FirstOrDefaultAsync(entry => entry.Id == id, cancellationToken)
            .ConfigureAwait(false);

        if (entity is null)
        {
            return null;
        }

        update(entity);
        await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return entity;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        EnsureTenant();
        var entity = await ScopedQuery.FirstOrDefaultAsync(entry => entry.Id == id, cancellationToken)
            .ConfigureAwait(false);

        if (entity is null)
        {
            return false;
        }

        dbContext.Set<TEntity>().Remove(entity);
        await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }

    private void EnsureTenant()
    {
        if (tenantContext.OrganizationId is null || tenantContext.BranchId is null)
        {
            throw new InvalidOperationException("Organization and branch context are required.");
        }
    }
}