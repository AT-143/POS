using RestaurantPOS.Contracts.Printing;
using RestaurantPOS.Domain.Enums;

namespace RestaurantPOS.Application.Abstractions.Printing;

public interface IPrintQueueService
{
    Task<PrintJobDto> EnqueueAsync(
        Guid printerId,
        PrintJobType jobType,
        string payloadJson,
        string idempotencyKey,
        Guid? kotTicketId = null,
        Guid? billId = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PrintJobDto>> ListAsync(PrintJobStatus? status, int take = 50, CancellationToken cancellationToken = default);

    Task<PrintJobDto?> RetryAsync(Guid jobId, CancellationToken cancellationToken = default);

    Task<int> ProcessNextBatchAsync(int batchSize, CancellationToken cancellationToken = default);
}