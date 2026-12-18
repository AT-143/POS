namespace RestaurantPOS.Contracts.Catalog;

public static class ProductSkuRules
{
    public const string AutoPrefix = "ITM-";

    public static string? Normalize(string? sku) =>
        string.IsNullOrWhiteSpace(sku) ? null : sku.Trim();

    /// <summary>Stable system SKU for a menu item when none is provided (unique per product id).</summary>
    public static string GenerateForProduct(Guid productId) =>
        AutoPrefix + productId.ToString("N")[..10].ToUpperInvariant();

    public static string Resolve(string? sku, Guid productId) =>
        Normalize(sku) ?? GenerateForProduct(productId);
}