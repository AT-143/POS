using RestaurantPOS.Gst.Models;

namespace RestaurantPOS.Desktop.Models;

public static class SampleGstCatalog
{
    public static readonly Guid Gst5Id = Guid.Parse("b1000001-0001-0001-0001-000000000001");

    public static readonly Guid ExemptId = Guid.Parse("b1000001-0001-0001-0001-000000000002");

    public static GstProductTaxProfile DefaultTaxProfile => Gst5Exclusive;

    public static GstProductTaxProfile Gst5Exclusive => new()
    {
        ClassificationId = Gst5Id,
        ClassificationCode = "GST5",
        SupplyCategory = GstSupplyCategory.Taxable,
        HsnSac = "996331",
        CgstRate = 2.5m,
        SgstRate = 2.5m,
        IgstRate = 5m,
        IsInclusive = false,
    };

    public static GstProductTaxProfile Gst5Inclusive => new()
    {
        ClassificationId = Gst5Id,
        ClassificationCode = "GST5",
        SupplyCategory = GstSupplyCategory.Taxable,
        HsnSac = "996331",
        CgstRate = 2.5m,
        SgstRate = 2.5m,
        IgstRate = 5m,
        IsInclusive = true,
    };

    public static GstProductTaxProfile Exempt => new()
    {
        ClassificationId = ExemptId,
        ClassificationCode = "EXEMPT",
        SupplyCategory = GstSupplyCategory.Exempt,
        HsnSac = "996331",
        CgstRate = 0,
        SgstRate = 0,
        IgstRate = 0,
        IsInclusive = false,
    };
}