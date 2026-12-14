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

        return IndianGstCalculator.Calculate(new GstBillCalculationRequest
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
    }
}