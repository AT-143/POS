using RestaurantPOS.Desktop.Models;
using RestaurantPOS.Invoicing.Rendering;

namespace RestaurantPOS.Desktop.Services;

public interface IKotPreviewService
{
    string BuildKotPreview(
        string ticketNumber,
        string billNumber,
        string? tokenNumber,
        string orderType,
        IEnumerable<CartLineItem> lines,
        bool isIncremental = false);
}

public sealed class KotPreviewService(IDesktopLocalSettingsStore localSettings) : IKotPreviewService
{
    public string BuildKotPreview(
        string ticketNumber,
        string billNumber,
        string? tokenNumber,
        string orderType,
        IEnumerable<CartLineItem> lines,
        bool isIncremental = false)
    {
        _ = ticketNumber;
        _ = isIncremental;
        return ThermalCounterKotBlockBuilder.Build(new ThermalCounterKotBlockBuilder.Request
        {
            OrderType = orderType,
            TokenNumber = tokenNumber,
            BillNumber = billNumber,
            PaperWidthMm = localSettings.Current.BillPaperWidthMm,
            Lines = lines.Select(line => new ThermalCounterKotBlockBuilder.Line
            {
                ItemName = line.ProductName,
                Quantity = line.Quantity,
                Notes = line.Notes,
            }).ToList(),
        });
    }
}