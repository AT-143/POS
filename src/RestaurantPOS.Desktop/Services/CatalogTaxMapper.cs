using RestaurantPOS.Contracts.Catalog;
using RestaurantPOS.Desktop.Models;
using RestaurantPOS.Gst.Models;

namespace RestaurantPOS.Desktop.Services;

internal static class CatalogTaxMapper
{
    public static GstProductTaxProfile FromDto(ProductDto dto) =>
        new()
        {
            ClassificationId = dto.TaxClassificationId ?? SampleGstCatalog.Gst5Id,
            ClassificationCode = dto.TaxClassificationCode ?? "GST5",
            HsnSac = dto.HsnSac ?? "996331",
            CgstRate = dto.CgstRate,
            SgstRate = dto.SgstRate,
            IgstRate = dto.IgstRate,
            CessRate = dto.CessRate,
            IsInclusive = dto.IsTaxInclusive,
            SupplyCategory = ParseSupply(dto.SupplyCategory),
        };

    private static GstSupplyCategory ParseSupply(string? value) =>
        Enum.TryParse<GstSupplyCategory>(value, out var parsed) ? parsed : GstSupplyCategory.Taxable;
}