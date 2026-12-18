using System.Windows.Threading;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using RestaurantPOS.Contracts.Catalog;
using RestaurantPOS.Desktop.Configuration;
using RestaurantPOS.Desktop.Models;
using RestaurantPOS.Desktop.Persistence;
using RestaurantPOS.Gst.Models;

namespace RestaurantPOS.Desktop.Services;

public sealed class LocalCatalogRepository(
    IDbContextFactory<LocalPosDbContext> dbFactory,
    IOptions<DesktopOptions> options) : ILocalCatalogRepository
{
    public event Action? CatalogChanged;

    public async Task EnsureSeededAsync(CancellationToken cancellationToken = default)
    {
        var desktop = options.Value;
        if (desktop.UseCloudMenuAndBills && !desktop.UseSampleCatalog)
        {
            return;
        }

        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        if (await db.CachedCategories.AnyAsync(cancellationToken).ConfigureAwait(false))
        {
            return;
        }

        var categories = SampleCatalogService.GetCategories();
        var products = SampleCatalogService.GetProducts();

        db.CachedCategories.AddRange(categories.Select(category => new CachedCategoryRecord
        {
            Id = category.Id,
            Name = category.Name,
            SortOrder = category.SortOrder,
            IsActive = true,
        }));

        db.CachedProducts.AddRange(products.Select(product => new CachedProductRecord
        {
            Id = product.Id,
            CategoryId = product.CategoryId,
            Name = product.Name,
            Sku = product.Sku,
            UnitPrice = product.TakeawayUnitPrice,
            DineInUnitPrice = product.DineInUnitPrice,
            TakeawayUnitPrice = product.TakeawayUnitPrice,
            CategoryName = product.CategoryName,
            IsAvailable = true,
        }));

        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task<IReadOnlyList<CategoryItem>> GetCategoriesAsync(
        bool includeInactive = false,
        CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var query = db.CachedCategories.AsQueryable();
        if (!includeInactive)
        {
            query = query.Where(record => record.IsActive);
        }

        return await query
            .OrderBy(record => record.SortOrder)
            .ThenBy(record => record.Name)
            .Select(record => MapCategory(record))
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<IReadOnlyList<ProductItem>> GetProductsAsync(
        bool includeUnavailable = false,
        CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var query = db.CachedProducts.AsQueryable();
        if (!includeUnavailable)
        {
            var activeCategoryIds = db.CachedCategories
                .Where(category => category.IsActive)
                .Select(category => category.Id);
            query = query.Where(record => activeCategoryIds.Contains(record.CategoryId));
            query = query.Where(record => record.IsAvailable);
        }

        return await query
            .OrderBy(record => record.CategoryName)
            .ThenBy(record => record.Name)
            .Select(record => MapProduct(record))
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<CategoryItem> AddCategoryAsync(string name, CancellationToken cancellationToken = default)
    {
        var trimmed = name.Trim();
        if (string.IsNullOrWhiteSpace(trimmed))
        {
            throw new ArgumentException("Category name is required.", nameof(name));
        }

        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var categories = await db.CachedCategories.ToListAsync(cancellationToken).ConfigureAwait(false);
        var existingActive = FindCategoryByName(categories, trimmed);
        if (existingActive is not null)
        {
            throw new InvalidOperationException($"A category named “{trimmed}” already exists.");
        }

        var inactiveMatch = categories.FirstOrDefault(category =>
            !category.IsActive
            && string.Equals(category.Name, trimmed, StringComparison.OrdinalIgnoreCase));
        if (inactiveMatch is not null)
        {
            inactiveMatch.IsActive = true;
            inactiveMatch.Name = trimmed;
            await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            var revived = MapCategory(inactiveMatch);
            RaiseCatalogChanged();
            return revived;
        }

        var maxSort = categories.MaxBy(category => category.SortOrder)?.SortOrder ?? 0;
        var record = new CachedCategoryRecord
        {
            Id = Guid.NewGuid(),
            Name = trimmed,
            SortOrder = maxSort + 1,
            IsActive = true,
        };

        db.CachedCategories.Add(record);
        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        var item = MapCategory(record);
        RaiseCatalogChanged();
        return item;
    }

    public async Task<CategoryItem> UpdateCategoryAsync(Guid categoryId, string name, CancellationToken cancellationToken = default)
    {
        var trimmed = name.Trim();
        if (string.IsNullOrWhiteSpace(trimmed))
        {
            throw new ArgumentException("Category name is required.", nameof(name));
        }

        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var categories = await db.CachedCategories.ToListAsync(cancellationToken).ConfigureAwait(false);
        var record = categories.FirstOrDefault(category => category.Id == categoryId)
            ?? throw new InvalidOperationException("Category not found.");

        if (!record.IsActive)
        {
            throw new InvalidOperationException("Category not found.");
        }

        var duplicate = FindCategoryByName(categories, trimmed, categoryId);
        if (duplicate is not null)
        {
            throw new InvalidOperationException($"A category named “{trimmed}” already exists.");
        }

        record.Name = trimmed;
        var products = await db.CachedProducts.Where(product => product.CategoryId == categoryId).ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        foreach (var product in products)
        {
            product.CategoryName = trimmed;
        }

        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        RaiseCatalogChanged();
        return MapCategory(record);
    }

    public async Task DeactivateCategoryAsync(Guid categoryId, CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var record = await db.CachedCategories.FirstOrDefaultAsync(category => category.Id == categoryId, cancellationToken)
            .ConfigureAwait(false)
            ?? throw new InvalidOperationException("Category not found.");

        if (!record.IsActive)
        {
            return;
        }

        var itemCount = await db.CachedProducts.CountAsync(product => product.CategoryId == categoryId, cancellationToken)
            .ConfigureAwait(false);
        if (itemCount > 0)
        {
            throw new InvalidOperationException(
                "This category cannot be removed because it still has menu items. Move or remove those items first.");
        }

        record.IsActive = false;
        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        RaiseCatalogChanged();
    }

    public async Task<int> ConsolidateDuplicateCategoriesAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var categories = await db.CachedCategories.ToListAsync(cancellationToken).ConfigureAwait(false);
        var products = await db.CachedProducts.ToListAsync(cancellationToken).ConfigureAwait(false);
        var deactivated = 0;

        foreach (var group in categories
                     .Where(category => category.IsActive)
                     .GroupBy(category => category.Name.Trim(), StringComparer.OrdinalIgnoreCase)
                     .Where(group => group.Count() > 1))
        {
            var members = group.ToList();
            var canonical = members
                .OrderByDescending(category => products.Count(product => product.CategoryId == category.Id))
                .ThenBy(category => category.SortOrder)
                .ThenBy(category => category.Id)
                .First();

            foreach (var duplicate in members.Where(category => category.Id != canonical.Id))
            {
                foreach (var product in products.Where(product => product.CategoryId == duplicate.Id))
                {
                    product.CategoryId = canonical.Id;
                    product.CategoryName = canonical.Name;
                }

                duplicate.IsActive = false;
                deactivated++;
            }
        }

        foreach (var group in categories
                     .Where(category => !category.IsActive)
                     .GroupBy(category => category.Name.Trim(), StringComparer.OrdinalIgnoreCase)
                     .Where(group => group.Count() > 1))
        {
            foreach (var extra in group
                         .OrderByDescending(category => products.Count(product => product.CategoryId == category.Id))
                         .ThenBy(category => category.SortOrder)
                         .ThenBy(category => category.Id)
                         .Skip(1))
            {
                if (products.Any(product => product.CategoryId == extra.Id))
                {
                    continue;
                }

                db.CachedCategories.Remove(extra);
                categories.Remove(extra);
            }
        }

        if (db.ChangeTracker.HasChanges())
        {
            await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            RaiseCatalogChanged();
        }

        return deactivated;
    }

    public async Task<ProductItem> AddProductAsync(
        Guid categoryId,
        string name,
        string? sku,
        decimal dineInUnitPrice,
        decimal takeawayUnitPrice,
        CancellationToken cancellationToken = default)
    {
        var trimmedName = name.Trim();
        if (string.IsNullOrWhiteSpace(trimmedName))
        {
            throw new ArgumentException("Item name is required.", nameof(name));
        }

        if (dineInUnitPrice < 0 || takeawayUnitPrice < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(dineInUnitPrice));
        }

        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var category = await db.CachedCategories.FirstOrDefaultAsync(
                item => item.Id == categoryId && item.IsActive,
                cancellationToken)
            .ConfigureAwait(false)
            ?? throw new InvalidOperationException("Category not found.");

        var productId = Guid.NewGuid();
        var record = new CachedProductRecord
        {
            Id = productId,
            CategoryId = categoryId,
            Name = trimmedName,
            Sku = ProductSkuRules.Resolve(sku, productId),
            UnitPrice = takeawayUnitPrice,
            DineInUnitPrice = dineInUnitPrice,
            TakeawayUnitPrice = takeawayUnitPrice,
            CategoryName = category.Name,
            IsAvailable = true,
        };

        db.CachedProducts.Add(record);
        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        var product = MapProduct(record);
        RaiseCatalogChanged();
        return product;
    }

    public async Task<ProductItem> UpdateProductAsync(
        Guid productId,
        Guid categoryId,
        string name,
        string? sku,
        decimal dineInUnitPrice,
        decimal takeawayUnitPrice,
        bool isAvailable,
        CancellationToken cancellationToken = default)
    {
        var trimmedName = name.Trim();
        if (string.IsNullOrWhiteSpace(trimmedName))
        {
            throw new ArgumentException("Item name is required.", nameof(name));
        }

        if (dineInUnitPrice < 0 || takeawayUnitPrice < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(dineInUnitPrice));
        }

        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var record = await db.CachedProducts.FirstOrDefaultAsync(product => product.Id == productId, cancellationToken)
            .ConfigureAwait(false)
            ?? throw new InvalidOperationException("Menu item not found.");

        var category = await db.CachedCategories.FirstOrDefaultAsync(
                item => item.Id == categoryId && item.IsActive,
                cancellationToken)
            .ConfigureAwait(false)
            ?? throw new InvalidOperationException("Category not found.");

        record.CategoryId = categoryId;
        record.CategoryName = category.Name;
        record.Name = trimmedName;
        record.Sku = ProductSkuRules.Resolve(sku, productId);
        record.DineInUnitPrice = dineInUnitPrice;
        record.TakeawayUnitPrice = takeawayUnitPrice;
        record.UnitPrice = takeawayUnitPrice;
        record.IsAvailable = isAvailable;

        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        RaiseCatalogChanged();
        return MapProduct(record);
    }

    public async Task SetProductAvailabilityAsync(Guid productId, bool isAvailable, CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var record = await db.CachedProducts.FirstOrDefaultAsync(product => product.Id == productId, cancellationToken)
            .ConfigureAwait(false);
        if (record is null)
        {
            return;
        }

        record.IsAvailable = isAvailable;
        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        RaiseCatalogChanged();
    }

    public async Task RemoveProductAsync(Guid productId, CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var record = await db.CachedProducts.FirstOrDefaultAsync(product => product.Id == productId, cancellationToken)
            .ConfigureAwait(false);
        if (record is null)
        {
            return;
        }

        db.CachedProducts.Remove(record);
        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        RaiseCatalogChanged();
    }

    public async Task<MenuBulkImportResult> ApplyBulkMenuRowsAsync(
        IReadOnlyList<MenuBulkRow> rows,
        CancellationToken cancellationToken = default)
    {
        var errors = new List<string>();
        var categoriesCreated = 0;
        var itemsCreated = 0;
        var itemsUpdated = 0;
        var rowsSkipped = 0;

        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var categories = await db.CachedCategories.ToListAsync(cancellationToken).ConfigureAwait(false);
        var products = await db.CachedProducts.ToListAsync(cancellationToken).ConfigureAwait(false);

        foreach (var row in rows)
        {
            var categoryName = row.CategoryName.Trim();
            var itemName = row.ItemName.Trim();
            if (string.IsNullOrWhiteSpace(categoryName) || string.IsNullOrWhiteSpace(itemName))
            {
                rowsSkipped++;
                errors.Add($"Row {row.SourceRow}: category and item name are required.");
                continue;
            }

            var (dinePrice, takeawayPrice, priceError) = ResolveBulkPrices(row);
            if (priceError is not null)
            {
                rowsSkipped++;
                errors.Add(priceError);
                continue;
            }

            var category = categories.FirstOrDefault(item =>
                item.IsActive
                && string.Equals(item.Name, categoryName, StringComparison.OrdinalIgnoreCase));
            if (category is null)
            {
                var inactive = categories.FirstOrDefault(item =>
                    !item.IsActive
                    && string.Equals(item.Name, categoryName, StringComparison.OrdinalIgnoreCase));
                if (inactive is not null)
                {
                    inactive.IsActive = true;
                    inactive.Name = categoryName;
                    category = inactive;
                }
                else
                {
                    category = new CachedCategoryRecord
                    {
                        Id = Guid.NewGuid(),
                        Name = categoryName,
                        SortOrder = (categories.MaxBy(c => c.SortOrder)?.SortOrder ?? 0) + 1,
                        IsActive = true,
                    };
                    categories.Add(category);
                    db.CachedCategories.Add(category);
                    categoriesCreated++;
                }
            }

            CachedProductRecord? existing = null;
            if (row.ItemId is Guid itemId)
            {
                existing = products.FirstOrDefault(product => product.Id == itemId);
            }

            if (existing is null && !string.IsNullOrWhiteSpace(row.Sku))
            {
                existing = products.FirstOrDefault(product =>
                    string.Equals(product.Sku, row.Sku, StringComparison.OrdinalIgnoreCase));
            }

            if (existing is null)
            {
                existing = products.FirstOrDefault(product =>
                    product.CategoryId == category.Id
                    && string.Equals(product.Name, itemName, StringComparison.OrdinalIgnoreCase));
            }

            if (existing is null)
            {
                var newProductId = Guid.NewGuid();
                var created = new CachedProductRecord
                {
                    Id = newProductId,
                    CategoryId = category.Id,
                    CategoryName = category.Name,
                    Name = itemName,
                    Sku = ProductSkuRules.Resolve(row.Sku, newProductId),
                    UnitPrice = takeawayPrice,
                    DineInUnitPrice = dinePrice,
                    TakeawayUnitPrice = takeawayPrice,
                    IsAvailable = row.ShowOnMenu,
                };
                products.Add(created);
                db.CachedProducts.Add(created);
                itemsCreated++;
                continue;
            }

            existing.CategoryId = category.Id;
            existing.CategoryName = category.Name;
            existing.Name = itemName;
            existing.Sku = ProductSkuRules.Resolve(row.Sku, existing.Id);
            existing.DineInUnitPrice = dinePrice;
            existing.TakeawayUnitPrice = takeawayPrice;
            existing.UnitPrice = takeawayPrice;
            existing.IsAvailable = row.ShowOnMenu;
            itemsUpdated++;
        }

        if (itemsCreated > 0 || itemsUpdated > 0 || categoriesCreated > 0)
        {
            await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            RaiseCatalogChanged();
        }

        return new MenuBulkImportResult
        {
            CategoriesCreated = categoriesCreated,
            ItemsCreated = itemsCreated,
            ItemsUpdated = itemsUpdated,
            RowsSkipped = rowsSkipped,
            Errors = errors,
        };
    }

    private static (decimal Dine, decimal Takeaway, string? Error) ResolveBulkPrices(MenuBulkRow row)
    {
        var dine = row.DineInPrice ?? row.Price;
        var takeaway = row.TakeawayPrice ?? row.Price;
        if (dine < 0 || takeaway < 0)
        {
            return (0, 0, $"Row {row.SourceRow}: prices cannot be negative.");
        }

        return (dine, takeaway, null);
    }

    public async Task MergeCloudSnapshotAsync(
        IReadOnlyList<CategoryItem> categories,
        IReadOnlyList<ProductItem> products,
        IReadOnlyCollection<Guid> preserveCategoryIds,
        IReadOnlyCollection<Guid> preserveProductIds,
        CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var localCategories = await db.CachedCategories.ToListAsync(cancellationToken).ConfigureAwait(false);
        var localProducts = await db.CachedProducts.ToListAsync(cancellationToken).ConfigureAwait(false);

        var cloudCategoryIds = categories.Select(category => category.Id).ToHashSet();
        var cloudProductIds = products.Select(product => product.Id).ToHashSet();

        // Cloud rows whose ids are not on this terminal are added as new local items; ids always win over names.
        foreach (var category in categories)
        {
            var record = localCategories.FirstOrDefault(item => item.Id == category.Id);
            if (record is null)
            {
                db.CachedCategories.Add(new CachedCategoryRecord
                {
                    Id = category.Id,
                    Name = category.Name,
                    SortOrder = category.SortOrder,
                    IsActive = category.IsActive,
                });
            }
            else
            {
                record.Name = category.Name;
                record.SortOrder = category.SortOrder;
                record.IsActive = category.IsActive;
            }
        }

        foreach (var product in products)
        {
            var record = localProducts.FirstOrDefault(item => item.Id == product.Id);
            if (record is null)
            {
                db.CachedProducts.Add(new CachedProductRecord
                {
                    Id = product.Id,
                    CategoryId = product.CategoryId,
                    Name = product.Name,
                    Sku = product.Sku,
                    UnitPrice = product.TakeawayUnitPrice,
                    DineInUnitPrice = product.DineInUnitPrice,
                    TakeawayUnitPrice = product.TakeawayUnitPrice,
                    CategoryName = product.CategoryName,
                    IsAvailable = product.IsAvailable,
                });
            }
            else
            {
                record.CategoryId = product.CategoryId;
                record.CategoryName = product.CategoryName;
                record.Name = product.Name;
                record.Sku = product.Sku;
                record.DineInUnitPrice = product.DineInUnitPrice;
                record.TakeawayUnitPrice = product.TakeawayUnitPrice;
                record.UnitPrice = product.TakeawayUnitPrice;
                record.IsAvailable = product.IsAvailable;
            }
        }

        var allowPrune = options.Value.UseSampleCatalog || !options.Value.UseCloudMenuAndBills;
        if (allowPrune)
        {
            foreach (var record in localCategories
                         .Where(entry => !cloudCategoryIds.Contains(entry.Id) && !preserveCategoryIds.Contains(entry.Id)))
            {
                record.IsActive = false;
            }

            var productsToRemove = localProducts
                .Where(record => !cloudProductIds.Contains(record.Id) && !preserveProductIds.Contains(record.Id))
                .ToList();
            db.CachedProducts.RemoveRange(productsToRemove);
        }

        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        RaiseCatalogChanged();
    }

    public async Task RemapCategoryIdAsync(Guid localCategoryId, Guid cloudCategoryId, CancellationToken cancellationToken = default)
    {
        if (localCategoryId == cloudCategoryId)
        {
            return;
        }

        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var record = await db.CachedCategories.FirstOrDefaultAsync(category => category.Id == localCategoryId, cancellationToken)
            .ConfigureAwait(false);
        if (record is null)
        {
            return;
        }

        db.CachedCategories.Remove(record);
        db.CachedCategories.Add(new CachedCategoryRecord
        {
            Id = cloudCategoryId,
            Name = record.Name,
            SortOrder = record.SortOrder,
            IsActive = record.IsActive,
        });

        var products = await db.CachedProducts.Where(product => product.CategoryId == localCategoryId)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        foreach (var product in products)
        {
            product.CategoryId = cloudCategoryId;
        }

        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        RaiseCatalogChanged();
    }

    public async Task RemapProductIdAsync(Guid localProductId, Guid cloudProductId, CancellationToken cancellationToken = default)
    {
        if (localProductId == cloudProductId)
        {
            return;
        }

        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var record = await db.CachedProducts.FirstOrDefaultAsync(product => product.Id == localProductId, cancellationToken)
            .ConfigureAwait(false);
        if (record is null)
        {
            return;
        }

        db.CachedProducts.Remove(record);
        db.CachedProducts.Add(new CachedProductRecord
        {
            Id = cloudProductId,
            CategoryId = record.CategoryId,
            Name = record.Name,
            Sku = record.Sku,
            UnitPrice = record.UnitPrice,
            DineInUnitPrice = record.DineInUnitPrice,
            TakeawayUnitPrice = record.TakeawayUnitPrice,
            CategoryName = record.CategoryName,
            IsAvailable = record.IsAvailable,
        });

        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        RaiseCatalogChanged();
    }

    private void RaiseCatalogChanged()
    {
        var dispatcher = System.Windows.Application.Current?.Dispatcher;
        if (dispatcher is null || dispatcher.CheckAccess())
        {
            CatalogChanged?.Invoke();
            return;
        }

        dispatcher.BeginInvoke(RaiseCatalogChanged, DispatcherPriority.Background);
    }

    private static CategoryItem MapCategory(CachedCategoryRecord record) =>
        new()
        {
            Id = record.Id,
            Name = record.Name,
            SortOrder = record.SortOrder,
            IsActive = record.IsActive,
        };

    private static CachedCategoryRecord? FindCategoryByName(
        IReadOnlyList<CachedCategoryRecord> categories,
        string name,
        Guid? excludeId = null) =>
        categories.FirstOrDefault(category =>
            category.IsActive
            && (excludeId is null || category.Id != excludeId.Value)
            && string.Equals(category.Name, name, StringComparison.OrdinalIgnoreCase));

    private static ProductItem MapProduct(CachedProductRecord record)
    {
        var dine = record.DineInUnitPrice > 0 ? record.DineInUnitPrice : record.UnitPrice;
        var takeaway = record.TakeawayUnitPrice > 0 ? record.TakeawayUnitPrice : record.UnitPrice;
        return new ProductItem
        {
            Id = record.Id,
            CategoryId = record.CategoryId,
            Name = record.Name,
            Sku = record.Sku,
            DineInUnitPrice = dine,
            TakeawayUnitPrice = takeaway,
            UnitPrice = takeaway,
            CategoryName = record.CategoryName,
            IsAvailable = record.IsAvailable,
            TaxProfile = SampleGstCatalog.DefaultTaxProfile,
        };
    }
}