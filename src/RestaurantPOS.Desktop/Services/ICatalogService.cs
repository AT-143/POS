using RestaurantPOS.Desktop.Models;

namespace RestaurantPOS.Desktop.Services;

public interface ICatalogService
{
    Task<IReadOnlyList<CategoryItem>> GetCategoriesAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ProductItem>> GetProductsAsync(CancellationToken cancellationToken = default);
}