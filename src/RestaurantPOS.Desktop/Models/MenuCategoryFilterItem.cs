namespace RestaurantPOS.Desktop.Models;

public sealed class MenuCategoryFilterItem
{
    public Guid? CategoryId { get; init; }

    public required string Name { get; init; }

    public static MenuCategoryFilterItem All { get; } = new() { Name = "All categories" };

    public static MenuCategoryFilterItem FromCategory(CategoryItem category) =>
        new() { CategoryId = category.Id, Name = category.Name };
}