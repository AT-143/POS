using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace RestaurantPOS.Desktop.Converters;

public sealed class FontScaleToLayoutTransformConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var scale = value switch
        {
            double d => d,
            float f => f,
            int i => i,
            _ => 1.0,
        };

        scale = Math.Clamp(scale, 0.85, 1.35);
        return new ScaleTransform(scale, scale);
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}