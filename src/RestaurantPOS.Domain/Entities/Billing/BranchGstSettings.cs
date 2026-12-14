using RestaurantPOS.Domain.Common;
using RestaurantPOS.Domain.Enums;

namespace RestaurantPOS.Domain.Entities.Billing;

public sealed class BranchGstSettings : BranchScopedEntity
{
    public GstRegistrationStatus RegistrationStatus { get; set; } = GstRegistrationStatus.Regular;

    public string? Gstin { get; set; }

    public GstTaxRegime TaxRegime { get; set; } = GstTaxRegime.Regular;

    public string BranchStateCode { get; set; } = "27";

    public bool DiscountAllocatesBeforeTax { get; set; } = true;

    public GstInvoiceDocumentType DefaultDocumentType { get; set; } = GstInvoiceDocumentType.TaxInvoice;

    public string LegalBusinessName { get; set; } = string.Empty;

    public string? TradeName { get; set; }

    public string? RegisteredAddress { get; set; }
}