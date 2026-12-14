namespace RestaurantPOS.Desktop.Models;

public sealed class CategoryItem
{
    public Guid Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public int SortOrder { get; init; }

    public bool IsActive { get; init; } = true;
}