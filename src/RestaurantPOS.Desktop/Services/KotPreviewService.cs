using RestaurantPOS.Desktop.Models;
using RestaurantPOS.Printing.Models;
using RestaurantPOS.Printing.Rendering;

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

public sealed class KotPreviewService : IKotPreviewService
{
    public string BuildKotPreview(
        string ticketNumber,
        string billNumber,
        string? tokenNumber,
        string orderType,
        IEnumerable<CartLineItem> lines,
        bool isIncremental = false)
    {
        var document = new KotPrintDocument
        {
            TicketNumber = ticketNumber,
            OrderNumber = billNumber,
            TokenNumber = tokenNumber,
            KitchenStation = $"{orderType} · Kitchen",
            IsIncremental = isIncremental,
            CreatedAt = DateTimeOffset.Now,
            Lines = lines.Select(line => new KotPrintLine
            {
                ItemName = line.ProductName,
                Quantity = line.Quantity,
                Notes = line.Notes,
                IsIncremental = isIncremental,
            }).ToList(),
        };

        return KotTicketRenderer.RenderPreviewText(document, 80);
    }
}