using System.Globalization;
using System.Windows.Data;

namespace RestaurantPOS.Desktop.Converters;

public sealed class CategoryEmojiConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        (value as string) switch
        {
            "Mains" => "🍛",
            "Drinks" => "🥤",
            "Sweets" => "🍰",
            "Combos" => "🍱",
            _ => "🍽",
        };

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}