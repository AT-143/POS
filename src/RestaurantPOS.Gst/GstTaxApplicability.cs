using RestaurantPOS.Gst.Models;

namespace RestaurantPOS.Gst;

/// <summary>Determines jurisdiction and whether statutory tax is collected on the bill.</summary>
public static class GstTaxApplicability
{
    public static GstJurisdictionMode ResolveJurisdiction(string branchStateCode, string placeOfSupplyStateCode)
    {
        var branch = NormalizeStateCode(branchStateCode);
        var pos = NormalizeStateCode(placeOfSupplyStateCode);
        return string.Equals(branch, pos, StringComparison.Ordinal)
            ? GstJurisdictionMode.IntraState
            : GstJurisdictionMode.InterState;
    }

    public static GstInvoiceDocumentType ResolveDocumentType(
        GstBusinessSettings business,
        IReadOnlyList<GstBillLineInput> lines)
    {
        if (business.RegistrationStatus is GstRegistrationStatus.Unregistered)
        {
            return GstInvoiceDocumentType.BillOfSupply;
        }

        if (business.RegistrationStatus is GstRegistrationStatus.Composition
            || business.TaxRegime is GstTaxRegime.Composition)
        {
            return GstInvoiceDocumentType.BillOfSupply;
        }

        var allNonTaxable = lines.All(line => !IsCollectibleSupply(line.TaxProfile.SupplyCategory));
        return allNonTaxable
            ? GstInvoiceDocumentType.BillOfSupply
            : GstInvoiceDocumentType.TaxInvoice;
    }

    public static bool ShouldCollectTax(GstBusinessSettings business, GstSupplyCategory supplyCategory)
    {
        if (!IsCollectibleSupply(supplyCategory))
        {
            return false;
        }

        return business.RegistrationStatus is GstRegistrationStatus.Regular
               && business.TaxRegime is GstTaxRegime.Regular;
    }

    public static bool IsCollectibleSupply(GstSupplyCategory category) =>
        category is GstSupplyCategory.Taxable;

    public static (decimal Cgst, decimal Sgst, decimal Igst, decimal Cess) EffectiveRates(
        GstBusinessSettings business,
        GstProductTaxProfile profile,
        GstJurisdictionMode jurisdiction)
    {
        if (!ShouldCollectTax(business, profile.SupplyCategory))
        {
            return (0, 0, 0, 0);
        }

        if (jurisdiction is GstJurisdictionMode.IntraState)
        {
            return (profile.CgstRate, profile.SgstRate, 0, profile.CessRate);
        }

        return (0, 0, profile.IgstRate, profile.CessRate);
    }

    private static string NormalizeStateCode(string code) =>
        (code ?? string.Empty).Trim().PadLeft(2, '0');
}