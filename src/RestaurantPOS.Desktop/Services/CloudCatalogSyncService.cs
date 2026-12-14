using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RestaurantPOS.Desktop.Configuration;
using RestaurantPOS.Desktop.Models;

namespace RestaurantPOS.Desktop.Services;

public interface ICloudCatalogSyncService
{
    Task EnqueueAndTryPushAsync(
        string operationType,
        object payload,
        string idempotencyKey,
        CancellationToken cancellationToken = default);

    Task<int> DrainPendingAsync(CancellationToken cancellationToken = default);

    Task<bool> PullFromCloudAsync(CancellationToken cancellationToken = default);

    Task ReconcileLocalToCloudAsync(bool drainPendingFirst = false, CancellationToken cancellationToken = default);

    /// <summary>Merges duplicate categories locally and in Neon, then reconciles menu.</summary>
    Task<int> CleanDuplicateCategoriesAsync(CancellationToken cancellationToken = default);
}

public sealed class CloudCatalogSyncService(
    ICloudCatalogClient cloudCatalog,
    ILocalCatalogRepository localCatalog,
    ILocalOrderStore localOrderStore,
    ICloudSessionBootstrap sessionBootstrap,
    IOptions<DesktopOptions> options,
    ILogger<CloudCatalogSyncService> logger) : ICloudCatalogSyncService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task EnqueueAndTryPushAsync(
        string operationType,
        object payload,
        string idempotencyKey,
        CancellationToken cancellationToken = default)
    {
        if (!ShouldQueueCatalogChanges())
        {
            return;
        }

        var json = JsonSerializer.Serialize(payload, JsonOptions);
        await localOrderStore.EnqueuePendingAsync(operationType, json, idempotencyKey, cancellationToken)
            .ConfigureAwait(false);
        await DrainPendingAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task<int> DrainPendingAsync(CancellationToken cancellationToken = default)
    {
        if (!ShouldQueueCatalogChanges())
        {
            return 0;
        }

        if (!await sessionBootstrap.EnsureSignedInAsync(cancellationToken).ConfigureAwait(false))
        {
            logger.LogWarning(
                "Catalog sync paused — cloud auto sign-in failed. Check RESTAURANTPOS_SEED_ADMIN_PASSWORD in .env.local (must match Neon admin).");
            return 0;
        }

        var pending = OrderCatalogPending(await localOrderStore.ListUnsyncedPendingAsync(cancellationToken)
            .ConfigureAwait(false));
        var synced = 0;

        foreach (var record in pending)
        {
            if (!record.OperationType.StartsWith("catalog.", StringComparison.Ordinal))
            {
                continue;
            }

            var ok = record.OperationType switch
            {
                CatalogSyncOperations.CategoryAdd => await TryPushCategoryAddAsync(record, cancellationToken)
                    .ConfigureAwait(false),
                CatalogSyncOperations.CategoryUpdate => await TryPushCategoryUpdateAsync(record, cancellationToken)
                    .ConfigureAwait(false),
                CatalogSyncOperations.CategoryDeactivate => await TryPushCategoryDeactivateAsync(record, cancellationToken)
                    .ConfigureAwait(false),
                CatalogSyncOperations.ProductAdd => await TryPushProductAddAsync(record, cancellationToken)
                    .ConfigureAwait(false),
                CatalogSyncOperations.ProductUpdate => await TryPushProductUpdateAsync(record, cancellationToken)
                    .ConfigureAwait(false),
                CatalogSyncOperations.ProductAvailability => await TryPushProductAvailabilityAsync(record, cancellationToken)
                    .ConfigureAwait(false),
                CatalogSyncOperations.ProductDelete => await TryPushProductDeleteAsync(record, cancellationToken)
                    .ConfigureAwait(false),
                _ => false,
            };

            if (ok)
            {
                await localOrderStore.MarkPendingSyncedAsync(record.Id, cancellationToken).ConfigureAwait(false);
                synced += 1;
            }
        }

        if (synced > 0)
        {
            logger.LogInformation("Pushed {Count} catalog change(s) to cloud.", synced);
        }

        return synced;
    }

    public async Task<bool> PullFromCloudAsync(CancellationToken cancellationToken = default)
    {
        if (!ShouldQueueCatalogChanges()
            || !await sessionBootstrap.EnsureSignedInAsync(cancellationToken).ConfigureAwait(false))
        {
            return false;
        }

        try
        {
            var categories = await cloudCatalog.GetCategoriesAsync(cancellationToken).ConfigureAwait(false);
            var products = await cloudCatalog
                .GetProductsAsync(includeUnavailable: true, categoriesCache: null, cancellationToken)
                .ConfigureAwait(false);
            if (categories.Count == 0 && products.Count == 0)
            {
                return false;
            }

            var preserve = await BuildPreserveSetsAsync(cancellationToken).ConfigureAwait(false);
            await localCatalog.MergeCloudSnapshotAsync(
                    categories,
                    products,
                    preserve.PreserveCategoryIds,
                    preserve.PreserveProductIds,
                    cancellationToken)
                .ConfigureAwait(false);
            return true;
        }
        catch (Exception ex)
        {
            logger.LogDebug(ex, "Cloud menu pull failed; billing keeps using local SQLite cache.");
            return false;
        }
    }

    public async Task ReconcileLocalToCloudAsync(bool drainPendingFirst = false, CancellationToken cancellationToken = default)
    {
        if (!ShouldQueueCatalogChanges()
            || !await sessionBootstrap.EnsureSignedInAsync(cancellationToken).ConfigureAwait(false))
        {
            return;
        }

        if (drainPendingFirst)
        {
            await DrainPendingAsync(cancellationToken).ConfigureAwait(false);
        }

        IReadOnlyList<CategoryItem> cloudCategories;
        IReadOnlyList<ProductItem> cloudProducts;
        try
        {
            cloudCategories = await cloudCatalog.GetCategoriesAsync(cancellationToken).ConfigureAwait(false);
            cloudProducts = await cloudCatalog.GetProductsAsync(
                    includeUnavailable: true,
                    categoriesCache: cloudCategories,
                    cancellationToken: cancellationToken)
                .ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Could not load cloud menu for reconcile.");
            return;
        }

        var cloudSnapshot = new CloudMenuSnapshot(cloudCategories, cloudProducts);

        var localCategories = await localCatalog.GetCategoriesAsync(includeInactive: true, cancellationToken)
            .ConfigureAwait(false);
        var categoriesPushed = 0;
        foreach (var category in localCategories)
        {
            try
            {
                if (cloudSnapshot.CategoryIds.Contains(category.Id))
                {
                    var sortOrder = cloudSnapshot.FindCategory(category.Id)?.SortOrder ?? category.SortOrder;
                    await cloudCatalog
                        .UpdateCategoryAsync(
                            category.Id,
                            category.Name,
                            sortOrder,
                            category.IsActive,
                            cancellationToken)
                        .ConfigureAwait(false);
                    categoriesPushed++;
                    continue;
                }

                if (!category.IsActive)
                {
                    continue;
                }

                // Local id not in Neon — create a new cloud row (ids are the source of truth).
                var created = await cloudCatalog
                    .AddCategoryAsync(category.Name, category.Id, cancellationToken)
                    .ConfigureAwait(false);
                if (created.Id != category.Id)
                {
                    await localCatalog.RemapCategoryIdAsync(category.Id, created.Id, cancellationToken).ConfigureAwait(false);
                }

                cloudSnapshot.NoteCategory(created);
                categoriesPushed++;
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Reconcile category {CategoryName} ({CategoryId}) failed.", category.Name, category.Id);
            }
        }

        var localProducts = await localCatalog.GetProductsAsync(includeUnavailable: true, cancellationToken)
            .ConfigureAwait(false);
        var productsPushed = 0;
        foreach (var product in localProducts)
        {
            try
            {
                var categoryId = await EnsureCloudCategoryIdAsync(product.CategoryId, cloudSnapshot, cancellationToken)
                    .ConfigureAwait(false);
                var categoryName = cloudSnapshot.CategoryName(categoryId);
                if (cloudSnapshot.ProductIds.Contains(product.Id))
                {
                    await cloudCatalog.UpdateProductAsync(
                            product.Id,
                            categoryId,
                            product.Name,
                            product.Sku,
                            product.DineInUnitPrice,
                            product.TakeawayUnitPrice,
                            product.IsAvailable,
                            categoryName,
                            cancellationToken)
                        .ConfigureAwait(false);
                    productsPushed++;
                    continue;
                }

                // Local product id not in Neon — new item upload (do not merge by name).
                var created = await cloudCatalog.AddProductAsync(
                        categoryId,
                        product.Name,
                        product.Sku,
                        product.DineInUnitPrice,
                        product.TakeawayUnitPrice,
                        product.Id,
                        categoryName,
                        cancellationToken)
                    .ConfigureAwait(false);
                if (created.Id != product.Id)
                {
                    await localCatalog.RemapProductIdAsync(product.Id, created.Id, cancellationToken).ConfigureAwait(false);
                }

                cloudSnapshot.NoteProduct(created);
                productsPushed++;
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Reconcile product {ProductName} ({ProductId}) failed.", product.Name, product.Id);
            }
        }

        if (categoriesPushed > 0 || productsPushed > 0)
        {
            await PullFromCloudAsync(cancellationToken).ConfigureAwait(false);
        }

        logger.LogInformation(
            "Reconciled local menu to Neon ({CategoriesPushed}/{LocalCategories} categories, {ProductsPushed}/{LocalProducts} products).",
            categoriesPushed,
            localCategories.Count,
            productsPushed,
            localProducts.Count);
    }

    private bool ShouldQueueCatalogChanges() =>
        options.Value.UseCloudMenuAndBills
        && !options.Value.UseSampleCatalog;

    private static IEnumerable<Persistence.PendingTransactionRecord> OrderCatalogPending(
        IReadOnlyList<Persistence.PendingTransactionRecord> pending)
    {
        static int Rank(string operationType) => operationType switch
        {
            CatalogSyncOperations.CategoryAdd => 0,
            CatalogSyncOperations.CategoryUpdate => 1,
            CatalogSyncOperations.CategoryDeactivate => 2,
            CatalogSyncOperations.ProductAdd => 3,
            CatalogSyncOperations.ProductUpdate => 4,
            CatalogSyncOperations.ProductAvailability => 5,
            CatalogSyncOperations.ProductDelete => 6,
            _ => 99,
        };

        return pending
            .Where(record => record.OperationType.StartsWith("catalog.", StringComparison.Ordinal))
            .OrderBy(record => Rank(record.OperationType))
            .ThenBy(record => record.CreatedAtUtc);
    }

    private async Task<(HashSet<Guid> PreserveCategoryIds, HashSet<Guid> PreserveProductIds)> BuildPreserveSetsAsync(
        CancellationToken cancellationToken)
    {
        var preserveCategories = new HashSet<Guid>();
        var preserveProducts = new HashSet<Guid>();
        var pending = await localOrderStore.ListUnsyncedPendingAsync(cancellationToken).ConfigureAwait(false);

        foreach (var record in pending)
        {
            switch (record.OperationType)
            {
                case CatalogSyncOperations.CategoryAdd:
                    var categoryAdd = JsonSerializer.Deserialize<PendingCategoryAddPayload>(record.PayloadJson, JsonOptions);
                    if (categoryAdd is not null)
                    {
                        preserveCategories.Add(categoryAdd.LocalCategoryId);
                    }

                    break;
                case CatalogSyncOperations.ProductAdd:
                    var productAdd = JsonSerializer.Deserialize<PendingProductAddPayload>(record.PayloadJson, JsonOptions);
                    if (productAdd is not null)
                    {
                        preserveProducts.Add(productAdd.LocalProductId);
                        preserveCategories.Add(productAdd.CategoryId);
                    }

                    break;
                case CatalogSyncOperations.CategoryUpdate:
                    var categoryUpdate = JsonSerializer.Deserialize<PendingCategoryUpdatePayload>(record.PayloadJson, JsonOptions);
                    if (categoryUpdate is not null)
                    {
                        preserveCategories.Add(categoryUpdate.CategoryId);
                    }

                    break;
                case CatalogSyncOperations.CategoryDeactivate:
                    var categoryDeactivate = JsonSerializer.Deserialize<PendingCategoryDeactivatePayload>(
                        record.PayloadJson,
                        JsonOptions);
                    if (categoryDeactivate is not null)
                    {
                        preserveCategories.Add(categoryDeactivate.CategoryId);
                    }

                    break;
                case CatalogSyncOperations.ProductUpdate:
                case CatalogSyncOperations.ProductAvailability:
                case CatalogSyncOperations.ProductDelete:
                    var productId = ExtractProductId(record);
                    if (productId is not null)
                    {
                        preserveProducts.Add(productId.Value);
                    }

                    break;
            }
        }

        return (preserveCategories, preserveProducts);
    }

    private static Guid? ExtractProductId(Persistence.PendingTransactionRecord record) =>
        record.OperationType switch
        {
            CatalogSyncOperations.ProductUpdate => JsonSerializer
                .Deserialize<PendingProductUpdatePayload>(record.PayloadJson, JsonOptions)?.ProductId,
            CatalogSyncOperations.ProductAvailability => JsonSerializer
                .Deserialize<PendingProductAvailabilityPayload>(record.PayloadJson, JsonOptions)?.ProductId,
            CatalogSyncOperations.ProductDelete => JsonSerializer
                .Deserialize<PendingProductDeletePayload>(record.PayloadJson, JsonOptions)?.ProductId,
            _ => null,
        };

    private async Task<bool> TryPushCategoryAddAsync(
        Persistence.PendingTransactionRecord record,
        CancellationToken cancellationToken)
    {
        var payload = JsonSerializer.Deserialize<PendingCategoryAddPayload>(record.PayloadJson, JsonOptions);
        if (payload is null)
        {
            return false;
        }

        try
        {
            var cloudCategories = await cloudCatalog.GetCategoriesAsync(cancellationToken).ConfigureAwait(false);
            if (cloudCategories.Any(category => category.Id == payload.LocalCategoryId))
            {
                return true;
            }

            var created = await cloudCatalog
                .AddCategoryAsync(payload.Name, payload.LocalCategoryId, cancellationToken)
                .ConfigureAwait(false);
            if (created.Id != payload.LocalCategoryId)
            {
                await localCatalog.RemapCategoryIdAsync(payload.LocalCategoryId, created.Id, cancellationToken)
                    .ConfigureAwait(false);
            }

            return true;
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "catalog.category.add push failed for {CategoryId}.", payload.LocalCategoryId);
            return false;
        }
    }

    private async Task<bool> TryPushCategoryUpdateAsync(
        Persistence.PendingTransactionRecord record,
        CancellationToken cancellationToken)
    {
        var payload = JsonSerializer.Deserialize<PendingCategoryUpdatePayload>(record.PayloadJson, JsonOptions);
        if (payload is null)
        {
            return false;
        }

        try
        {
            var cloudCategoryId = await EnsureCloudCategoryIdForPendingAsync(payload.CategoryId, cancellationToken)
                .ConfigureAwait(false);
            await cloudCatalog
                .UpdateCategoryAsync(
                    cloudCategoryId,
                    payload.Name,
                    sortOrder: null,
                    isActive: true,
                    cancellationToken)
                .ConfigureAwait(false);
            return true;
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "catalog.category.update push failed for {CategoryId}.", payload.CategoryId);
            return false;
        }
    }

    private async Task<bool> TryPushCategoryDeactivateAsync(
        Persistence.PendingTransactionRecord record,
        CancellationToken cancellationToken)
    {
        var payload = JsonSerializer.Deserialize<PendingCategoryDeactivatePayload>(record.PayloadJson, JsonOptions);
        if (payload is null)
        {
            return false;
        }

        try
        {
            var name = payload.Name;
            var sortOrder = payload.SortOrder;
            if (string.IsNullOrWhiteSpace(name) || sortOrder is null)
            {
                var locals = await localCatalog.GetCategoriesAsync(includeInactive: true, cancellationToken)
                    .ConfigureAwait(false);
                var local = locals.FirstOrDefault(category => category.Id == payload.CategoryId);
                if (local is null)
                {
                    return true;
                }

                name = local.Name;
                sortOrder = local.SortOrder;
            }

            return await cloudCatalog
                .TrySetCategoryActiveOnCloudAsync(
                    payload.CategoryId,
                    name,
                    sortOrder.Value,
                    isActive: false,
                    cancellationToken)
                .ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "catalog.category.deactivate push failed for {CategoryId}.", payload.CategoryId);
            return false;
        }
    }

    private async Task<bool> TryPushProductAddAsync(
        Persistence.PendingTransactionRecord record,
        CancellationToken cancellationToken)
    {
        var payload = JsonSerializer.Deserialize<PendingProductAddPayload>(record.PayloadJson, JsonOptions);
        if (payload is null)
        {
            return false;
        }

        try
        {
            var categoryHint = await ResolveCategoryIdForProductAsync(
                    payload.LocalProductId,
                    payload.CategoryId,
                    cancellationToken)
                .ConfigureAwait(false);
            var categoryId = await EnsureCloudCategoryIdForPendingAsync(categoryHint, cancellationToken).ConfigureAwait(false);
            var created = await cloudCatalog.AddProductAsync(
                    categoryId,
                    payload.Name,
                    payload.Sku,
                    payload.DineInUnitPrice,
                    payload.TakeawayUnitPrice,
                    payload.LocalProductId,
                    cancellationToken)
                .ConfigureAwait(false);
            await localCatalog.RemapProductIdAsync(payload.LocalProductId, created.Id, cancellationToken)
                .ConfigureAwait(false);
            return true;
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "catalog.product.add push failed for {ProductId}.", payload.LocalProductId);
            return false;
        }
    }

    private async Task<bool> TryPushProductUpdateAsync(
        Persistence.PendingTransactionRecord record,
        CancellationToken cancellationToken)
    {
        var payload = JsonSerializer.Deserialize<PendingProductUpdatePayload>(record.PayloadJson, JsonOptions);
        if (payload is null)
        {
            return false;
        }

        try
        {
            var categoryHint = await ResolveCategoryIdForProductAsync(
                    payload.ProductId,
                    payload.CategoryId,
                    cancellationToken)
                .ConfigureAwait(false);
            var categoryId = await EnsureCloudCategoryIdForPendingAsync(categoryHint, cancellationToken).ConfigureAwait(false);
            var productId = await EnsureCloudProductIdForUpdateAsync(payload.ProductId, payload, cancellationToken)
                .ConfigureAwait(false);
            if (productId is null)
            {
                return false;
            }

            await cloudCatalog.UpdateProductAsync(
                    productId.Value,
                    categoryId,
                    payload.Name,
                    payload.Sku,
                    payload.DineInUnitPrice,
                    payload.TakeawayUnitPrice,
                    payload.IsAvailable,
                    cancellationToken)
                .ConfigureAwait(false);
            return true;
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "catalog.product.update push failed for {ProductId}.", payload.ProductId);
            return false;
        }
    }

    private async Task<bool> TryPushProductAvailabilityAsync(
        Persistence.PendingTransactionRecord record,
        CancellationToken cancellationToken)
    {
        var payload = JsonSerializer.Deserialize<PendingProductAvailabilityPayload>(record.PayloadJson, JsonOptions);
        if (payload is null)
        {
            return false;
        }

        try
        {
            await cloudCatalog.SetProductAvailabilityAsync(payload.ProductId, payload.IsAvailable, cancellationToken)
                .ConfigureAwait(false);
            return true;
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "catalog.product.availability push failed for {ProductId}.", payload.ProductId);
            return false;
        }
    }

    private async Task<bool> TryPushProductDeleteAsync(
        Persistence.PendingTransactionRecord record,
        CancellationToken cancellationToken)
    {
        var payload = JsonSerializer.Deserialize<PendingProductDeletePayload>(record.PayloadJson, JsonOptions);
        if (payload is null)
        {
            return false;
        }

        try
        {
            await cloudCatalog.RemoveProductAsync(payload.ProductId, cancellationToken).ConfigureAwait(false);
            return true;
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "catalog.product.delete push failed for {ProductId}.", payload.ProductId);
            return false;
        }
    }

    private async Task<Guid> ResolveCategoryIdForProductAsync(
        Guid productIdHint,
        Guid payloadCategoryId,
        CancellationToken cancellationToken)
    {
        var products = await localCatalog.GetProductsAsync(includeUnavailable: true, cancellationToken).ConfigureAwait(false);
        var local = products.FirstOrDefault(product => product.Id == productIdHint);
        return local?.CategoryId ?? payloadCategoryId;
    }

    private async Task<Guid> EnsureCloudCategoryIdForPendingAsync(
        Guid localCategoryId,
        CancellationToken cancellationToken)
    {
        var categories = await cloudCatalog.GetCategoriesAsync(cancellationToken).ConfigureAwait(false);
        var snapshot = new CloudMenuSnapshot(categories, []);
        return await EnsureCloudCategoryIdAsync(localCategoryId, snapshot, cancellationToken).ConfigureAwait(false);
    }

    private async Task<Guid> EnsureCloudCategoryIdAsync(
        Guid localCategoryId,
        CloudMenuSnapshot cloudSnapshot,
        CancellationToken cancellationToken)
    {
        if (cloudSnapshot.CategoryIds.Contains(localCategoryId))
        {
            return localCategoryId;
        }

        var localCategories = await localCatalog.GetCategoriesAsync(includeInactive: true, cancellationToken)
            .ConfigureAwait(false);
        var local = localCategories.FirstOrDefault(category => category.Id == localCategoryId);
        if (local is null)
        {
            return localCategoryId;
        }

        var created = await cloudCatalog.AddCategoryAsync(local.Name, localCategoryId, cancellationToken)
            .ConfigureAwait(false);
        if (created.Id != localCategoryId)
        {
            await localCatalog.RemapCategoryIdAsync(localCategoryId, created.Id, cancellationToken).ConfigureAwait(false);
        }

        cloudSnapshot.NoteCategory(created);
        return created.Id;
    }

    private sealed class CloudMenuSnapshot
    {
        private readonly List<CategoryItem> _categories;
        private readonly Dictionary<Guid, CategoryItem> _categoryById;

        public CloudMenuSnapshot(IReadOnlyList<CategoryItem> categories, IReadOnlyList<ProductItem> products)
        {
            _categories = categories.ToList();
            _categoryById = _categories.ToDictionary(category => category.Id);
            CategoryIds = _categoryById.Keys.ToHashSet();
            ProductIds = products.Select(product => product.Id).ToHashSet();
        }

        public HashSet<Guid> CategoryIds { get; }

        public HashSet<Guid> ProductIds { get; }

        public CategoryItem? FindCategory(Guid categoryId) =>
            _categoryById.GetValueOrDefault(categoryId);

        public string CategoryName(Guid categoryId) =>
            _categoryById.GetValueOrDefault(categoryId)?.Name ?? "Menu";

        public void NoteCategory(CategoryItem category)
        {
            if (!_categoryById.ContainsKey(category.Id))
            {
                _categories.Add(category);
                _categoryById[category.Id] = category;
                CategoryIds.Add(category.Id);
            }
        }

        public void NoteProduct(ProductItem product) => ProductIds.Add(product.Id);
    }

    private async Task<Guid?> EnsureCloudProductIdForUpdateAsync(
        Guid localProductId,
        PendingProductUpdatePayload payload,
        CancellationToken cancellationToken)
    {
        var cloudProducts = await cloudCatalog
            .GetProductsAsync(includeUnavailable: true, categoriesCache: null, cancellationToken)
            .ConfigureAwait(false);
        if (cloudProducts.Any(product => product.Id == localProductId))
        {
            return localProductId;
        }

        var categoryId = await EnsureCloudCategoryIdForPendingAsync(payload.CategoryId, cancellationToken)
            .ConfigureAwait(false);
        var created = await cloudCatalog.AddProductAsync(
                categoryId,
                payload.Name,
                payload.Sku,
                payload.DineInUnitPrice,
                payload.TakeawayUnitPrice,
                localProductId,
                cancellationToken)
            .ConfigureAwait(false);
        await localCatalog.RemapProductIdAsync(localProductId, created.Id, cancellationToken).ConfigureAwait(false);
        return created.Id;
    }

    public async Task<int> CleanDuplicateCategoriesAsync(CancellationToken cancellationToken = default)
    {
        if (!ShouldQueueCatalogChanges())
        {
            return await localCatalog.ConsolidateDuplicateCategoriesAsync(cancellationToken).ConfigureAwait(false);
        }

        if (!await sessionBootstrap.EnsureSignedInAsync(cancellationToken).ConfigureAwait(false))
        {
            return 0;
        }

        var mergedLocally = await localCatalog.ConsolidateDuplicateCategoriesAsync(cancellationToken)
            .ConfigureAwait(false);
        var mergedOnCloud = await ConsolidateCloudDuplicateCategoriesAsync(cancellationToken).ConfigureAwait(false);
        await PushInactiveCategoriesToCloudAsync(cancellationToken).ConfigureAwait(false);
        await DrainPendingAsync(cancellationToken).ConfigureAwait(false);
        await ReconcileLocalToCloudAsync(drainPendingFirst: false, cancellationToken).ConfigureAwait(false);
        await PullFromCloudAsync(cancellationToken).ConfigureAwait(false);

        var total = mergedLocally + mergedOnCloud;
        if (total > 0)
        {
            logger.LogInformation(
                "Catalog duplicate cleanup: {LocalMerged} local and {CloudMerged} Neon categories merged/deactivated.",
                mergedLocally,
                mergedOnCloud);
        }

        return total;
    }

    private async Task<int> ConsolidateCloudDuplicateCategoriesAsync(CancellationToken cancellationToken)
    {
        IReadOnlyList<CategoryItem> cloudCategories;
        IReadOnlyList<ProductItem> cloudProducts;
        try
        {
            cloudCategories = await cloudCatalog.GetCategoriesAsync(cancellationToken).ConfigureAwait(false);
            cloudProducts = await cloudCatalog.GetProductsAsync(
                    includeUnavailable: true,
                    categoriesCache: cloudCategories,
                    cancellationToken: cancellationToken)
                .ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Cloud duplicate cleanup skipped — could not load Neon menu.");
            return 0;
        }

        var deactivated = 0;
        foreach (var group in cloudCategories
                     .Where(category => category.IsActive)
                     .GroupBy(category => category.Name.Trim(), StringComparer.OrdinalIgnoreCase)
                     .Where(group => group.Count() > 1))
        {
            var members = group.ToList();
            var canonical = members
                .OrderByDescending(category => cloudProducts.Count(product => product.CategoryId == category.Id))
                .ThenBy(category => category.SortOrder)
                .ThenBy(category => category.Id)
                .First();

            foreach (var duplicate in members.Where(category => category.Id != canonical.Id))
            {
                foreach (var product in cloudProducts.Where(product => product.CategoryId == duplicate.Id).ToList())
                {
                    try
                    {
                        await cloudCatalog.UpdateProductAsync(
                                product.Id,
                                canonical.Id,
                                product.Name,
                                product.Sku,
                                product.DineInUnitPrice,
                                product.TakeawayUnitPrice,
                                product.IsAvailable,
                                canonical.Name,
                                cancellationToken)
                            .ConfigureAwait(false);
                    }
                    catch (Exception ex)
                    {
                        logger.LogWarning(
                            ex,
                            "Could not move product {ProductId} off duplicate category {CategoryId}.",
                            product.Id,
                            duplicate.Id);
                    }
                }

                if (await cloudCatalog.TrySetCategoryActiveOnCloudAsync(
                            duplicate.Id,
                            duplicate.Name,
                            duplicate.SortOrder,
                            isActive: false,
                            cancellationToken)
                        .ConfigureAwait(false))
                {
                    deactivated++;
                }
            }
        }

        return deactivated;
    }

    private async Task PushInactiveCategoriesToCloudAsync(CancellationToken cancellationToken)
    {
        IReadOnlyList<CategoryItem> localCategories;
        try
        {
            localCategories = await localCatalog.GetCategoriesAsync(includeInactive: true, cancellationToken)
                .ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Push inactive categories skipped — local catalog unavailable.");
            return;
        }

        foreach (var category in localCategories.Where(category => !category.IsActive))
        {
            try
            {
                await cloudCatalog.TrySetCategoryActiveOnCloudAsync(
                        category.Id,
                        category.Name,
                        category.SortOrder,
                        isActive: false,
                        cancellationToken)
                    .ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Could not deactivate category {CategoryId} in Neon.", category.Id);
            }
        }
    }
}