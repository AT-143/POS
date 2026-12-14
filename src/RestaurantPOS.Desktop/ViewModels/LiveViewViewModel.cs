using System.Collections.ObjectModel;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RestaurantPOS.Contracts.Printing;
using RestaurantPOS.Desktop.Services;

namespace RestaurantPOS.Desktop.ViewModels;

public sealed partial class LiveViewViewModel : ViewModelBase, IDisposable
{
    private readonly IBranchKitchenClient _branchKitchen;
    private readonly IDemoKitchenBoard _demoKitchen;
    private readonly IApiSession _session;
    private readonly System.Timers.Timer _pollTimer;

    public LiveViewViewModel(IBranchKitchenClient branchKitchen, IDemoKitchenBoard demoKitchen, IApiSession session)
    {
        _branchKitchen = branchKitchen;
        _demoKitchen = demoKitchen;
        _session = session;
        _pollTimer = new System.Timers.Timer(8000) { AutoReset = true };
        _pollTimer.Elapsed += async (_, _) => await RefreshAsync().ConfigureAwait(false);
        _pollTimer.Start();
        _ = RefreshAsync();
    }

    public ObservableCollection<KotTicketSummaryDto> Tickets { get; } = [];

    [ObservableProperty]
    private string _statusMessage = "Live kitchen board";

    [RelayCommand]
    private async Task RefreshAsync()
    {
        try
        {
            await RefreshCoreAsync().ConfigureAwait(false);
        }
        catch
        {
            // Branch/API offline — ignore background poll errors
        }
    }

    private async Task RefreshCoreAsync()
    {
        var merged = new Dictionary<Guid, KotTicketSummaryDto>();
        foreach (var ticket in _demoKitchen.ListTickets())
        {
            merged[ticket.TicketId] = ticket;
        }

        if (_session.IsAuthenticated)
        {
            try
            {
                foreach (var ticket in await _branchKitchen.GetLiveTicketsAsync().ConfigureAwait(true))
                {
                    merged[ticket.TicketId] = ticket;
                }
            }
            catch
            {
                // Branch offline — demo board only
            }
        }

        var ordered = merged.Values.OrderBy(entry => entry.Status).ThenByDescending(entry => entry.TicketNumber).ToList();
        await System.Windows.Application.Current.Dispatcher.InvokeAsync(() =>
        {
            Tickets.Clear();
            foreach (var ticket in ordered)
            {
                Tickets.Add(ticket);
            }

            StatusMessage = Tickets.Count == 0
                ? "No active KOT tickets — send KOT from Billing."
                : $"Showing {Tickets.Count} ticket(s). Auto-refresh every 8s.";
        });
    }

    [RelayCommand]
    private async Task MarkReadyAsync(KotTicketSummaryDto? ticket)
    {
        if (ticket is null)
        {
            return;
        }

        _demoKitchen.TryUpdateStatus(ticket.TicketId, "Ready");
        if (_session.IsAuthenticated)
        {
            await _branchKitchen.UpdateKotStatusAsync(ticket.TicketId, "Ready").ConfigureAwait(true);
        }

        StatusMessage = $"Ticket {ticket.TicketNumber} marked Ready.";
        await RefreshAsync().ConfigureAwait(true);
    }

    [RelayCommand]
    private async Task MarkServedAsync(KotTicketSummaryDto? ticket)
    {
        if (ticket is null)
        {
            return;
        }

        _demoKitchen.TryUpdateStatus(ticket.TicketId, "Served");
        if (_session.IsAuthenticated)
        {
            await _branchKitchen.UpdateKotStatusAsync(ticket.TicketId, "Served").ConfigureAwait(true);
        }

        StatusMessage = $"Ticket {ticket.TicketNumber} completed.";
        await RefreshAsync().ConfigureAwait(true);
    }

    public void Dispose()
    {
        _pollTimer.Stop();
        _pollTimer.Dispose();
    }
}