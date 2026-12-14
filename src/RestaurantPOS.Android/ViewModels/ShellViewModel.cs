using CommunityToolkit.Mvvm.ComponentModel;
using RestaurantPOS.Client.Services;

namespace RestaurantPOS.Android.ViewModels;

public partial class ShellViewModel(IConnectionStatusService connectionStatus) : ObservableObject
{
    [ObservableProperty]
    private string _statusLabel = connectionStatus.StatusLabel;

    [ObservableProperty]
    private Color _indicatorColor = Colors.Gray;

    public void Attach()
    {
        connectionStatus.Changed += OnConnectionChanged;
        UpdateVisuals();
    }

    public void Detach() => connectionStatus.Changed -= OnConnectionChanged;

    private void OnConnectionChanged(object? sender, EventArgs e) => UpdateVisuals();

    private void UpdateVisuals()
    {
        StatusLabel = connectionStatus.StatusLabel;
        IndicatorColor = connectionStatus.Indicator switch
        {
            ConnectionIndicatorState.BranchConnected => Color.FromArgb("#22C55E"),
            ConnectionIndicatorState.FullySynchronized => Color.FromArgb("#16A34A"),
            ConnectionIndicatorState.CloudSyncPending => Color.FromArgb("#F59E0B"),
            ConnectionIndicatorState.BranchDisconnected => Color.FromArgb("#EF4444"),
            _ => Colors.Gray,
        };
    }
}