using System.IO;
using System.Text.Json;
using Microsoft.Extensions.Options;
using RestaurantPOS.Desktop.Configuration;

namespace RestaurantPOS.Desktop.Services;

public interface ICounterGstSettings
{
    bool IsGstEnabled { get; set; }

    void Save();
}

/// <summary>Cashier GST on/off for the counter session (persisted locally).</summary>
public sealed class CounterGstSettings : ICounterGstSettings
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly string _settingsPath;

    public CounterGstSettings(IOptions<DesktopOptions> options)
    {
        var folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "RestaurantPOS");
        Directory.CreateDirectory(folder);
        _settingsPath = Path.Combine(folder, "counter-gst.json");

        var desktop = options.Value;
        IsGstEnabled = desktop.GstEnabledByDefault;
        if (File.Exists(_settingsPath))
        {
            try
            {
                var json = File.ReadAllText(_settingsPath);
                var stored = JsonSerializer.Deserialize<CounterGstSettingsDto>(json, JsonOptions);
                if (stored is not null)
                {
                    IsGstEnabled = stored.IsGstEnabled;
                }
            }
            catch
            {
                // keep default
            }
        }
    }

    public bool IsGstEnabled { get; set; }

    public void Save()
    {
        var json = JsonSerializer.Serialize(new CounterGstSettingsDto { IsGstEnabled = IsGstEnabled }, JsonOptions);
        File.WriteAllText(_settingsPath, json);
    }

    private sealed class CounterGstSettingsDto
    {
        public bool IsGstEnabled { get; set; } = true;
    }
}