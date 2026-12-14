using RestaurantPOS.Printing.Models;
using RestaurantPOS.Printing.Rendering;

namespace RestaurantPOS.Printing.Tests;

public sealed class KotRendererTests
{
    [Fact]
    public void Render_Includes_Cancelled_And_Incremental_Markers()
    {
        var bytes = KotTicketRenderer.RenderEscPos(new KotPrintDocument
        {
            TicketNumber = "KOT-00001",
            OrderNumber = "BL-001",
            IsIncremental = true,
            Lines =
            [
                new KotPrintLine { ItemName = "Dosa", Quantity = 2, IsIncremental = true },
                new KotPrintLine { ItemName = "Chai", Quantity = 1, IsCancelled = true },
            ],
        }, 80);

        var text = System.Text.Encoding.UTF8.GetString(bytes);
        Assert.Contains("KOT (ADD)", text);
        Assert.Contains("CANC", text);
        Assert.Contains("Dosa", text);
    }
}