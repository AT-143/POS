using Microsoft.Extensions.Options;
using RestaurantPOS.Client.Configuration;
using RestaurantPOS.Client.Models;
using RestaurantPOS.Gst;
using RestaurantPOS.Gst.Models;

namespace RestaurantPOS.Client.Services;

public interface IGstBillComposer
{
    GstTaxSnapshot Calculate(IEnumerable<CartLineItem> lines, decimal discountAmount);
}

public sealed class GstBillComposer(IOptions<MobileClientOptions> options) : IGstBillComposer
{
    public GstTaxSnapshot Calculate(IEnumerable<CartLineItem> lines, decimal discountAmount)
    {
        var mobile = options.Value;
        Enum.TryParse<GstRegistrationStatus>(mobile.GstRegistrationStatus, true, out var registration);

        return IndianGstCalculator.Calculate(new GstBillCalculationRequest
        {
            InvoiceDiscountAmount = discountAmount,
            PlaceOfSupplyStateCode = mobile.PlaceOfSupplyStateCode,
            Business = new GstBusinessSettings
            {
                RegistrationStatus = registration,
                Gstin = mobile.Gstin,
                BranchStateCode = mobile.BranchStateCode,
                DiscountAllocatesBeforeTax = mobile.DiscountAllocatesBeforeTax,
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