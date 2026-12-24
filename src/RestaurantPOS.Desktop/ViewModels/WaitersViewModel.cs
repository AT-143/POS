using System.Collections.ObjectModel;
using System.Windows.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RestaurantPOS.Contracts.Waiters;
using RestaurantPOS.Desktop.Services;

namespace RestaurantPOS.Desktop.ViewModels;

public sealed partial class WaitersViewModel : ViewModelBase
{
    private readonly IBranchWaitersClient _branchWaiters;
    private readonly WaiterPairingPayloadBuilder _pairing;
    private readonly INavigationService _navigation;

    public WaitersViewModel(
        IBranchWaitersClient branchWaiters,
        WaiterPairingPayloadBuilder pairing,
        INavigationService navigation)
    {
        _branchWaiters = branchWaiters;
        _pairing = pairing;
        _navigation = navigation;
        _navigation.CurrentViewModelChanged += OnNavigationChanged;
        RefreshPairingQr();
    }

    public ObservableCollection<WaiterPresenceDto> Waiters { get; } = [];

    [ObservableProperty]
    private ImageSource? _pairingQrImage;

    [ObservableProperty]
    private string _pairingHint = string.Empty;

    [ObservableProperty]
    private string _lanAddressNote = string.Empty;

    [ObservableProperty]
    private string _statusMessage = "Scan the QR on a waiter phone, then enter their name in the app.";

    [RelayCommand]
    private async Task RefreshAsync()
    {
        RefreshPairingQr();
        StatusMessage = "Refreshing waiter list…";
        var rows = await _branchWaiters.ListPresenceAsync().ConfigureAwait(true);
        Waiters.Clear();
        if (rows is null)
        {
            StatusMessage = "Could not load waiters — sign in and ensure Branch API (5030) is running.";
            return;
        }

        foreach (var row in rows)
        {
            Waiters.Add(row);
        }

        var online = rows.Count(row => row.IsConnected);
        StatusMessage = rows.Count == 0
            ? "No waiters registered yet — scan the QR and enter a name on the phone."
            : $"{online} of {rows.Count} waiter(s) connected (heartbeat within 90s).";
    }

    private void OnNavigationChanged()
    {
        if (ReferenceEquals(_navigation.CurrentViewModel, this))
        {
            _ = RefreshAsync();
        }
    }

    private void RefreshPairingQr()
    {
        var payload = _pairing.Build();
        PairingHint = payload.VenueName ?? "Restaurant POS";
        LanAddressNote = $"{payload.BranchUrl} · {payload.CloudUrl}";
        PairingQrImage = WaiterPairingQrCodeSource.CreateImageSource(_pairing.BuildJson());
    }
}