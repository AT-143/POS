using RestaurantPOS.Gst;
using RestaurantPOS.Gst.Models;

namespace RestaurantPOS.Gst.Tests;

public sealed class IndianGstCalculatorTests
{
    private static readonly GstBusinessSettings RegularBusiness = new()
    {
        RegistrationStatus = GstRegistrationStatus.Regular,
        TaxRegime = GstTaxRegime.Regular,
        Gstin = "27AAAAA0000A1Z5",
        BranchStateCode = "27",
        DiscountAllocatesBeforeTax = true,
    };

  private static GstProductTaxProfile Taxable5Exclusive => new()
    {
        ClassificationCode = "GST5",
        SupplyCategory = GstSupplyCategory.Taxable,
        CgstRate = 2.5m,
        SgstRate = 2.5m,
        IgstRate = 5m,
        IsInclusive = false,
        HsnSac = "996331",
    };

    private static GstProductTaxProfile Taxable5Inclusive => new()
    {
        ClassificationCode = "GST5",
        SupplyCategory = GstSupplyCategory.Taxable,
        CgstRate = 2.5m,
        SgstRate = 2.5m,
        IgstRate = 5m,
        IsInclusive = true,
        HsnSac = "996331",
    };

    [Fact]
    public void Exclusive_IntraState_Splits_Cgst_Sgst()
    {
        var snapshot = IndianGstCalculator.Calculate(new GstBillCalculationRequest
        {
            Business = RegularBusiness,
            PlaceOfSupplyStateCode = "27",
            Lines =
            [
                Line(100m, Taxable5Exclusive),
            ],
        });

        Assert.Equal(GstJurisdictionMode.IntraState, snapshot.JurisdictionMode);
        Assert.Equal(2.5m, snapshot.CgstTotal);
        Assert.Equal(2.5m, snapshot.SgstTotal);
        Assert.Equal(0m, snapshot.IgstTotal);
        Assert.Equal(105m, snapshot.GrandTotal);
    }

    [Fact]
    public void Exclusive_InterState_Uses_Igst()
    {
        var snapshot = IndianGstCalculator.Calculate(new GstBillCalculationRequest
        {
            Business = RegularBusiness,
            PlaceOfSupplyStateCode = "09",
            Lines =
            [
                Line(200m, Taxable5Exclusive),
            ],
        });

        Assert.Equal(GstJurisdictionMode.InterState, snapshot.JurisdictionMode);
        Assert.Equal(0m, snapshot.CgstTotal);
        Assert.Equal(0m, snapshot.SgstTotal);
        Assert.Equal(10m, snapshot.IgstTotal);
        Assert.Equal(210m, snapshot.GrandTotal);
    }

    [Fact]
    public void Inclusive_Price_Includes_Tax()
    {
        var snapshot = IndianGstCalculator.Calculate(new GstBillCalculationRequest
        {
            Business = RegularBusiness,
            PlaceOfSupplyStateCode = "27",
            Lines =
            [
                Line(105m, Taxable5Inclusive),
            ],
        });

        Assert.Equal(100m, snapshot.Lines[0].TaxableValue);
        Assert.Equal(5m, snapshot.TaxTotal);
        Assert.Equal(105m, snapshot.GrandTotal);
    }

    [Fact]
    public void Discount_Applies_Before_Tax()
    {
        var snapshot = IndianGstCalculator.Calculate(new GstBillCalculationRequest
        {
            Business = RegularBusiness,
            PlaceOfSupplyStateCode = "27",
            InvoiceDiscountAmount = 10m,
            Lines =
            [
                Line(100m, Taxable5Exclusive),
            ],
        });

        Assert.Equal(10m, snapshot.DiscountTotal);
        Assert.Equal(90m, snapshot.Lines[0].TaxableValue);
        Assert.Equal(2.25m, snapshot.CgstTotal);
        Assert.Equal(2.25m, snapshot.SgstTotal);
        Assert.Equal(94.5m, snapshot.GrandTotal);
    }

    [Fact]
    public void Exempt_Line_Has_Zero_Tax()
    {
        var exempt = ExemptProfile();
        var snapshot = IndianGstCalculator.Calculate(new GstBillCalculationRequest
        {
            Business = RegularBusiness,
            PlaceOfSupplyStateCode = "27",
            Lines =
            [
                Line(50m, exempt),
            ],
        });

        Assert.Equal(0m, snapshot.TaxTotal);
        Assert.Equal(50m, snapshot.GrandTotal);
        Assert.Equal(GstInvoiceDocumentType.BillOfSupply, snapshot.DocumentType);
    }

    [Fact]
    public void Mixed_Tax_And_Exempt_Lines()
    {
        var exempt = ExemptProfile();
        var snapshot = IndianGstCalculator.Calculate(new GstBillCalculationRequest
        {
            Business = RegularBusiness,
            PlaceOfSupplyStateCode = "27",
            Lines =
            [
                Line(100m, Taxable5Exclusive),
                Line(40m, exempt),
            ],
        });

        Assert.Equal(2.5m, snapshot.CgstTotal);
        Assert.Equal(2.5m, snapshot.SgstTotal);
        Assert.Equal(145m, snapshot.GrandTotal);
        Assert.Equal(GstInvoiceDocumentType.TaxInvoice, snapshot.DocumentType);
    }

    [Fact]
    public void Unregistered_Business_Does_Not_Collect_Tax()
    {
        var snapshot = IndianGstCalculator.Calculate(new GstBillCalculationRequest
        {
            Business = new GstBusinessSettings
            {
                RegistrationStatus = GstRegistrationStatus.Unregistered,
                TaxRegime = GstTaxRegime.Regular,
                BranchStateCode = "27",
                DiscountAllocatesBeforeTax = true,
            },
            PlaceOfSupplyStateCode = "27",
            Lines =
            [
                Line(100m, Taxable5Exclusive),
            ],
        });

        Assert.Equal(0m, snapshot.TaxTotal);
        Assert.Equal(100m, snapshot.GrandTotal);
        Assert.Equal(GstInvoiceDocumentType.BillOfSupply, snapshot.DocumentType);
        Assert.Equal(2.5m, snapshot.Lines[0].CgstRate);
    }

    [Fact]
    public void Snapshot_Serialization_Preserves_History()
    {
        var original = IndianGstCalculator.Calculate(new GstBillCalculationRequest
        {
            Business = RegularBusiness,
            PlaceOfSupplyStateCode = "27",
            Lines = [Line(120m, Taxable5Exclusive)],
        });

        var json = GstTaxSnapshotSerializer.Serialize(original);
        var restored = GstTaxSnapshotSerializer.Deserialize(json);

        Assert.NotNull(restored);
        Assert.Equal(original.GrandTotal, restored!.GrandTotal);
        Assert.Equal(original.Lines[0].HsnSac, restored.Lines[0].HsnSac);
    }

    [Fact]
    public void Display_Hiding_Tax_Does_Not_Change_Calculated_Totals()
    {
        var snapshot = IndianGstCalculator.Calculate(new GstBillCalculationRequest
        {
            Business = RegularBusiness,
            PlaceOfSupplyStateCode = "27",
            Lines = [Line(100m, Taxable5Exclusive)],
        });

        var visible = GstInvoiceDisplayBuilder.Build(snapshot, new GstInvoiceDisplayPreferences { ShowTaxBreakup = true });
        var hidden = GstInvoiceDisplayBuilder.Build(snapshot, new GstInvoiceDisplayPreferences
        {
            ShowTaxBreakup = false,
            ShowCgstColumn = false,
            ShowSgstColumn = false,
        });

        Assert.Equal(visible.GrandTotal, hidden.GrandTotal);
        Assert.Equal(visible.TaxTotal, hidden.TaxTotal);
        Assert.False(hidden.ShowCgst);
        Assert.Null(hidden.Lines[0].CgstAmount);
    }

    private static GstProductTaxProfile ExemptProfile() => new()
    {
        ClassificationCode = "EXEMPT",
        SupplyCategory = GstSupplyCategory.Exempt,
        CgstRate = 0,
        SgstRate = 0,
        IgstRate = 0,
        HsnSac = "996331",
    };

    private static GstBillLineInput Line(decimal unitPrice, GstProductTaxProfile profile) =>
        new()
        {
            ProductId = Guid.NewGuid(),
            ProductName = "Item",
            Quantity = 1,
            UnitPrice = unitPrice,
            TaxProfile = profile,
        };
}