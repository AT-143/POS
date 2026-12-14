namespace RestaurantPOS.Desktop.Models;

public static class MenuPricing
{
    /// <summary>Table service or counter dine-in order uses dine-in list prices.</summary>
    public static bool UseDineInPrices(bool isTableService, PosOrderType orderType) =>
        isTableService || orderType == PosOrderType.DineIn;

    public static decimal ResolveUnitPrice(ProductItem product, bool useDineIn) =>
        useDineIn ? product.DineInUnitPrice : product.TakeawayUnitPrice;
}