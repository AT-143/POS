namespace RestaurantPOS.Desktop.Configuration;

public enum UiThemeMode
{
    Light,
    Dark,
}

public enum UiDensity
{
    Comfortable,
    Compact,
}

public sealed class UiPreferences
{
    public UiThemeMode Theme { get; set; } = UiThemeMode.Dark;

    public string AccentHex { get; set; } = "#FF7A00";

    public UiDensity Density { get; set; } = UiDensity.Comfortable;

    /// <summary>1.0 = default, up to 1.25 for touch-heavy counters.</summary>
    public double FontScale { get; set; } = 1.0;

    /// <summary>Windows spooler name for 58/80mm ESC/POS billing printer on this counter.</summary>
    public string? ThermalPrinterName { get; set; }
}