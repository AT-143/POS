using RestaurantPOS.Desktop.Configuration;

namespace RestaurantPOS.Desktop.Services;

public interface IUiThemeService
{
    UiPreferences Preferences { get; }

    event EventHandler? ThemeChanged;

    void Apply(UiPreferences preferences);

    void Save();

    void Load();
}