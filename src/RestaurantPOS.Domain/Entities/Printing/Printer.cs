using RestaurantPOS.Domain.Common;
using RestaurantPOS.Domain.Enums;

namespace RestaurantPOS.Domain.Entities.Printing;

public sealed class Printer : BranchScopedEntity
{
    public string Name { get; set; } = string.Empty;

    public PrinterConnectionType ConnectionType { get; set; } = PrinterConnectionType.TcpRaw9100;

    public string Address { get; set; } = string.Empty;

    public int PaperWidthMm { get; set; } = 80;

    public bool IsBillingPrinter { get; set; }

    public bool IsKitchenPrinter { get; set; }

    public Guid? KitchenStationId { get; set; }

    public bool SupportsCashDrawer { get; set; }

    public bool OpenCashDrawerOnReceipt { get; set; }

    public bool IsActive { get; set; } = true;

    public string? LastStatus { get; set; }

    public DateTimeOffset? LastStatusAtUtc { get; set; }
}