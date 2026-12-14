using RestaurantPOS.Domain.Common;

namespace RestaurantPOS.Application.Abstractions;

public interface IBranchCrudService<TEntity>
    where TEntity : BranchScopedEntity
{
    Task<IReadOnlyList<TEntity>> ListAsync(CancellationToken cancellationToken = default);

    Task<TEntity?> GetAsync(Guid id, CancellationToken cancellationToken = default);

    Task<TEntity> CreateAsync(TEntity entity, CancellationToken cancellationToken = default);

    Task<TEntity?> UpdateAsync(Guid id, Action<TEntity> update, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}