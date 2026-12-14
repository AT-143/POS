using RestaurantPOS.Gst.Models;
using RestaurantPOS.Invoicing.Templates;

namespace RestaurantPOS.Invoicing.Rendering;

public sealed class InvoiceRenderContext
{
    public string BillNumber { get; init; } = string.Empty;

    public string? TokenNumber { get; init; }

    public string? CustomerName { get; init; }

    public string? CustomerPhone { get; init; }

    public string? OrderType { get; init; }

    public string? CashierName { get; init; }

    public DateTimeOffset InvoiceDate { get; init; } = DateTimeOffset.Now;

    public GstTaxSnapshot TaxSnapshot { get; init; } = null!;

    public InvoiceTemplateDefinition Template { get; init; } = null!;
}