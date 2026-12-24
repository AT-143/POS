using System.Globalization;
using System.Windows.Data;
using RestaurantPOS.Desktop.Services;

namespace RestaurantPOS.Desktop.Converters;

/// <summary>Binds amounts as INR (₹) regardless of system locale.</summary>
public sealed class InrCurrencyConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is decimal amount)
        {
            return IndianMoney.Format(amount);
        }

        if (value is double d)
        {
            return IndianMoney.Format((decimal)d);
        }

        return IndianMoney.Format(0);
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}