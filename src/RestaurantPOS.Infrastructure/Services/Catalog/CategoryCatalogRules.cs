using Microsoft.EntityFrameworkCore;
using RestaurantPOS.Application.Abstractions;
using RestaurantPOS.Domain.Entities.Catalog;
using RestaurantPOS.Infrastructure.Persistence;

namespace RestaurantPOS.Infrastructure.Services.Catalog;

public static class CategoryCatalogRules
{
    public static async Task<bool> HasActiveDuplicateNameAsync(
        BranchDbContext dbContext,
        ITenantContext tenantContext,
        string name,
        Guid? excludeCategoryId,
        CancellationToken cancellationToken)
    {
        var normalized = name.Trim();
        var organizationId = tenantContext.OrganizationId!.Value;
        var branchId = tenantContext.BranchId!.Value;

        var candidates = await dbContext.Categories.AsNoTracking()
            .Where(category =>
                category.OrganizationId == organizationId
                && category.BranchId == branchId
                && category.IsActive)
            .Select(category => new { category.Id, category.Name })
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        return candidates.Any(category =>
            (excludeCategoryId is null || category.Id != excludeCategoryId.Value)
            && string.Equals(category.Name, normalized, StringComparison.OrdinalIgnoreCase));
    }

    public static async Task<bool> CategoryHasMenuItemsAsync(
        BranchDbContext dbContext,
        ITenantContext tenantContext,
        Guid categoryId,
        CancellationToken cancellationToken)
    {
        var organizationId = tenantContext.OrganizationId!.Value;
        var branchId = tenantContext.BranchId!.Value;

        return await dbContext.Products.AsNoTracking()
            .AnyAsync(
                product =>
                    product.OrganizationId == organizationId
                    && product.BranchId == branchId
                    && product.CategoryId == categoryId,
                cancellationToken)
            .ConfigureAwait(false);
    }
}