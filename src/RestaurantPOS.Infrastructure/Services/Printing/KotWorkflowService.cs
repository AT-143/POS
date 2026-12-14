using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using RestaurantPOS.Application.Abstractions;
using RestaurantPOS.Application.Abstractions.Printing;
using RestaurantPOS.Contracts.Printing;
using RestaurantPOS.Domain.Entities.Kitchen;
using RestaurantPOS.Domain.Entities.Operations;
using RestaurantPOS.Domain.Enums;
using RestaurantPOS.Infrastructure.Persistence;
using RestaurantPOS.Printing.Models;

namespace RestaurantPOS.Infrastructure.Services.Printing;

public sealed class KotWorkflowService(
    BranchDbContext dbContext,
    ITenantContext tenantContext,
    KotRoutingService routingService,
    IPrintQueueService printQueueService) : IKotWorkflowService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<KotSendResponse> SendKotAsync(KotSendRequest request, CancellationToken cancellationToken = default)
    {
        EnsureTenant();

        var duplicatePrefix = $"{request.IdempotencyKey}:";
        var existingTickets = await dbContext.KotTickets.AsNoTracking()
            .Include(ticket => ticket.Items)
            .Where(ticket => ticket.BranchId == tenantContext.BranchId && ticket.IdempotencyKey.StartsWith(duplicatePrefix))
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        if (existingTickets.Count > 0)
        {
            var orderId = existingTickets[0].OrderId;
            var jobs = await dbContext.PrintJobs.AsNoTracking()
                .Where(job => job.BranchId == tenantContext.BranchId && job.IdempotencyKey.StartsWith(duplicatePrefix))
                .Select(job => job.Id)
                .ToListAsync(cancellationToken)
                .ConfigureAwait(false);
            return new KotSendResponse(orderId, existingTickets.Select(ToSummary).ToList(), jobs);
        }

        var order = await dbContext.Orders
            .FirstOrDefaultAsync(
                entry => entry.BranchId == tenantContext.BranchId && entry.OrderNumber == request.BillNumber,
                cancellationToken)
            .ConfigureAwait(false);

        if (order is null)
        {
            order = new Order
            {
                Id = Guid.NewGuid(),
                OrganizationId = tenantContext.OrganizationId!.Value,
                BranchId = tenantContext.BranchId!.Value,
                OrderNumber = request.BillNumber,
                TokenNumber = request.TokenNumber,
                OrderType = Enum.TryParse<OrderType>(request.OrderType, out var orderType) ? orderType : OrderType.DineIn,
                Status = OrderStatus.InKitchen,
            };
            dbContext.Orders.Add(order);
        }
        else
        {
            order.Status = OrderStatus.InKitchen;
            order.TokenNumber ??= request.TokenNumber;
        }

        var ticketIds = await dbContext.KotTickets.AsNoTracking()
            .Where(ticket => ticket.OrderId == order.Id)
            .Select(ticket => ticket.Id)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        var previousQty = await dbContext.KotTicketItems.AsNoTracking()
            .Where(item => ticketIds.Contains(item.KotTicketId) && !item.IsCancelled)
            .GroupBy(item => item.ProductId)
            .Select(group => new { ProductId = group.Key, Quantity = group.Sum(x => x.Quantity) })
            .ToDictionaryAsync(x => x.ProductId ?? Guid.Empty, x => x.Quantity, cancellationToken)
            .ConfigureAwait(false);

        var deltaLines = new List<KotSendLineDto>();
        foreach (var line in request.Lines)
        {
            var printed = previousQty.GetValueOrDefault(line.ProductId);
            var delta = line.Quantity - printed;
            if (delta > 0)
            {
                deltaLines.Add(line with { Quantity = delta });
            }
        }

        if (deltaLines.Count == 0)
        {
            deltaLines.AddRange(request.Lines);
        }

        var routed = await routingService.RouteAsync(
            deltaLines,
            tenantContext.OrganizationId!.Value,
            tenantContext.BranchId!.Value,
            cancellationToken).ConfigureAwait(false);

        var ticketSummaries = new List<KotTicketSummaryDto>();
        var jobIds = new List<Guid>();
        var ticketCounter = await dbContext.KotTickets.CountAsync(
            ticket => ticket.BranchId == tenantContext.BranchId,
            cancellationToken).ConfigureAwait(false);

        foreach (var (printerId, lines) in routed)
        {
            ticketCounter += 1;
            var ticketNumber = $"KOT-{ticketCounter:D5}";
            var ticketKey = $"{request.IdempotencyKey}:{printerId}";

            var ticket = new KotTicket
            {
                Id = Guid.NewGuid(),
                OrganizationId = tenantContext.OrganizationId!.Value,
                BranchId = tenantContext.BranchId!.Value,
                OrderId = order.Id,
                TicketNumber = ticketNumber,
                PrinterId = printerId,
                Status = KotTicketStatus.SentToKitchen,
                IsIncremental = previousQty.Count > 0,
                IdempotencyKey = ticketKey,
            };

            foreach (var line in lines)
            {
                ticket.Items.Add(new KotTicketItem
                {
                    Id = Guid.NewGuid(),
                    OrganizationId = ticket.OrganizationId,
                    BranchId = ticket.BranchId,
                    KotTicketId = ticket.Id,
                    OrderItemId = Guid.NewGuid(),
                    ProductId = line.ProductId,
                    CategoryId = line.CategoryId,
                    ItemName = line.ProductName,
                    Quantity = line.Quantity,
                    Notes = line.Notes,
                    IsIncremental = ticket.IsIncremental,
                });
            }

            dbContext.KotTickets.Add(ticket);

            var printDoc = new KotPrintDocument
            {
                TicketNumber = ticketNumber,
                OrderNumber = order.OrderNumber,
                TokenNumber = order.TokenNumber,
                KitchenStation = "Kitchen",
                IsIncremental = ticket.IsIncremental,
                Lines = ticket.Items.Select(item => new KotPrintLine
                {
                    ItemName = item.ItemName,
                    Quantity = item.Quantity,
                    Notes = item.Notes,
                    IsIncremental = item.IsIncremental,
                }).ToList(),
            };

            var printer = await dbContext.Printers.AsNoTracking()
                .FirstAsync(printer => printer.Id == printerId, cancellationToken)
                .ConfigureAwait(false);

            var job = await printQueueService.EnqueueAsync(
                printerId,
                PrintJobType.Kot,
                JsonSerializer.Serialize(new KotPrintJobPayload(printDoc, printer.PaperWidthMm), JsonOptions),
                ticketKey,
                ticket.Id,
                cancellationToken: cancellationToken).ConfigureAwait(false);

            jobIds.Add(job.Id);
            ticketSummaries.Add(ToSummary(ticket));
        }

        await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new KotSendResponse(order.Id, ticketSummaries, jobIds);
    }

    public async Task<IReadOnlyList<KotTicketSummaryDto>> ListLiveTicketsAsync(CancellationToken cancellationToken = default)
    {
        EnsureTenant();
        var tickets = await dbContext.KotTickets.AsNoTracking()
            .Include(ticket => ticket.Items)
            .Where(ticket => ticket.OrganizationId == tenantContext.OrganizationId
                && ticket.BranchId == tenantContext.BranchId
                && ticket.Status != KotTicketStatus.Served
                && ticket.Status != KotTicketStatus.Cancelled)
            .OrderByDescending(ticket => ticket.CreatedAtUtc)
            .Take(100)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        return tickets.Select(ToSummary).ToList();
    }

    public async Task<bool> UpdateTicketStatusAsync(Guid ticketId, string status, CancellationToken cancellationToken = default)
    {
        EnsureTenant();
        if (!Enum.TryParse<KotTicketStatus>(status, true, out var parsed))
        {
            return false;
        }

        var ticket = await dbContext.KotTickets.FirstOrDefaultAsync(
            entry => entry.Id == ticketId
                && entry.OrganizationId == tenantContext.OrganizationId
                && entry.BranchId == tenantContext.BranchId,
            cancellationToken).ConfigureAwait(false);

        if (ticket is null)
        {
            return false;
        }

        ticket.Status = parsed;
        await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }

    private async Task<IReadOnlyList<KotTicketSummaryDto>> LoadTicketsForKeyAsync(string keyPrefix, CancellationToken cancellationToken)
    {
        var tickets = await dbContext.KotTickets.AsNoTracking()
            .Include(ticket => ticket.Items)
            .Where(ticket => ticket.BranchId == tenantContext.BranchId && ticket.IdempotencyKey.StartsWith(keyPrefix))
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        return tickets.Select(ToSummary).ToList();
    }

    private static KotTicketSummaryDto ToSummary(KotTicket ticket) =>
        new(
            ticket.Id,
            ticket.TicketNumber,
            ticket.Status.ToString(),
            ticket.PrinterId,
            ticket.KitchenStationId,
            ticket.IsIncremental,
            ticket.Items.Select(item => new KotTicketLineDto(item.ItemName, item.Quantity, item.IsCancelled, item.IsIncremental, item.Notes)).ToList());

    private void EnsureTenant()
    {
        if (tenantContext.OrganizationId is null || tenantContext.BranchId is null)
        {
            throw new InvalidOperationException("Tenant context is required.");
        }
    }

    private sealed record KotPrintJobPayload(KotPrintDocument Document, int PaperWidthMm);
}