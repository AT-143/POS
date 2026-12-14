using RestaurantPOS.Contracts.Printing;
using RestaurantPOS.Domain.Entities.Printing;

namespace RestaurantPOS.Infrastructure.Services.Printing;

public static class PrintMapping
{
    public static PrinterDto ToDto(Printer printer) =>
        new(
            printer.Id,
            printer.Name,
            printer.ConnectionType.ToString(),
            printer.Address,
            printer.PaperWidthMm,
            printer.IsBillingPrinter,
            printer.IsKitchenPrinter,
            printer.KitchenStationId,
            printer.SupportsCashDrawer,
            printer.OpenCashDrawerOnReceipt,
            printer.IsActive,
            printer.LastStatus);

    public static PrintJobDto ToDto(PrintJob job) =>
        new(
            job.Id,
            job.PrinterId,
            job.JobType.ToString(),
            job.Status.ToString(),
            job.AttemptCount,
            job.LastError,
            job.CreatedAtUtc,
            job.CompletedAtUtc,
            job.IdempotencyKey);
}