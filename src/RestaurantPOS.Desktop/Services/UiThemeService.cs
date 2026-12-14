using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Media;
using RestaurantPOS.Desktop.Configuration;

namespace RestaurantPOS.Desktop.Services;

public sealed class UiThemeService : IUiThemeService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web) { WriteIndented = true };

    private readonly string _preferencesPath;

    public UiThemeService()
    {
        var directory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "RestaurantPOS");
        Directory.CreateDirectory(directory);
        _preferencesPath = Path.Combine(directory, "ui-preferences.json");
        Preferences = new UiPreferences();
    }

    public UiPreferences Preferences { get; private set; }

    public event EventHandler? ThemeChanged;

    public void Load()
    {
        if (!File.Exists(_preferencesPath))
        {
            Apply(Preferences);
            return;
        }

        try
        {
            var json = File.ReadAllText(_preferencesPath);
            var loaded = JsonSerializer.Deserialize<UiPreferences>(json, JsonOptions);
            if (loaded is not null)
            {
                Preferences = loaded;
            }
        }
        catch
        {
            // keep defaults
        }

        Apply(Preferences);
    }

    public void Save()
    {
        File.WriteAllText(_preferencesPath, JsonSerializer.Serialize(Preferences, JsonOptions));
    }

    public void Apply(UiPreferences preferences)
    {
        Preferences = preferences;
        var accent = ParseColor(preferences.AccentHex, "#D97706");
        var isDark = preferences.Theme == UiThemeMode.Dark;
        var palette = isDark ? DarkPalette : LightPalette;

        SetBrush("BgPrimaryBrush", palette.BgPrimary);
        SetBrush("BgSecondaryBrush", palette.BgSecondary);
        SetBrush("BgSidebarBrush", palette.BgSidebar);
        SetBrush("BgCardBrush", palette.BgCard);
        SetBrush("SurfaceElevatedBrush", palette.SurfaceElevated);
        SetBrush("HoverSurfaceBrush", palette.HoverSurface);
        SetBrush("TextPrimaryBrush", palette.TextPrimary);
        SetBrush("TextMutedBrush", palette.TextMuted);
        SetBrush("TextSecondaryBrush", palette.TextMuted);
        SetBrush("BorderBrush", palette.Border);
        SetBrush("AccentBrush", accent);
        SetBrush("AccentMutedBrush", Blend(accent, palette.BgCard, isDark ? 0.38 : 0.55));
        SetBrush("AccentSoftBrush", isDark ? Lighten(accent, 0.35) : Darken(accent, 0.12));
        SetBrush("OnAccentForegroundBrush", ContrastOnAccent(accent));
        SetBrush("OverlayScrimBrush", isDark ? Color.FromArgb(0xD8, 0, 0, 0) : Color.FromArgb(0xA8, 0x0F, 0x17, 0x2A));
        SetBrush("SuccessBrush", ParseColor("#16A34A", "#16A34A"));
        SetBrush("DangerBrush", ParseColor("#DC2626", "#DC2626"));

        ThemeChanged?.Invoke(this, EventArgs.Empty);
    }

    private static void SetBrush(string key, Color color)
    {
        System.Windows.Application.Current.Resources[key] = new SolidColorBrush(color);
    }

    private static Color ParseColor(string? hex, string fallback) =>
        (Color)ColorConverter.ConvertFromString(string.IsNullOrWhiteSpace(hex) ? fallback : hex)!;

    private static Color Blend(Color accent, Color background, double accentWeight)
    {
        var w = Math.Clamp(accentWeight, 0, 1);
        return Color.FromRgb(
            (byte)(accent.R * w + background.R * (1 - w)),
            (byte)(accent.G * w + background.G * (1 - w)),
            (byte)(accent.B * w + background.B * (1 - w)));
    }

    private static Color Darken(Color color, double amount)
    {
        amount = Math.Clamp(amount, 0, 1);
        return Color.FromRgb(
            (byte)(color.R * (1 - amount)),
            (byte)(color.G * (1 - amount)),
            (byte)(color.B * (1 - amount)));
    }

    private static Color Lighten(Color color, double amount)
    {
        amount = Math.Clamp(amount, 0, 1);
        return Color.FromRgb(
            (byte)(color.R + (255 - color.R) * amount),
            (byte)(color.G + (255 - color.G) * amount),
            (byte)(color.B + (255 - color.B) * amount));
    }

    private static Color ContrastOnAccent(Color accent)
    {
        var luminance = (0.299 * accent.R + 0.587 * accent.G + 0.114 * accent.B) / 255;
        return luminance > 0.62 ? ParseColor("#0F172A", "#0F172A") : ParseColor("#FFFFFF", "#FFFFFF");
    }

    private readonly record struct ThemePalette(
        Color BgPrimary,
        Color BgSecondary,
        Color BgSidebar,
        Color BgCard,
        Color SurfaceElevated,
        Color HoverSurface,
        Color TextPrimary,
        Color TextMuted,
        Color Border);

    /// <summary>Layered backgrounds so cards and panels do not melt into the canvas.</summary>
    private static readonly ThemePalette LightPalette = new(
        BgPrimary: ParseColor("#E4E9F0", "#E4E9F0"),
        BgSecondary: ParseColor("#F4F6F9", "#F4F6F9"),
        BgSidebar: ParseColor("#EBEFF5", "#EBEFF5"),
        BgCard: ParseColor("#FFFFFF", "#FFFFFF"),
        SurfaceElevated: ParseColor("#EEF2F7", "#EEF2F7"),
        HoverSurface: ParseColor("#DCE3ED", "#DCE3ED"),
        TextPrimary: ParseColor("#0F172A", "#0F172A"),
        TextMuted: ParseColor("#5B6578", "#5B6578"),
        Border: ParseColor("#C5CDD9", "#C5CDD9"));

    private static readonly ThemePalette DarkPalette = new(
        BgPrimary: ParseColor("#0C0E12", "#0C0E12"),
        BgSecondary: ParseColor("#12151C", "#12151C"),
        BgSidebar: ParseColor("#0F1218", "#0F1218"),
        BgCard: ParseColor("#1C222D", "#1C222D"),
        SurfaceElevated: ParseColor("#252C3A", "#252C3A"),
        HoverSurface: ParseColor("#2F3848", "#2F3848"),
        TextPrimary: ParseColor("#F3F6FB", "#F3F6FB"),
        TextMuted: ParseColor("#9AA5B8", "#9AA5B8"),
        Border: ParseColor("#3F4A5C", "#3F4A5C"));
}