using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using RestaurantPOS.Application.Abstractions;
using RestaurantPOS.Application.Abstractions.Printing;
using RestaurantPOS.Contracts.Printing;
using RestaurantPOS.Domain.Entities.Kitchen;
using RestaurantPOS.Domain.Entities.Printing;
using RestaurantPOS.Domain.Enums;
using RestaurantPOS.Infrastructure.Persistence;
using RestaurantPOS.Printing.EscPos;
using RestaurantPOS.Printing.Models;
using RestaurantPOS.Printing.Rendering;
using RestaurantPOS.Printing.Transport;

namespace RestaurantPOS.Infrastructure.Services.Printing;

public sealed class PrintQueueService(
    BranchDbContext dbContext,
    ITenantContext tenantContext,
    PrinterTransportRouter transportRouter) : IPrintQueueService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<PrintJobDto> EnqueueAsync(
        Guid printerId,
        PrintJobType jobType,
        string payloadJson,
        string idempotencyKey,
        Guid? kotTicketId = null,
        Guid? billId = null,
        CancellationToken cancellationToken = default)
    {
        EnsureTenant();

        var existing = await dbContext.PrintJobs
            .AsNoTracking()
            .FirstOrDefaultAsync(
                job => job.BranchId == tenantContext.BranchId && job.IdempotencyKey == idempotencyKey,
                cancellationToken)
            .ConfigureAwait(false);

        if (existing is not null)
        {
            return PrintMapping.ToDto(existing);
        }

        var job = new PrintJob
        {
            Id = Guid.NewGuid(),
            OrganizationId = tenantContext.OrganizationId!.Value,
            BranchId = tenantContext.BranchId!.Value,
            PrinterId = printerId,
            JobType = jobType,
            PayloadJson = payloadJson,
            IdempotencyKey = idempotencyKey,
            KotTicketId = kotTicketId,
            BillId = billId,
            Status = PrintJobStatus.Queued,
        };

        dbContext.PrintJobs.Add(job);
        await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return PrintMapping.ToDto(job);
    }

    public async Task<IReadOnlyList<PrintJobDto>> ListAsync(PrintJobStatus? status, int take = 50, CancellationToken cancellationToken = default)
    {
        EnsureTenant();
        var query = dbContext.PrintJobs.AsNoTracking()
            .Where(job => job.OrganizationId == tenantContext.OrganizationId && job.BranchId == tenantContext.BranchId);

        if (status is not null)
        {
            query = query.Where(job => job.Status == status);
        }

        var items = await query
            .OrderByDescending(job => job.CreatedAtUtc)
            .Take(take)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        return items.Select(PrintMapping.ToDto).ToList();
    }

    public async Task<PrintJobDto?> RetryAsync(Guid jobId, CancellationToken cancellationToken = default)
    {
        EnsureTenant();
        var job = await dbContext.PrintJobs.FirstOrDefaultAsync(
            entry => entry.Id == jobId
                && entry.OrganizationId == tenantContext.OrganizationId
                && entry.BranchId == tenantContext.BranchId,
            cancellationToken)
            .ConfigureAwait(false);

        if (job is null)
        {
            return null;
        }

        job.Status = PrintJobStatus.Queued;
        job.LastError = null;
        await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return PrintMapping.ToDto(job);
    }

    public async Task<int> ProcessNextBatchAsync(int batchSize, CancellationToken cancellationToken = default)
    {
        var jobs = await dbContext.PrintJobs
            .Include(job => job.Printer)
            .Where(job => job.Status == PrintJobStatus.Queued
                || (job.Status == PrintJobStatus.Failed && job.AttemptCount < job.MaxAttempts))
            .OrderBy(job => job.CreatedAtUtc)
            .Take(batchSize)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        var processed = 0;
        foreach (var job in jobs)
        {
            job.Status = PrintJobStatus.Printing;
            job.StartedAtUtc = DateTimeOffset.UtcNow;
            job.AttemptCount += 1;
            await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

            try
            {
                var bytes = RenderJobPayload(job);
                var endpoint = new PrinterEndpoint
                {
                    ConnectionType = job.Printer.ConnectionType,
                    Address = job.Printer.Address,
                    PaperWidthMm = job.Printer.PaperWidthMm,
                    OpenCashDrawerAfterPrint = job.JobType is PrintJobType.CustomerReceipt or PrintJobType.BillReprint
                        && job.Printer.OpenCashDrawerOnReceipt,
                    SupportsCashDrawer = job.Printer.SupportsCashDrawer,
                };

                var result = await transportRouter.SendAsync(endpoint, bytes, cancellationToken).ConfigureAwait(false);
                if (!result.Success)
                {
                    throw new InvalidOperationException(result.ErrorMessage ?? "Print failed.");
                }

                job.Status = PrintJobStatus.Printed;
                job.CompletedAtUtc = DateTimeOffset.UtcNow;
                job.LastError = null;
                job.Printer.LastStatus = result.StatusDetail ?? "OK";
                job.Printer.LastStatusAtUtc = DateTimeOffset.UtcNow;

                if (job.KotTicketId is not null)
                {
                    var ticket = await dbContext.KotTickets.FirstOrDefaultAsync(t => t.Id == job.KotTicketId, cancellationToken)
                        .ConfigureAwait(false);
                    if (ticket is not null)
                    {
                        ticket.IsPrinted = true;
                        ticket.PrintedAtUtc = DateTimeOffset.UtcNow;
                        ticket.Status = KotTicketStatus.Preparing;
                    }
                }
            }
            catch (Exception ex)
            {
                job.Status = PrintJobStatus.Failed;
                job.LastError = ex.Message;
                job.Printer.LastStatus = ex.Message;
                job.Printer.LastStatusAtUtc = DateTimeOffset.UtcNow;
            }

            await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            processed += 1;
        }

        return processed;
    }

    private static byte[] RenderJobPayload(PrintJob job)
    {
        if (job.JobType is PrintJobType.TestPrint)
        {
            return new EscPosBuilder(job.Printer.PaperWidthMm)
                .Initialize()
                .Center("RestaurantPOS test print")
                .TextLine($"Printer: {job.Printer.Name}")
                .TextLine(DateTimeOffset.Now.ToString("G"))
                .Build();
        }

        if (job.JobType is PrintJobType.Kot)
        {
            var payload = JsonSerializer.Deserialize<KotPrintJobPayload>(job.PayloadJson, JsonOptions)
                ?? throw new InvalidOperationException("Invalid KOT payload.");
            return KotTicketRenderer.RenderEscPos(payload.Document, payload.PaperWidthMm);
        }

        if (job.JobType is PrintJobType.CustomerReceipt or PrintJobType.BillReprint)
        {
            var text = JsonSerializer.Deserialize<ReceiptPrintPayload>(job.PayloadJson, JsonOptions);
            if (text?.EscPosBase64 is not null)
            {
                return Convert.FromBase64String(text.EscPosBase64);
            }
        }

        return new EscPosBuilder(job.Printer.PaperWidthMm)
            .Initialize()
            .TextLine("Empty print payload")
            .Build();
    }

    private void EnsureTenant()
    {
        if (tenantContext.OrganizationId is null || tenantContext.BranchId is null)
        {
            throw new InvalidOperationException("Tenant context is required.");
        }
    }

    private sealed record KotPrintJobPayload(KotPrintDocument Document, int PaperWidthMm);

    private sealed record ReceiptPrintPayload(string? EscPosBase64);
}