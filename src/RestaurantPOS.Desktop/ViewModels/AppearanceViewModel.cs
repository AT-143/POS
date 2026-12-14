using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RestaurantPOS.Desktop.Configuration;
using RestaurantPOS.Desktop.Services;

namespace RestaurantPOS.Desktop.ViewModels;

public sealed partial class AppearanceViewModel : ViewModelBase
{
    private readonly IUiThemeService _themeService;

    public AppearanceViewModel(IUiThemeService themeService)
    {
        _themeService = themeService;
        var prefs = themeService.Preferences;
        SelectedTheme = prefs.Theme;
        SelectedDensity = prefs.Density;
        FontScalePercent = (int)Math.Round(prefs.FontScale * 100);
        SelectedAccentHex = prefs.AccentHex;
    }

    public IReadOnlyList<UiThemeMode> Themes { get; } = [UiThemeMode.Light, UiThemeMode.Dark];

    public IReadOnlyList<UiDensity> Densities { get; } = [UiDensity.Comfortable, UiDensity.Compact];

    public IReadOnlyList<AccentPreset> AccentPresets { get; } =
    [
        new("Amber", "#D97706"),
        new("Emerald", "#059669"),
        new("Sky", "#0284C7"),
        new("Violet", "#7C3AED"),
        new("Rose", "#E11D48"),
    ];

    [ObservableProperty]
    private UiThemeMode _selectedTheme;

    [ObservableProperty]
    private UiDensity _selectedDensity;

    [ObservableProperty]
    private int _fontScalePercent = 100;

    [ObservableProperty]
    private string _selectedAccentHex = "#D97706";

    [ObservableProperty]
    private string _statusMessage = "Changes apply instantly and are saved on this device.";

    public double FontScale => FontScalePercent / 100.0;

    partial void OnSelectedThemeChanged(UiThemeMode value) => ApplyAndSave();

    partial void OnSelectedDensityChanged(UiDensity value) => ApplyAndSave();

    partial void OnFontScalePercentChanged(int value)
    {
        OnPropertyChanged(nameof(FontScale));
        ApplyAndSave();
    }

    [RelayCommand]
    private void SelectAccent(AccentPreset? preset)
    {
        if (preset is null)
        {
            return;
        }

        SelectedAccentHex = preset.Hex;
        ApplyAndSave();
    }

    private void ApplyAndSave()
    {
        var preferences = new UiPreferences
        {
            Theme = SelectedTheme,
            Density = SelectedDensity,
            FontScale = FontScale,
            AccentHex = SelectedAccentHex,
            ThermalPrinterName = _themeService.Preferences.ThermalPrinterName,
        };

        _themeService.Apply(preferences);
        _themeService.Save();
        StatusMessage = $"Saved · {SelectedTheme} theme, {FontScalePercent}% text, accent {SelectedAccentHex}.";
    }

    public sealed record AccentPreset(string Name, string Hex);
}