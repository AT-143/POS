using RestaurantPOS.Gst.Models;

namespace RestaurantPOS.Gst;

/// <summary>Actual Indian GST tax calculation — independent of invoice display preferences.</summary>
public static class IndianGstCalculator
{
    public static GstTaxSnapshot Calculate(GstBillCalculationRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        var lines = request.Lines;
        var jurisdiction = GstTaxApplicability.ResolveJurisdiction(
            request.Business.BranchStateCode,
            request.PlaceOfSupplyStateCode);

        var documentType = GstTaxApplicability.ResolveDocumentType(request.Business, lines);
        var subtotal = lines.Sum(line => RoundMoney(line.Quantity * line.UnitPrice));
        var discount = Math.Max(0, RoundMoney(request.InvoiceDiscountAmount));
        discount = Math.Min(discount, subtotal);

        var snapshotLines = new List<GstTaxSnapshotLine>(lines.Count);
        decimal runningDiscount = 0;

        for (var index = 0; index < lines.Count; index++)
        {
            var line = lines[index];
            var gross = RoundMoney(line.Quantity * line.UnitPrice);
            var discountShare = AllocateDiscountShare(
                gross,
                subtotal,
                discount,
                request.Business.DiscountAllocatesBeforeTax,
                index,
                lines.Count,
                ref runningDiscount);

            var taxableValue = RoundMoney(Math.Max(0, gross - discountShare));
            var (cgstRate, sgstRate, igstRate, cessRate) = GstTaxApplicability.EffectiveRates(
                request.Business,
                line.TaxProfile,
                jurisdiction);

            var (cgst, sgst, igst, cess, lineTotal, assessableValue) = ComputeLineTaxAmounts(
                taxableValue,
                line.TaxProfile.IsInclusive,
                cgstRate,
                sgstRate,
                igstRate,
                cessRate,
                request.RoundingMode);

            snapshotLines.Add(new GstTaxSnapshotLine
            {
                LineId = line.LineId,
                ProductId = line.ProductId,
                ProductName = line.ProductName,
                HsnSac = line.TaxProfile.HsnSac,
                ClassificationCode = line.TaxProfile.ClassificationCode,
                SupplyCategory = line.TaxProfile.SupplyCategory,
                Quantity = line.Quantity,
                UnitPrice = line.UnitPrice,
                GrossAmount = gross,
                DiscountShare = discountShare,
                TaxableValue = assessableValue,
                IsInclusive = line.TaxProfile.IsInclusive,
                CgstRate = line.TaxProfile.CgstRate,
                SgstRate = line.TaxProfile.SgstRate,
                IgstRate = line.TaxProfile.IgstRate,
                CessRate = line.TaxProfile.CessRate,
                CgstAmount = cgst,
                SgstAmount = sgst,
                IgstAmount = igst,
                CessAmount = cess,
                LineTaxTotal = cgst + sgst + igst + cess,
                LineTotal = lineTotal,
            });
        }

        var cgstTotal = SumTax(snapshotLines, line => line.CgstAmount, request.RoundingMode);
        var sgstTotal = SumTax(snapshotLines, line => line.SgstAmount, request.RoundingMode);
        var igstTotal = SumTax(snapshotLines, line => line.IgstAmount, request.RoundingMode);
        var cessTotal = SumTax(snapshotLines, line => line.CessAmount, request.RoundingMode);
        var taxTotal = RoundMoney(cgstTotal + sgstTotal + igstTotal + cessTotal);
        var taxableValueTotal = RoundMoney(snapshotLines.Sum(line => line.TaxableValue));
        var grandTotal = RoundMoney(snapshotLines.Sum(line => line.LineTotal));

        return new GstTaxSnapshot
        {
            DocumentType = documentType,
            JurisdictionMode = jurisdiction,
            Gstin = request.Business.Gstin,
            BranchStateCode = request.Business.BranchStateCode,
            PlaceOfSupplyStateCode = request.PlaceOfSupplyStateCode,
            SubtotalBeforeDiscount = subtotal,
            DiscountTotal = discount,
            TaxableValueTotal = taxableValueTotal,
            CgstTotal = cgstTotal,
            SgstTotal = sgstTotal,
            IgstTotal = igstTotal,
            CessTotal = cessTotal,
            TaxTotal = taxTotal,
            GrandTotal = grandTotal,
            DiscountAllocatedBeforeTax = request.Business.DiscountAllocatesBeforeTax,
            Lines = snapshotLines,
        };
    }

    private static (decimal Cgst, decimal Sgst, decimal Igst, decimal Cess, decimal LineTotal, decimal AssessableValue) ComputeLineTaxAmounts(
        decimal taxableValue,
        bool isInclusive,
        decimal cgstRate,
        decimal sgstRate,
        decimal igstRate,
        decimal cessRate,
        GstRoundingMode roundingMode)
    {
        if (taxableValue <= 0)
        {
            return (0, 0, 0, 0, 0, 0);
        }

        var statutoryTotalRate = cgstRate + sgstRate + igstRate + cessRate;
        if (statutoryTotalRate <= 0)
        {
            return (0, 0, 0, 0, taxableValue, taxableValue);
        }

        decimal netValue;
        decimal taxBase;
        if (isInclusive)
        {
            var divisor = 100m + statutoryTotalRate;
            taxBase = RoundMoney(taxableValue * statutoryTotalRate / divisor);
            netValue = RoundMoney(taxableValue - taxBase);
        }
        else
        {
            netValue = taxableValue;
            taxBase = RoundMoney(taxableValue * statutoryTotalRate / 100m);
        }

        var cgst = cgstRate > 0 ? AllocateComponent(taxBase, cgstRate, statutoryTotalRate, roundingMode) : 0;
        var sgst = sgstRate > 0 ? AllocateComponent(taxBase, sgstRate, statutoryTotalRate, roundingMode) : 0;
        var igst = igstRate > 0 ? AllocateComponent(taxBase, igstRate, statutoryTotalRate, roundingMode) : 0;
        var cess = cessRate > 0 ? AllocateComponent(taxBase, cessRate, statutoryTotalRate, roundingMode) : 0;

        var lineTax = cgst + sgst + igst + cess;
        var lineTotal = isInclusive ? taxableValue : RoundMoney(netValue + lineTax);
        return (cgst, sgst, igst, cess, lineTotal, netValue);
    }

    private static decimal AllocateComponent(
        decimal totalTax,
        decimal componentRate,
        decimal totalRate,
        GstRoundingMode roundingMode)
    {
        if (totalRate <= 0)
        {
            return 0;
        }

        var raw = totalTax * componentRate / totalRate;
        return roundingMode is GstRoundingMode.PerLine ? RoundMoney(raw) : raw;
    }

    private static decimal AllocateDiscountShare(
        decimal gross,
        decimal subtotal,
        decimal discount,
        bool beforeTax,
        int index,
        int count,
        ref decimal runningDiscount)
    {
        if (!beforeTax || discount <= 0 || subtotal <= 0)
        {
            return 0;
        }

        if (index == count - 1)
        {
            var remainder = RoundMoney(discount - runningDiscount);
            return Math.Max(0, remainder);
        }

        var share = RoundMoney(discount * gross / subtotal);
        runningDiscount += share;
        return share;
    }

    private static decimal SumTax(
        IReadOnlyList<GstTaxSnapshotLine> lines,
        Func<GstTaxSnapshotLine, decimal> selector,
        GstRoundingMode roundingMode)
    {
        if (roundingMode is GstRoundingMode.InvoiceTotal)
        {
            return RoundMoney(lines.Sum(selector));
        }

        return RoundMoney(lines.Sum(selector));
    }

    public static decimal RoundMoney(decimal value) =>
        Math.Round(value, 2, MidpointRounding.AwayFromZero);
}