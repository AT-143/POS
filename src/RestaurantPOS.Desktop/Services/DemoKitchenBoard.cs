using System.Collections.Concurrent;
using RestaurantPOS.Contracts.Printing;

namespace RestaurantPOS.Desktop.Services;

public interface IDemoKitchenBoard
{
    KotTicketSummaryDto AddTicket(
        string billNumber,
        string? tokenNumber,
        string orderType,
        IReadOnlyList<KotSendLineDto> lines,
        bool isIncremental);

    IReadOnlyList<KotTicketSummaryDto> ListTickets();

    bool TryUpdateStatus(Guid ticketId, string status);
}

public sealed class DemoKitchenBoard : IDemoKitchenBoard
{
    private readonly ConcurrentDictionary<Guid, KotTicketSummaryDto> _tickets = new();
    private int _ticketSequence = 1;

    public KotTicketSummaryDto AddTicket(
        string billNumber,
        string? tokenNumber,
        string orderType,
        IReadOnlyList<KotSendLineDto> lines,
        bool isIncremental)
    {
        var id = Guid.NewGuid();
        var number = $"KOT-{DateTime.Now:HHmmss}-{_ticketSequence++:000}";
        var dto = new KotTicketSummaryDto(
            id,
            number,
            "Pending",
            null,
            null,
            isIncremental,
            lines.Select(line => new KotTicketLineDto(line.ProductName, line.Quantity, false, isIncremental, line.Notes)).ToList());

        _tickets[id] = dto;
        return dto;
    }

    public IReadOnlyList<KotTicketSummaryDto> ListTickets() =>
        _tickets.Values.OrderByDescending(ticket => ticket.TicketNumber).ToList();

    public bool TryUpdateStatus(Guid ticketId, string status)
    {
        if (!_tickets.TryGetValue(ticketId, out var existing))
        {
            return false;
        }

        _tickets[ticketId] = existing with { Status = status };
        return true;
    }
}