using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RestaurantPOS.Client.Models;
using RestaurantPOS.Client.Services;

namespace RestaurantPOS.Android.ViewModels;

public partial class HistoryViewModel(ILocalOrderStore localOrderStore) : ObservableObject
{
    public ObservableCollection<OrderHistoryEntry> Orders { get; } = [];

    [RelayCommand]
    private async Task RefreshAsync()
    {
        Orders.Clear();
        foreach (var entry in await localOrderStore.ListOrderHistoryAsync().ConfigureAwait(false))
        {
            Orders.Add(entry);
        }
    }
}