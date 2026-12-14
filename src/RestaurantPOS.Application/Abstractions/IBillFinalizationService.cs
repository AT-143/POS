using RestaurantPOS.Contracts.Gst;

namespace RestaurantPOS.Application.Abstractions;

public interface IBillFinalizationService
{
    Task<FinalizeBillResponse> FinalizeAsync(FinalizeBillRequest request, CancellationToken cancellationToken = default);
}