using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantPOS.Application.Abstractions;
using RestaurantPOS.Application.Abstractions.Printing;
using RestaurantPOS.Application.Authorization;
using RestaurantPOS.Contracts.Printing;
using RestaurantPOS.Domain.Entities.Kitchen;
using RestaurantPOS.Domain.Entities.Printing;
using RestaurantPOS.Domain.Enums;
using RestaurantPOS.Infrastructure.Persistence;
using RestaurantPOS.Infrastructure.Services.Printing;
using RestaurantPOS.Printing.Discovery;
using System.Text.Json;

namespace RestaurantPOS.BranchApi.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/printers")]
public sealed class PrintersController(BranchDbContext dbContext, ITenantContext tenantContext, IPrintQueueService printQueue) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = PermissionPolicies.PrintersWrite)]
    public async Task<ActionResult<IEnumerable<PrinterDto>>> List(CancellationToken cancellationToken)
    {
        EnsureTenant();
        var printers = await dbContext.Printers.AsNoTracking()
            .Where(printer => printer.OrganizationId == tenantContext.OrganizationId && printer.BranchId == tenantContext.BranchId)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        return Ok(printers.Select(PrintMapping.ToDto));
    }

    [HttpPost]
    [Authorize(Policy = PermissionPolicies.PrintersWrite)]
    public async Task<ActionResult<PrinterDto>> Create([FromBody] UpsertPrinterRequest request, CancellationToken cancellationToken)
    {
        EnsureTenant();
        var entity = MapPrinter(new Printer { Id = Guid.NewGuid() }, request);
        entity.OrganizationId = tenantContext.OrganizationId!.Value;
        entity.BranchId = tenantContext.BranchId!.Value;
        dbContext.Printers.Add(entity);
        await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Ok(PrintMapping.ToDto(entity));
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = PermissionPolicies.PrintersWrite)]
    public async Task<ActionResult<PrinterDto>> Update(Guid id, [FromBody] UpsertPrinterRequest request, CancellationToken cancellationToken)
    {
        EnsureTenant();
        var entity = await dbContext.Printers.FirstOrDefaultAsync(
            printer => printer.Id == id && printer.BranchId == tenantContext.BranchId,
            cancellationToken).ConfigureAwait(false);
        if (entity is null)
        {
            return NotFound();
        }

        MapPrinter(entity, request);
        await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Ok(PrintMapping.ToDto(entity));
    }

    [HttpPost("{id:guid}/test")]
    [Authorize(Policy = PermissionPolicies.PrintersWrite)]
    public async Task<ActionResult<PrintJobDto>> TestPrint(Guid id, CancellationToken cancellationToken)
    {
        var job = await printQueue.EnqueueAsync(
            id,
            PrintJobType.TestPrint,
            "{}",
            $"test:{id}:{DateTimeOffset.UtcNow:yyyyMMddHHmmss}",
            cancellationToken: cancellationToken).ConfigureAwait(false);
        return Ok(job);
    }

    [HttpGet("discover/windows")]
    [Authorize(Policy = PermissionPolicies.PrintersWrite)]
    public ActionResult<IEnumerable<string>> DiscoverWindows() =>
        Ok(WindowsPrinterDiscovery.ListInstalledPrinters());

    private static Printer MapPrinter(Printer entity, UpsertPrinterRequest request)
    {
        entity.Name = request.Name;
        entity.ConnectionType = Enum.Parse<PrinterConnectionType>(request.ConnectionType, true);
        entity.Address = request.Address;
        entity.PaperWidthMm = request.PaperWidthMm;
        entity.IsBillingPrinter = request.IsBillingPrinter;
        entity.IsKitchenPrinter = request.IsKitchenPrinter;
        entity.KitchenStationId = request.KitchenStationId;
        entity.SupportsCashDrawer = request.SupportsCashDrawer;
        entity.OpenCashDrawerOnReceipt = request.OpenCashDrawerOnReceipt;
        entity.IsActive = request.IsActive;
        return entity;
    }

    private void EnsureTenant()
    {
        if (tenantContext.OrganizationId is null || tenantContext.BranchId is null)
        {
            throw new InvalidOperationException("Tenant context required.");
        }
    }
}

[ApiController]
[Authorize]
[Route("api/v1/kitchen/stations")]
public sealed class KitchenStationsController(BranchDbContext dbContext, ITenantContext tenantContext) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = PermissionPolicies.PrintersWrite)]
    public async Task<ActionResult<IEnumerable<KitchenStationDto>>> List(CancellationToken cancellationToken)
    {
        var items = await dbContext.KitchenStations.AsNoTracking()
            .Where(station => station.OrganizationId == tenantContext.OrganizationId && station.BranchId == tenantContext.BranchId)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        return Ok(items.Select(station => new KitchenStationDto(station.Id, station.Name, station.Code, station.DefaultPrinterId, station.IsActive)));
    }

    [HttpPost]
    [Authorize(Policy = PermissionPolicies.PrintersWrite)]
    public async Task<ActionResult<KitchenStationDto>> Create([FromBody] UpsertKitchenStationRequest request, CancellationToken cancellationToken)
    {
        var entity = new KitchenStation
        {
            Id = Guid.NewGuid(),
            OrganizationId = tenantContext.OrganizationId!.Value,
            BranchId = tenantContext.BranchId!.Value,
            Name = request.Name,
            Code = request.Code,
            DefaultPrinterId = request.DefaultPrinterId,
            IsActive = request.IsActive,
        };
        dbContext.KitchenStations.Add(entity);
        await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Ok(new KitchenStationDto(entity.Id, entity.Name, entity.Code, entity.DefaultPrinterId, entity.IsActive));
    }
}

[ApiController]
[Authorize]
[Route("api/v1/kot")]
public sealed class KotController(IKotWorkflowService kotWorkflow) : ControllerBase
{
    [HttpPost("send")]
    [Authorize(Policy = PermissionPolicies.OrdersWrite)]
    public async Task<ActionResult<KotSendResponse>> Send([FromBody] KotSendRequest request, CancellationToken cancellationToken) =>
        Ok(await kotWorkflow.SendKotAsync(request, cancellationToken).ConfigureAwait(false));

    [HttpGet("live")]
    [Authorize(Policy = PermissionPolicies.KitchenRead)]
    public async Task<ActionResult<IEnumerable<KotTicketSummaryDto>>> Live(CancellationToken cancellationToken) =>
        Ok(await kotWorkflow.ListLiveTicketsAsync(cancellationToken).ConfigureAwait(false));

    [HttpPatch("tickets/{id:guid}/status")]
    [Authorize(Policy = PermissionPolicies.OrdersWrite)]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromQuery] string status, CancellationToken cancellationToken) =>
        await kotWorkflow.UpdateTicketStatusAsync(id, status, cancellationToken).ConfigureAwait(false)
            ? NoContent()
            : NotFound();
}

[ApiController]
[Authorize]
[Route("api/v1/print-jobs")]
public sealed class PrintJobsController(IPrintQueueService printQueue) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = PermissionPolicies.PrintersWrite)]
    public async Task<ActionResult<IEnumerable<PrintJobDto>>> List([FromQuery] string? status, CancellationToken cancellationToken)
    {
        PrintJobStatus? parsed = null;
        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<PrintJobStatus>(status, true, out var value))
        {
            parsed = value;
        }

        return Ok(await printQueue.ListAsync(parsed, cancellationToken: cancellationToken).ConfigureAwait(false));
    }

    [HttpPost("{id:guid}/retry")]
    [Authorize(Policy = PermissionPolicies.PrintersWrite)]
    public async Task<ActionResult<PrintJobDto>> Retry(Guid id, CancellationToken cancellationToken)
    {
        var job = await printQueue.RetryAsync(id, cancellationToken).ConfigureAwait(false);
        return job is null ? NotFound() : Ok(job);
    }

    [HttpPost("reprint-bill")]
    [Authorize(Policy = PermissionPolicies.BillsWrite)]
    public async Task<ActionResult<PrintJobDto>> ReprintBill([FromBody] BillReprintRequest request, CancellationToken cancellationToken)
    {
        var payload = JsonSerializer.Serialize(new { request.BillNumber });
        var job = await printQueue.EnqueueAsync(
            request.PrinterId,
            PrintJobType.BillReprint,
            payload,
            request.IdempotencyKey,
            cancellationToken: cancellationToken).ConfigureAwait(false);
        return Ok(job);
    }
}