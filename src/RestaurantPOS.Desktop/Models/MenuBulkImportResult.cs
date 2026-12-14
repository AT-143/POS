namespace RestaurantPOS.Desktop.Models;

public sealed class MenuBulkImportResult
{
    public int CategoriesCreated { get; init; }

    public int ItemsCreated { get; init; }

    public int ItemsUpdated { get; init; }

    public int RowsSkipped { get; init; }

    public IReadOnlyList<string> Errors { get; init; } = [];

    public bool Success => Errors.Count == 0;
}