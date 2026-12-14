using RestaurantPOS.Desktop.Models;
using RestaurantPOS.Gst.Models;

namespace RestaurantPOS.Desktop.Services;

public static class SampleCatalogService
{
    public static readonly Guid MainsId = Guid.Parse("a1000001-0001-0001-0001-000000000001");
    public static readonly Guid DrinksId = Guid.Parse("a1000001-0001-0001-0001-000000000002");
    public static readonly Guid DessertsId = Guid.Parse("a1000001-0001-0001-0001-000000000003");

    public static IReadOnlyList<CategoryItem> GetCategories() =>
    [
        new() { Id = MainsId, Name = "Mains", SortOrder = 1 },
        new() { Id = DrinksId, Name = "Drinks", SortOrder = 2 },
        new() { Id = DessertsId, Name = "Sweets", SortOrder = 3 },
        new() { Id = Guid.Parse("a1000001-0001-0001-0001-000000000004"), Name = "Combos", SortOrder = 4 },
    ];

    public static IReadOnlyList<ProductItem> GetProducts() =>
    [
        Product("Masala Dosa", MainsId, "Mains", "DOSA-01", dine: 130, takeaway: 120, SampleGstCatalog.Gst5Inclusive),
        Product("Paneer Butter Masala", MainsId, "Mains", "PBM-01", dine: 260, takeaway: 240),
        Product("Veg Biryani", MainsId, "Mains", "BIR-01", dine: 200, takeaway: 180),
        Product("Chicken Curry", MainsId, "Mains", "CHK-01", dine: 280, takeaway: 260),
        Product("Masala Chai", DrinksId, "Drinks", "TEA-01", dine: 35, takeaway: 30, SampleGstCatalog.Exempt),
        Product("Cold Coffee", DrinksId, "Drinks", "CCF-01", dine: 100, takeaway: 90),
        Product("Fresh Lime Soda", DrinksId, "Drinks", "LIM-01", dine: 70, takeaway: 60),
        Product("Gulab Jamun", DessertsId, "Sweets", "DES-01", dine: 80, takeaway: 70),
        Product("Ice Cream Scoop", DessertsId, "Sweets", "DES-02", dine: 90, takeaway: 80),
    ];

    private static ProductItem Product(
        string name,
        Guid categoryId,
        string categoryName,
        string sku,
        decimal dine,
        decimal takeaway,
        GstProductTaxProfile? tax = null) =>
        new()
        {
            Id = Guid.NewGuid(),
            CategoryId = categoryId,
            CategoryName = categoryName,
            Name = name,
            Sku = sku,
            DineInUnitPrice = dine,
            TakeawayUnitPrice = takeaway,
            UnitPrice = takeaway,
            TaxProfile = tax ?? SampleGstCatalog.DefaultTaxProfile,
        };
}