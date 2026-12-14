using RestaurantPOS.Domain.Common;
using RestaurantPOS.Domain.Enums;

namespace RestaurantPOS.Domain.Entities.Catalog;

public sealed class TaxClassification : BranchScopedEntity
{
    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public GstSupplyCategory SupplyCategory { get; set; } = GstSupplyCategory.Taxable;

    public string? DefaultHsnSac { get; set; }

    public decimal CgstRate { get; set; }

    public decimal SgstRate { get; set; }

    public decimal IgstRate { get; set; }

    public decimal CessRate { get; set; }

    public bool IsInclusive { get; set; }

    /// <summary>When true, supply category and rates are treated as statutory (not editable via casual POS toggles).</summary>
    public bool IsLegalClassificationLocked { get; set; } = true;

    public ICollection<Product> Products { get; set; } = [];
}