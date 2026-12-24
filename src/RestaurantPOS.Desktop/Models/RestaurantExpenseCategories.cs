namespace RestaurantPOS.Desktop.Models;

/// <summary>Typical restaurant operating expense groups (India-focused naming).</summary>
public static class RestaurantExpenseCategories
{
    public static IReadOnlyList<string> All { get; } =
    [
        "Raw groceries & vegetables",
        "Rice, flour & staples",
        "Spices & masalas",
        "Meat, fish & poultry",
        "Dairy & bakery",
        "Oils & cooking fuel",
        "LPG / gas cylinder",
        "Packaging & disposables",
        "Kitchen supplies & utensils",
        "Cleaning & housekeeping",
        "Staff wages & tips",
        "Delivery & transport",
        "Rent",
        "Electricity & water",
        "Repairs & maintenance",
        "Marketing & discounts",
        "Licenses & compliance",
        "Other",
    ];
}