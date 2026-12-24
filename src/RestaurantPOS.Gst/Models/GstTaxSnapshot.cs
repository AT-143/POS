using System.Text.Json.Serialization;

namespace RestaurantPOS.Gst.Models;

/// <summary>Immutable tax snapshot persisted on finalized bills.</summary>
public sealed class GstTaxSnapshot
{
    public int SchemaVersion { get; init; } = 1;

    public DateTimeOffset CalculatedAtUtc { get; init; } = DateTimeOffset.UtcNow;

    public GstInvoiceDocumentType DocumentType { get; init; }

    public GstJurisdictionMode JurisdictionMode { get; init; }

    public string? Gstin { get; init; }

    public string BranchStateCode { get; init; } = string.Empty;

    public string PlaceOfSupplyStateCode { get; init; } = string.Empty;

    public decimal SubtotalBeforeDiscount { get; init; }

    public decimal DiscountTotal { get; init; }

    public decimal TaxableValueTotal { get; init; }

    public decimal CgstTotal { get; init; }

    public decimal SgstTotal { get; init; }

    public decimal IgstTotal { get; init; }

    public decimal CessTotal { get; init; }

    public decimal TaxTotal { get; init; }

    public decimal GrandTotal { get; init; }

    /// <summary>Adjustment applied so <see cref="GrandTotal"/> is a whole rupee (paise round-off).</summary>
    public decimal RoundOffAmount { get; init; }

    public bool DiscountAllocatedBeforeTax { get; init; }

    public IReadOnlyList<GstTaxSnapshotLine> Lines { get; init; } = [];

    [JsonIgnore]
    public string Json => GstTaxSnapshotSerializer.Serialize(this);
}