using Microsoft.Extensions.Options;
using RestaurantPOS.Desktop.Configuration;
using RestaurantPOS.Desktop.Models;
using RestaurantPOS.Gst;
using RestaurantPOS.Gst.Models;

namespace RestaurantPOS.Desktop.Services;

public interface IGstBillComposer
{
    GstTaxSnapshot Calculate(IEnumerable<CartLineItem> lines, decimal discountAmount);

    GstTaxSnapshot Calculate(IEnumerable<CartLineItem> lines, decimal discountAmount, bool applyGst);

    GstTaxSnapshot Calculate(
        IEnumerable<CartLineItem> lines,
        decimal discountAmount,
        bool applyGst,
        bool forceRegisteredGst);
}

public sealed class GstBillComposer(
    IOptions<DesktopOptions> options,
    ICounterGstSettings counterGst) : IGstBillComposer
{
    public GstTaxSnapshot Calculate(IEnumerable<CartLineItem> lines, decimal discountAmount) =>
        Calculate(lines, discountAmount, counterGst.IsGstEnabled);

    public GstTaxSnapshot Calculate(IEnumerable<CartLineItem> lines, decimal discountAmount, bool applyGst) =>
        Calculate(lines, discountAmount, applyGst, forceRegisteredGst: false);

    public GstTaxSnapshot Calculate(
        IEnumerable<CartLineItem> lines,
        decimal discountAmount,
        bool applyGst,
        bool forceRegisteredGst)
    {
        var desktop = options.Value;
        Enum.TryParse<GstRegistrationStatus>(desktop.GstRegistrationStatus, true, out var registration);
        if (!applyGst)
        {
            registration = GstRegistrationStatus.Unregistered;
        }
        else if (!forceRegisteredGst && !counterGst.IsGstEnabled)
        {
            registration = GstRegistrationStatus.Unregistered;
        }

        var snapshot = IndianGstCalculator.Calculate(new GstBillCalculationRequest
        {
            InvoiceDiscountAmount = discountAmount,
            PlaceOfSupplyStateCode = desktop.PlaceOfSupplyStateCode,
            Business = new GstBusinessSettings
            {
                RegistrationStatus = registration,
                Gstin = desktop.Gstin,
                BranchStateCode = desktop.BranchStateCode,
                DiscountAllocatesBeforeTax = desktop.DiscountAllocatesBeforeTax,
            },
            Lines = lines.Select(line => new GstBillLineInput
            {
                LineId = line.Id,
                ProductId = line.ProductId,
                ProductName = line.ProductName,
                Quantity = line.Quantity,
                UnitPrice = line.UnitPrice,
                TaxProfile = line.TaxProfile,
            }).ToList(),
        });

        return ApplyRupeeRoundOff(snapshot);
    }

    private static GstTaxSnapshot ApplyRupeeRoundOff(GstTaxSnapshot snapshot)
    {
        var (payable, roundOff) = IndianMoney.RoundBillToRupee(snapshot.GrandTotal);
        if (roundOff == 0)
        {
            return snapshot;
        }

        return new GstTaxSnapshot
        {
            SchemaVersion = snapshot.SchemaVersion,
            CalculatedAtUtc = snapshot.CalculatedAtUtc,
            DocumentType = snapshot.DocumentType,
            JurisdictionMode = snapshot.JurisdictionMode,
            Gstin = snapshot.Gstin,
            BranchStateCode = snapshot.BranchStateCode,
            PlaceOfSupplyStateCode = snapshot.PlaceOfSupplyStateCode,
            SubtotalBeforeDiscount = snapshot.SubtotalBeforeDiscount,
            DiscountTotal = snapshot.DiscountTotal,
            TaxableValueTotal = snapshot.TaxableValueTotal,
            CgstTotal = snapshot.CgstTotal,
            SgstTotal = snapshot.SgstTotal,
            IgstTotal = snapshot.IgstTotal,
            CessTotal = snapshot.CessTotal,
            TaxTotal = snapshot.TaxTotal,
            GrandTotal = payable,
            RoundOffAmount = roundOff,
            DiscountAllocatedBeforeTax = snapshot.DiscountAllocatedBeforeTax,
            Lines = snapshot.Lines,
        };
    }
}