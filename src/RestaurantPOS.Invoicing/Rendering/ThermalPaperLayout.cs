namespace RestaurantPOS.Invoicing.Rendering;

/// <summary>Character widths for monospace thermal receipts (Font A, ESC/POS).</summary>
public static class ThermalPaperLayout
{
    /// <summary>80mm paper typically fits 48 columns; 58mm fits 32.</summary>
    public static int CharsPerLine(int paperWidthMm) => paperWidthMm <= 58 ? 32 : 48;
}