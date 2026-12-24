using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RestaurantPOS.Desktop.Models;
using RestaurantPOS.Desktop.Services;

namespace RestaurantPOS.Desktop.ViewModels;

public sealed partial class DiningAreaViewModel : ViewModelBase
{
    private readonly INavigationService _navigation;
    private readonly ITableOrderStore _tableOrders;
    private readonly ITableSessionService _tableSession;
    private readonly IPosSalesModeService _salesMode;
    private readonly SemaphoreSlim _refreshGate = new(1, 1);

    public DiningAreaViewModel(
        INavigationService navigation,
        ITableOrderStore tableOrders,
        ITableSessionService tableSession,
        IPosSalesModeService salesMode)
    {
        _navigation = navigation;
        _tableOrders = tableOrders;
        _tableSession = tableSession;
        _salesMode = salesMode;
        _navigation.CurrentViewModelChanged += OnNavigationChanged;
    }

    private System.Windows.Threading.DispatcherTimer? _pollTimer;

    public ObservableCollection<TableOrderSummary> Tables { get; } = [];

    [ObservableProperty]
    private string _statusMessage = "Tap a table to add items and print the bill when guests leave.";

    private void OnNavigationChanged()
    {
        if (ReferenceEquals(_navigation.CurrentViewModel, this))
        {
            EnsurePollingStarted();
            _ = RefreshAsync();
            return;
        }

        _pollTimer?.Stop();
    }

    private void EnsurePollingStarted()
    {
        if (_pollTimer is null)
        {
            _pollTimer = new System.Windows.Threading.DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(5),
            };
            _pollTimer.Tick += async (_, _) =>
            {
                if (ReferenceEquals(_navigation.CurrentViewModel, this))
                {
                    await RefreshAsync().ConfigureAwait(true);
                }
            };
        }

        if (!_pollTimer.IsEnabled)
        {
            _pollTimer.Start();
        }
    }

    [RelayCommand]
    private async Task RefreshAsync()
    {
        await _refreshGate.WaitAsync().ConfigureAwait(true);
        try
        {
            Tables.Clear();
            try
            {
                foreach (var summary in await _tableOrders.ListSummariesAsync().ConfigureAwait(true))
                {
                    Tables.Add(summary);
                }

                StatusMessage = "Tap a table to add items and print the bill when guests leave.";
            }
            catch (Exception ex)
            {
                for (var table = 1; table <= ITableOrderStore.TableCount; table++)
                {
                    Tables.Add(new TableOrderSummary { TableNumber = table });
                }

                StatusMessage = $"Showing tables (offline data): {ex.Message}";
            }
        }
        finally
        {
            _refreshGate.Release();
        }
    }

    [RelayCommand]
    private void OpenTable(TableOrderSummary? table)
    {
        if (table is null)
        {
            return;
        }

        _salesMode.SetMode(PosSalesMode.Dining);
        _tableSession.SelectTable(table.TableNumber);
        _navigation.NavigateTo("billing", preserveTableSession: true);
        StatusMessage = $"Opened Table {table.TableNumber}";
    }
}