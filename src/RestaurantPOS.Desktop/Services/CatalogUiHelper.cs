using RestaurantPOS.Desktop.Models;

namespace RestaurantPOS.Desktop.Services;

internal static class CatalogUiHelper
{
    /// <summary>Active categories plus any category referenced by an available product (keeps billing and operations in sync).</summary>
    public static IReadOnlyList<CategoryItem> MergeCategoriesForDisplay(
        IReadOnlyList<CategoryItem> categories,
        IReadOnlyList<ProductItem> products,
        bool includeInactiveProductCategories = false)
    {
        var byId = categories.ToDictionary(category => category.Id, category => category);
        var productQuery = includeInactiveProductCategories
            ? products
            : products.Where(product => product.IsAvailable);
        foreach (var product in productQuery)
        {
            if (byId.ContainsKey(product.CategoryId))
            {
                continue;
            }

            if (string.IsNullOrWhiteSpace(product.CategoryName))
            {
                continue;
            }

            byId[product.CategoryId] = new CategoryItem
            {
                Id = product.CategoryId,
                Name = product.CategoryName,
                SortOrder = 999,
                IsActive = true,
            };
        }

        return byId.Values
            .Where(category => category.IsActive)
            .OrderBy(category => category.SortOrder)
            .ThenBy(category => category.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }
}