using Microsoft.Extensions.Options;
using RestaurantPOS.Desktop.Configuration;
using RestaurantPOS.Desktop.Models;
using RestaurantPOS.Gst.Models;
using RestaurantPOS.Invoicing.Rendering;

namespace RestaurantPOS.Desktop.Services;

public interface IBillPreviewService
{
    string BuildInvoicePreview(
        string billNumber,
        string? tokenNumber,
        string? customerName,
        string cashierName,
        string orderType,
        IEnumerable<CartLineItem> lines,
        GstTaxSnapshot taxSnapshot,
        bool? showGstBreakdown = null,
        string? paymentMethod = null,
        decimal? cashReceived = null,
        decimal? changeReturned = null);
}

public sealed class BillPreviewService(
    IOptions<DesktopOptions> options,
    IDesktopLocalSettingsStore localSettings,
    ICounterGstSettings counterGst) : IBillPreviewService
{
    public string BuildInvoicePreview(
        string billNumber,
        string? tokenNumber,
        string? customerName,
        string cashierName,
        string orderType,
        IEnumerable<CartLineItem> lines,
        GstTaxSnapshot taxSnapshot,
        bool? showGstBreakdown = null,
        string? paymentMethod = null,
        decimal? cashReceived = null,
        decimal? changeReturned = null)
    {
        _ = lines;
        var desktop = options.Value;
        var showGst = showGstBreakdown ?? counterGst.IsGstEnabled;
        return ThermalRestaurantBillPreviewBuilder.Build(new ThermalRestaurantBillPreviewBuilder.Request
        {
            RestaurantName = desktop.RestaurantDisplayName,
            Address = desktop.RestaurantAddress,
            Gstin = desktop.Gstin,
            CustomerName = customerName,
            OrderType = orderType,
            CashierName = cashierName,
            BillNumber = billNumber,
            TokenNumber = tokenNumber,
            TaxSnapshot = taxSnapshot,
            PaperWidthMm = localSettings.Current.BillPaperWidthMm,
            ShowTaxBreakdown = showGst,
            PaymentMethod = paymentMethod,
            CashReceived = cashReceived,
            ChangeReturned = changeReturned,
        });
    }
}