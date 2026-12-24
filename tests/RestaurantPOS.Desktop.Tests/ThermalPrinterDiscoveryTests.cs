using RestaurantPOS.Desktop.Services;

namespace RestaurantPOS.Desktop.Tests;

public sealed class ThermalPrinterDiscoveryTests
{
    [Fact]
    public void ResolveReceiptPrinterName_UsesOnlyPhysicalPrinter_WhenUnconfigured()
    {
        var installed = new[] { "Microsoft Print to PDF", "TVS RP 3200" };
        var resolved = ThermalPrinterDiscovery.ResolveReceiptPrinterName(null, installed);
        Assert.Equal("TVS RP 3200", resolved);
    }

    [Fact]
    public void ResolveReceiptPrinterName_PicksSingleNonVirtualPrinter()
    {
        var installed = new[] { "Microsoft Print to PDF", "EPSON TM-T20" };
        var resolved = ThermalPrinterDiscovery.ResolveReceiptPrinterName(null, installed);
        Assert.Equal("EPSON TM-T20", resolved);
    }
}