using RestaurantPOS.Contracts.Printing;

namespace RestaurantPOS.Application.Abstractions.Printing;

public interface IKotWorkflowService
{
    Task<KotSendResponse> SendKotAsync(KotSendRequest request, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<KotTicketSummaryDto>> ListLiveTicketsAsync(CancellationToken cancellationToken = default);

    Task<bool> UpdateTicketStatusAsync(Guid ticketId, string status, CancellationToken cancellationToken = default);
}