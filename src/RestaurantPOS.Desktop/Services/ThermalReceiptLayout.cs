using RestaurantPOS.Invoicing.Rendering;

namespace RestaurantPOS.Desktop.Services;

public static class ThermalReceiptLayout
{
    public static int ColumnChars(int paperWidthMm) => ThermalPaperLayout.CharsPerLine(paperWidthMm);

    /// <summary>FlowDocument page width in device pixels (96 DPI).</summary>
    public static double PageWidthPixels(int paperWidthMm) =>
        Math.Round(paperWidthMm / 25.4 * 96.0, 1);

    public const double BodyFontSize = 9.75;

    public const double LineHeight = 14.5;

    public static double PageHeightForLineCount(int lineCount) =>
        lineCount * LineHeight + 12;
}