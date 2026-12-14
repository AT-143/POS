using RestaurantPOS.Desktop.Models;

namespace RestaurantPOS.Desktop.Services;

public interface IMenuCatalogExcelService
{
    Task ExportToFileAsync(string filePath, CancellationToken cancellationToken = default);

    Task<MenuBulkImportResult> ImportFromFileAsync(string filePath, CancellationToken cancellationToken = default);
}