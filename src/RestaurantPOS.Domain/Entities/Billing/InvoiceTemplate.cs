using RestaurantPOS.Domain.Common;

namespace RestaurantPOS.Domain.Entities.Billing;

public sealed class InvoiceTemplate : BranchScopedEntity
{
    public string Name { get; set; } = string.Empty;

    public int TemplateVersion { get; set; } = 1;

    public int PaperWidthMm { get; set; } = 80;

    public string TemplateJson { get; set; } = "{}";

    public bool IsDefault { get; set; }
}