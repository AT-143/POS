using RestaurantPOS.Client.Models;

namespace RestaurantPOS.Client.Services;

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
        new() { Id = Guid.Parse("c1000001-0001-0001-0001-000000000001"), CategoryId = MainsId, CategoryName = "Mains", Name = "Masala Dosa", Sku = "DOSA-01", UnitPrice = 120, TaxProfile = SampleGstCatalog.Gst5Inclusive },
        new() { Id = Guid.Parse("c1000001-0001-0001-0001-000000000002"), CategoryId = MainsId, CategoryName = "Mains", Name = "Paneer Butter Masala", Sku = "PBM-01", UnitPrice = 240 },
        new() { Id = Guid.Parse("c1000001-0001-0001-0001-000000000003"), CategoryId = MainsId, CategoryName = "Mains", Name = "Veg Biryani", Sku = "BIR-01", UnitPrice = 180 },
        new() { Id = Guid.Parse("c1000001-0001-0001-0001-000000000004"), CategoryId = DrinksId, CategoryName = "Drinks", Name = "Masala Chai", Sku = "TEA-01", UnitPrice = 30, TaxProfile = SampleGstCatalog.Exempt },
        new() { Id = Guid.Parse("c1000001-0001-0001-0001-000000000005"), CategoryId = DrinksId, CategoryName = "Drinks", Name = "Cold Coffee", Sku = "CCF-01", UnitPrice = 90 },
        new() { Id = Guid.Parse("c1000001-0001-0001-0001-000000000006"), CategoryId = DessertsId, CategoryName = "Sweets", Name = "Gulab Jamun", Sku = "DES-01", UnitPrice = 70 },
    ];
}