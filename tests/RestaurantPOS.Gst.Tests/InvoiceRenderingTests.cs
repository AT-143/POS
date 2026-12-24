using RestaurantPOS.Gst;
using RestaurantPOS.Gst.Models;
using RestaurantPOS.Invoicing.Rendering;
using RestaurantPOS.Invoicing.Templates;

namespace RestaurantPOS.Gst.Tests;

public sealed class InvoiceRenderingTests
{
    [Fact]
    public void Pdf_Renderer_Produces_Bytes()
    {
        var snapshot = IndianGstCalculator.Calculate(new GstBillCalculationRequest
        {
            Business = new GstBusinessSettings
            {
                RegistrationStatus = GstRegistrationStatus.Regular,
                BranchStateCode = "27",
            },
            PlaceOfSupplyStateCode = "27",
            Lines =
            [
                new GstBillLineInput
                {
                    ProductName = "Dosa",
                    Quantity = 1,
                    UnitPrice = 120,
                    TaxProfile = new GstProductTaxProfile
                    {
                        ClassificationCode = "GST5",
                        CgstRate = 2.5m,
                        SgstRate = 2.5m,
                        IgstRate = 5m,
                        HsnSac = "996331",
                    },
                },
            ],
        });

        var renderer = new PdfInvoiceRenderer();
        var bytes = renderer.Render(new InvoiceRenderContext
        {
            BillNumber = "B-001",
            TaxSnapshot = snapshot,
            Template = InvoiceTemplateDefinition.CreateDefault(InvoiceLayoutKind.A4),
        });

        Assert.NotEmpty(bytes);
        Assert.Equal((byte)'%', bytes[0]);
    }

    [Fact]
    public void Restaurant_Thermal_Preview_Uses_Bold_Markers()
    {
        var snapshot = IndianGstCalculator.Calculate(new GstBillCalculationRequest
        {
            Business = new GstBusinessSettings { BranchStateCode = "37", RegistrationStatus = GstRegistrationStatus.Regular },
            PlaceOfSupplyStateCode = "37",
            Lines =
            [
                new GstBillLineInput
                {
                    ProductName = "Chicken Pulav Large D",
                    Quantity = 1,
                    UnitPrice = 280,
                    TaxProfile = new GstProductTaxProfile { ClassificationCode = "GST5", CgstRate = 2.5m, SgstRate = 2.5m, HsnSac = "996331" },
                },
                new GstBillLineInput
                {
                    ProductName = "Chicken dum biryani",
                    Quantity = 1,
                    UnitPrice = 200,
                    TaxProfile = new GstProductTaxProfile { ClassificationCode = "GST5", CgstRate = 2.5m, SgstRate = 2.5m, HsnSac = "996331" },
                },
            ],
        });

        var text = ThermalRestaurantBillPreviewBuilder.Build(new ThermalRestaurantBillPreviewBuilder.Request
        {
            RestaurantName = "Chittibabu Kodi Pulav",
            Address = "Samarlakota, Andhra Pradesh",
            Gstin = "37MNPK0223JIZI",
            OrderType = "Pickup",
            CashierName = "biller",
            BillNumber = "BL-30",
            TokenNumber = "T002",
            TaxSnapshot = snapshot,
        });

        Assert.Contains("**Chittibabu Kodi Pulav**", text);
        Assert.Contains("Samarlakota, Andhra Pradesh", text);
        Assert.Contains("Chicken dum biryani", text);
        Assert.DoesNotContain("Chicken dum b...", text);
        Assert.Contains("Order Type: Pick Up", text);
        Assert.Contains("**Token No.: T002**", text);
        Assert.Contains("**Total Qty:", text);
        Assert.Contains("CGST@2.5 2.5%", text);
        Assert.Contains("**Grand Total", text);
        Assert.Contains("**Thanks & Visit Again**", text);

        var noTaxBreakdown = ThermalRestaurantBillPreviewBuilder.Build(new ThermalRestaurantBillPreviewBuilder.Request
        {
            RestaurantName = "Chittibabu Kodi Pulav",
            Gstin = "37MNPK0223JIZI",
            OrderType = "Pickup",
            CashierName = "biller",
            BillNumber = "BL-31",
            TaxSnapshot = snapshot,
            ShowTaxBreakdown = false,
        });
        Assert.Contains("GST IN: 37MNPK0223JIZI", noTaxBreakdown);
        Assert.DoesNotContain("CGST@", noTaxBreakdown);

        var grandTotalLine = text.Split(Environment.NewLine).First(line => line.Contains("Grand Total", StringComparison.Ordinal));
        var plainGrandTotal = grandTotalLine.Replace("**", string.Empty, StringComparison.Ordinal);
        Assert.True(plainGrandTotal.Length <= 48, $"Grand total line too wide: '{plainGrandTotal}' ({plainGrandTotal.Length})");
    }

    [Theory]
    [InlineData(58)]
    [InlineData(80)]
    [InlineData(210)]
    public void Thermal_Preview_Adjusts_To_Paper_Width(int width)
    {
        var template = InvoiceTemplateDefinition.CreateDefault(
            width <= 58 ? InvoiceLayoutKind.Thermal58 :
            width >= 200 ? InvoiceLayoutKind.A4 : InvoiceLayoutKind.Thermal80);

        template.PaperWidthMm = width;
        var text = InvoicePreviewBuilder.BuildPreviewText(new InvoiceRenderContext
        {
            BillNumber = "BL-2",
            TokenNumber = "T002",
            OrderType = "DineIn",
            CashierName = "biller",
            TaxSnapshot = IndianGstCalculator.Calculate(new GstBillCalculationRequest
            {
                Business = new GstBusinessSettings { BranchStateCode = "27" },
                PlaceOfSupplyStateCode = "27",
                Lines =
                [
                    new GstBillLineInput
                    {
                        ProductName = "Chai",
                        UnitPrice = 30,
                        Quantity = 1,
                        TaxProfile = new GstProductTaxProfile { ClassificationCode = "GST5", CgstRate = 2.5m, SgstRate = 2.5m },
                    },
                ],
            }),
            Template = template,
        });

        Assert.Contains("Chai", text);
    }
}