using System.Text.Json;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RestaurantPOS.Client.Models;
using RestaurantPOS.Client.Services;
using RestaurantPOS.Gst;

namespace RestaurantPOS.Android.ViewModels;

public partial class PaymentViewModel(
    PosViewModel pos,
    ILocalOrderStore localOrderStore) : ObservableObject
{
    [ObservableProperty]
    private string _paymentMethod = "Cash";

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    [RelayCommand]
    private void SetMethod(string? method)
    {
        if (!string.IsNullOrWhiteSpace(method))
        {
            PaymentMethod = method;
        }
    }

    [RelayCommand]
    private async Task CompleteAsync()
    {
        var snapshot = pos.CurrentTaxSnapshot;
        if (snapshot is null || pos.CartLines.Count == 0)
        {
            StatusMessage = "Nothing to pay";
            return;
        }

        var payload = new PendingBillPayload
        {
            BillNumber = pos.BillNumber,
            TokenNumber = pos.TokenNumber,
            PaymentMethod = PaymentMethod,
            GrandTotal = pos.GrandTotal,
            TaxSnapshotJson = GstTaxSnapshotSerializer.Serialize(snapshot),
            DocumentType = snapshot.DocumentType.ToString(),
            CustomerName = string.IsNullOrWhiteSpace(pos.CustomerName) ? null : pos.CustomerName,
            CustomerPhone = string.IsNullOrWhiteSpace(pos.CustomerPhone) ? null : pos.CustomerPhone,
            DiscountAmount = pos.DiscountAmount,
            Lines = pos.CartLines.ToList(),
        };

        await localOrderStore.EnqueuePendingAsync(
            "bill.finalize",
            JsonSerializer.Serialize(payload),
            pos.BillNumber).ConfigureAwait(false);

        await localOrderStore.AddOrderHistoryAsync(
            new OrderHistoryEntry
            {
                Id = Guid.NewGuid(),
                BillNumber = pos.BillNumber,
                TokenNumber = pos.TokenNumber,
                GrandTotal = pos.GrandTotal,
                PaymentMethod = PaymentMethod,
                CompletedAtUtc = DateTimeOffset.UtcNow,
                SyncedToBranch = false,
            },
            JsonSerializer.Serialize(payload)).ConfigureAwait(false);

        pos.ClearCart();
        StatusMessage = $"Paid via {PaymentMethod}";
        await Shell.Current.Navigation.PopModalAsync().ConfigureAwait(false);
    }

    [RelayCommand]
    private Task CancelAsync() => Shell.Current.Navigation.PopModalAsync();
}