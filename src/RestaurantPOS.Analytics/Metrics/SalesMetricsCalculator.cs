using RestaurantPOS.Contracts.Analytics;

namespace RestaurantPOS.Analytics.Metrics;

public static class SalesMetricsDefinitions
{
    public const string GrossSalesHelp =
        "Merchandise value before invoice-level discounts (sum of bill subtotals). Excludes voided bills.";

    public const string NetSalesHelp =
        "Gross sales minus discounts and refunds, excluding tax. Revenue basis for margin.";

    public const string TaxCollectedHelp =
        "Tax on finalized bills minus tax reversed on refunds in the period.";

    public const string CollectionsHelp =
        "Cash movements: sale payments minus refund payments (can differ from net sales when tax is included in grand total).";

    public const string EstimatedProfitHelp =
        "Net sales minus estimated inventory consumption and recorded expenses (estimate, not audited COGS).";
}

/// <summary>Computes dashboard metrics from pre-aggregated fact rows (server-side query output).</summary>
public static class SalesMetricsCalculator
{
    public static DashboardMetricsDto ComputeDashboard(
        IReadOnlyList<BillFact> bills,
        IReadOnlyList<PaymentFact> payments,
        int cancelledOrders,
        PaymentMethodTotalsDto? paymentTotalsOverride = null)
    {
        var included = bills.Where(bill => bill.CountsTowardSales).ToList();
        var gross = included.Sum(bill => bill.Subtotal);
        var discounts = included.Sum(bill => bill.DiscountTotal);
        var refunds = bills.Sum(bill => bill.RefundTotal);
        var tax = included.Sum(bill => bill.TaxTotal) - bills.Sum(bill => bill.RefundedTax);
        var net = gross - discounts - refunds;
        var orders = included.Count;
        var items = included.Sum(bill => bill.ItemsSold);
        var avg = orders == 0 ? 0 : Math.Round(net / orders, 4);

        var paymentTotals = paymentTotalsOverride ?? ComputePaymentTotals(payments);

        return new DashboardMetricsDto(
            gross,
            net,
            orders,
            avg,
            items,
            discounts,
            refunds,
            cancelledOrders,
            tax,
            paymentTotals,
            new MetricDefinitionsDto(
                SalesMetricsDefinitions.GrossSalesHelp,
                SalesMetricsDefinitions.NetSalesHelp,
                SalesMetricsDefinitions.TaxCollectedHelp,
                SalesMetricsDefinitions.CollectionsHelp,
                SalesMetricsDefinitions.EstimatedProfitHelp));
    }

    public static PaymentMethodTotalsDto ComputePaymentTotals(IReadOnlyList<PaymentFact> payments)
    {
        decimal SaleSum(string method) => payments
            .Where(p => p.EntryType == PaymentFactEntryType.Sale && string.Equals(p.Method, method, StringComparison.OrdinalIgnoreCase))
            .Sum(p => p.Amount);

        decimal RefundSum(string method) => payments
            .Where(p => p.EntryType == PaymentFactEntryType.Refund && string.Equals(p.Method, method, StringComparison.OrdinalIgnoreCase))
            .Sum(p => p.Amount);

        var cash = SaleSum("Cash") - RefundSum("Cash");
        var upi = SaleSum("Upi") - RefundSum("UPI");
        var card = SaleSum("Card") - RefundSum("Card");
        var other = SaleSum("Other") - RefundSum("Other");
        return new PaymentMethodTotalsDto(cash, upi, card, other, cash + upi + card + other);
    }

    public static decimal? PercentChange(decimal current, decimal previous) =>
        previous == 0 ? null : Math.Round((current - previous) / previous * 100m, 2);
}

public enum PaymentFactEntryType
{
    Sale,
    Refund,
}

public sealed class BillFact
{
    public Guid BillId { get; init; }

    public decimal Subtotal { get; init; }

    public decimal DiscountTotal { get; init; }

    public decimal TaxTotal { get; init; }

    public decimal RefundTotal { get; init; }

    public decimal RefundedTax { get; init; }

    public decimal ItemsSold { get; init; }

    public bool CountsTowardSales { get; init; }

    public DateTimeOffset FinalizedAtUtc { get; init; }

    public Guid? CashierUserId { get; init; }

    public string? OrderType { get; init; }
}

public sealed class PaymentFact
{
    public PaymentFactEntryType EntryType { get; init; }

    public string Method { get; init; } = string.Empty;

    public decimal Amount { get; init; }

    public DateTimeOffset RecordedAtUtc { get; init; }
}

public sealed class LineFact
{
    public Guid ProductId { get; init; }

    public string ProductName { get; init; } = string.Empty;

    public string CategoryName { get; init; } = string.Empty;

    public Guid? VariantId { get; init; }

    public string VariantName { get; init; } = string.Empty;

    public decimal Quantity { get; init; }

    public decimal Revenue { get; init; }

    public decimal UnitCost { get; init; }
}