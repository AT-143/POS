using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace RestaurantPOS.Desktop.Converters;

/// <summary>Left stripe on menu tiles — yellow-ish for veg categories, red otherwise (classic POS).</summary>
public sealed class MenuCategoryStripeBrushConverter : IValueConverter
{
    private static readonly SolidColorBrush VegStripe = new(Color.FromRgb(234, 179, 8));
    private static readonly SolidColorBrush DefaultStripe = new(Color.FromRgb(220, 38, 38));

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var name = value as string ?? string.Empty;
        return IsVegCategory(name) ? VegStripe : DefaultStripe;
    }

    private static bool IsVegCategory(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return false;
        }

        var upper = name.ToUpperInvariant();
        return upper.Contains("VEG", StringComparison.Ordinal)
            && !upper.Contains("NON", StringComparison.Ordinal);
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}