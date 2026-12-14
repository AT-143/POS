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
        _navigation.CurrentViewModelChanged += () =>
        {
            if (string.Equals(_navigation.CurrentRoute, "dining", StringComparison.OrdinalIgnoreCase))
            {
                _ = RefreshAsync();
            }
        };

        _salesMode.ModeChanged += (_, _) => NotifySalesMode();
        _ = RefreshAsync();
        NotifySalesMode();
    }

    public bool IsDiningSalesMode => _salesMode.Mode == PosSalesMode.Dining;

    public bool IsTakeawaySalesMode => _salesMode.Mode == PosSalesMode.Takeaway;

    public ObservableCollection<TableOrderSummary> Tables { get; } = [];

    private void NotifySalesMode()
    {
        OnPropertyChanged(nameof(IsDiningSalesMode));
        OnPropertyChanged(nameof(IsTakeawaySalesMode));
    }

    [RelayCommand]
    private void SetSalesMode(string mode)
    {
        if (!Enum.TryParse<PosSalesMode>(mode, out var parsed))
        {
            return;
        }

        _salesMode.SetMode(parsed);
        if (parsed == PosSalesMode.Takeaway)
        {
            _tableSession.ClearSession();
            _navigation.NavigateTo("billing");
        }
    }

    [ObservableProperty]
    private string _statusMessage = "Tap a table to add items and print the bill when guests leave.";

    [RelayCommand]
    private async Task RefreshAsync()
    {
        Tables.Clear();
        try
        {
            foreach (var summary in await _tableOrders.ListSummariesAsync().ConfigureAwait(true))
            {
                Tables.Add(summary);
            }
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