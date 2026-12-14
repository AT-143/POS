using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RestaurantPOS.Client.Models;
using RestaurantPOS.Client.Services;

namespace RestaurantPOS.Android.ViewModels;

public partial class TablesViewModel(
    IBranchPosApiClient branchApi,
    PosViewModel pos) : ObservableObject
{
    public ObservableCollection<DiningTableItem> Tables { get; } = [];

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    [RelayCommand]
    private async Task LoadAsync()
    {
        Tables.Clear();
        foreach (var table in await branchApi.GetTablesAsync().ConfigureAwait(false))
        {
            Tables.Add(table);
        }

        StatusMessage = Tables.Count == 0 ? "No tables (offline cache or branch unavailable)." : $"{Tables.Count} table(s)";
    }

    [RelayCommand]
    private void SelectTable(DiningTableItem? table)
    {
        if (table is null)
        {
            return;
        }

        pos.SelectedTableId = table.Id;
        pos.SelectedTableName = table.Name;
        pos.OrderType = PosOrderType.DineIn;
        StatusMessage = $"Table {table.Name} selected for new orders.";
    }
}