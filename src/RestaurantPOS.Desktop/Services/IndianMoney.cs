using System.Globalization;

namespace RestaurantPOS.Desktop.Services;

/// <summary>INR formatting and rupee (paise) round-off for counter bills.</summary>
public static class IndianMoney
{
    public static readonly CultureInfo Culture;

    static IndianMoney()
    {
        Culture = (CultureInfo)CultureInfo.GetCultureInfo("en-IN").Clone();
        Culture.NumberFormat.CurrencySymbol = "₹";
        Culture.NumberFormat.CurrencyDecimalDigits = 2;
    }

    public static void ApplyApplicationCulture()
    {
        CultureInfo.DefaultThreadCurrentCulture = Culture;
        CultureInfo.DefaultThreadCurrentUICulture = Culture;
        Thread.CurrentThread.CurrentCulture = Culture;
        Thread.CurrentThread.CurrentUICulture = Culture;
    }

    /// <summary>Rounds payable amount to nearest whole rupee; returns payable total and adjustment (paise).</summary>
    public static (decimal PayableTotal, decimal RoundOffAmount) RoundBillToRupee(decimal amountWithPaise)
    {
        var payable = Math.Round(amountWithPaise, 0, MidpointRounding.AwayFromZero);
        return (payable, payable - amountWithPaise);
    }

    public static string Format(decimal amount) => amount.ToString("C", Culture);

    public static string FormatAmount(decimal amount) =>
        $"₹ {amount.ToString("0.00", CultureInfo.InvariantCulture)}";
}