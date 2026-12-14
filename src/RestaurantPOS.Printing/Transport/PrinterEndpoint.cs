using RestaurantPOS.Domain.Enums;

namespace RestaurantPOS.Printing.Transport;

public sealed class PrinterEndpoint
{
    public PrinterConnectionType ConnectionType { get; init; }

    public string Address { get; init; } = string.Empty;

    public int PaperWidthMm { get; init; } = 80;

    public bool OpenCashDrawerAfterPrint { get; init; }

    public bool SupportsCashDrawer { get; init; }
}