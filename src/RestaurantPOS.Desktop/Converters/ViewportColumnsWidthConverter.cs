using System.Globalization;
using System.Windows.Data;

namespace RestaurantPOS.Desktop.Converters;

/// <summary>Splits scroll viewport width into N equal menu tile widths/heights (for menu WrapPanel).</summary>
public sealed class ViewportColumnsWidthConverter : IValueConverter
{
    private const double TileMargin = 6; // MenuProductCardStyle Margin=3 each side

    public static double ComputeTileWidth(double viewportWidth, int columns)
    {
        if (viewportWidth <= 0 || columns < 1)
        {
            return 132d;
        }

        // Fixed column count; tile width grows/shrinks with the menu column viewport.
        var slot = Math.Floor((viewportWidth - 8) / columns);
        return Math.Max(96, slot - TileMargin);
    }

    /// <summary>Uniform tile height paired with responsive width (POS menu cards).</summary>
    public static double ComputeTileHeight(double tileWidth) =>
        Math.Clamp(Math.Floor(tileWidth * 0.92), 76, 104);

    /// <summary>Font size derived from tile height so long names stay inside the card.</summary>
    public static double ComputeTileFontSize(double tileWidth)
    {
        var height = ComputeTileHeight(tileWidth);
        return Math.Clamp(Math.Floor(height / 6.5), 13, 15);
    }

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var viewportWidth = value is double width ? width : 0d;
        var (columns, mode) = ParseParameter(parameter);
        var tileWidth = ComputeTileWidth(viewportWidth, columns);
        return mode switch
        {
            TileLayoutMode.Height => ComputeTileHeight(tileWidth),
            TileLayoutMode.Font => ComputeTileFontSize(tileWidth),
            _ => tileWidth,
        };
    }

    private enum TileLayoutMode
    {
        Width,
        Height,
        Font,
    }

    private static (int Columns, TileLayoutMode Mode) ParseParameter(object? parameter)
    {
        if (parameter is not string text || string.IsNullOrWhiteSpace(text))
        {
            return (5, TileLayoutMode.Width);
        }

        var mode = TileLayoutMode.Width;
        if (text.Contains(":height", StringComparison.OrdinalIgnoreCase))
        {
            mode = TileLayoutMode.Height;
        }
        else if (text.Contains(":font", StringComparison.OrdinalIgnoreCase))
        {
            mode = TileLayoutMode.Font;
        }

        var columnText = text.Split(':')[0];
        return int.TryParse(columnText, out var columns) && columns > 0
            ? (columns, mode)
            : (5, mode);
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}