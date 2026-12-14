using RestaurantPOS.Domain.Common;
using RestaurantPOS.Domain.Enums;

namespace RestaurantPOS.Domain.Entities.Printing;

public sealed class PrintJob : BranchScopedEntity
{
    public Guid PrinterId { get; set; }

    public PrintJobType JobType { get; set; }

    public PrintJobStatus Status { get; set; } = PrintJobStatus.Queued;

    public string PayloadJson { get; set; } = "{}";

    public string IdempotencyKey { get; set; } = string.Empty;

    public int AttemptCount { get; set; }

    public int MaxAttempts { get; set; } = 5;

    public string? LastError { get; set; }

    public DateTimeOffset? StartedAtUtc { get; set; }

    public DateTimeOffset? CompletedAtUtc { get; set; }

    public Guid? KotTicketId { get; set; }

    public Guid? BillId { get; set; }

    public Printer Printer { get; set; } = null!;
}