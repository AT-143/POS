using RestaurantPOS.Contracts.Catalog;
using RestaurantPOS.Contracts.Gst;
using RestaurantPOS.Domain.Entities.Billing;
using RestaurantPOS.Domain.Entities.Catalog;
using RestaurantPOS.Gst.Models;
using DomGstRegistrationStatus = RestaurantPOS.Domain.Enums.GstRegistrationStatus;
using DomGstTaxRegime = RestaurantPOS.Domain.Enums.GstTaxRegime;
using DomGstSupplyCategory = RestaurantPOS.Domain.Enums.GstSupplyCategory;
using GstBusiness = RestaurantPOS.Gst.Models.GstBusinessSettings;
using GstSupply = RestaurantPOS.Gst.Models.GstSupplyCategory;
using GstRegistration = RestaurantPOS.Gst.Models.GstRegistrationStatus;
using GstRegime = RestaurantPOS.Gst.Models.GstTaxRegime;

namespace RestaurantPOS.Infrastructure.Services.Gst;

public static class GstMapping
{
    public static ProductDto ToProductDto(Product product)
    {
        var tax = product.TaxClassification;
        var takeaway = product.TakeawayBasePrice > 0 ? product.TakeawayBasePrice : product.BasePrice;
        var dineIn = product.DineInBasePrice > 0 ? product.DineInBasePrice : product.BasePrice;
        return new ProductDto(
            product.Id,
            product.CategoryId,
            product.Name,
            product.Sku,
            takeaway,
            dineIn,
            takeaway,
            product.IsActive,
            product.TaxClassificationId,
            product.HsnSac ?? tax?.DefaultHsnSac,
            tax?.Code,
            tax?.SupplyCategory.ToString(),
            tax?.CgstRate ?? 0,
            tax?.SgstRate ?? 0,
            tax?.IgstRate ?? 0,
            tax?.CessRate ?? 0,
            tax?.IsInclusive ?? false);
    }

    public static BranchGstSettingsDto ToDto(BranchGstSettings settings) =>
        new(
            settings.Id,
            settings.RegistrationStatus.ToString(),
            settings.Gstin,
            settings.TaxRegime.ToString(),
            settings.BranchStateCode,
            settings.DiscountAllocatesBeforeTax,
            settings.DefaultDocumentType.ToString(),
            settings.LegalBusinessName,
            settings.TradeName,
            settings.RegisteredAddress);

    public static GstBusiness ToBusinessSettings(BranchGstSettings settings) =>
        new()
        {
            RegistrationStatus = MapRegistration(settings.RegistrationStatus),
            Gstin = settings.Gstin,
            TaxRegime = MapRegime(settings.TaxRegime),
            BranchStateCode = settings.BranchStateCode,
            DiscountAllocatesBeforeTax = settings.DiscountAllocatesBeforeTax,
        };

    public static GstBillLineInput ToLine(GstBillLineRequestDto dto) =>
        new()
        {
            LineId = dto.LineId ?? Guid.NewGuid(),
            ProductId = dto.ProductId,
            ProductName = dto.ProductName,
            Quantity = dto.Quantity,
            UnitPrice = dto.UnitPrice,
            TaxProfile = new GstProductTaxProfile
            {
                ClassificationId = dto.TaxClassificationId,
                ClassificationCode = dto.ClassificationCode,
                SupplyCategory = ParseSupply(dto.SupplyCategory),
                HsnSac = dto.HsnSac,
                CgstRate = dto.CgstRate,
                SgstRate = dto.SgstRate,
                IgstRate = dto.IgstRate,
                CessRate = dto.CessRate,
                IsInclusive = dto.IsInclusive,
            },
        };

    public static GstSupply ParseSupply(string? value) =>
        Enum.TryParse<DomGstSupplyCategory>(value, out var domain)
            ? domain switch
            {
                DomGstSupplyCategory.Exempt => GstSupply.Exempt,
                DomGstSupplyCategory.NilRated => GstSupply.NilRated,
                DomGstSupplyCategory.ZeroRated => GstSupply.ZeroRated,
                _ => GstSupply.Taxable,
            }
            : GstSupply.Taxable;

    private static GstRegistration MapRegistration(DomGstRegistrationStatus value) =>
        Enum.TryParse<GstRegistration>(value.ToString(), out var parsed)
            ? parsed
            : GstRegistration.Regular;

    private static GstRegime MapRegime(DomGstTaxRegime value) =>
        Enum.TryParse<GstRegime>(value.ToString(), out var parsed)
            ? parsed
            : GstRegime.Regular;
}