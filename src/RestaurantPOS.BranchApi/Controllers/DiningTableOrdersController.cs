using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantPOS.Application.Abstractions;
using RestaurantPOS.Application.Authorization;
using RestaurantPOS.Contracts.Dining;

namespace RestaurantPOS.BranchApi.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/dining/tables")]
public sealed class DiningTableOrdersController(IBranchTableOrderService tableOrders) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = PermissionPolicies.OrdersWrite)]
    public async Task<ActionResult<IReadOnlyList<DiningTableSummaryDto>>> ListSummaries(CancellationToken cancellationToken) =>
        Ok(await tableOrders.ListSummariesAsync(cancellationToken).ConfigureAwait(false));

    [HttpGet("{tableNumber:int}/order")]
    [Authorize(Policy = PermissionPolicies.OrdersWrite)]
    public async Task<ActionResult<DiningTableOrderDto>> GetOrder(int tableNumber, CancellationToken cancellationToken)
    {
        var order = await tableOrders.GetOrderAsync(tableNumber, cancellationToken).ConfigureAwait(false);
        return order is null ? NotFound() : Ok(order);
    }

    [HttpPut("{tableNumber:int}/order")]
    [Authorize(Policy = PermissionPolicies.OrdersWrite)]
    public async Task<ActionResult<DiningTableOrderDto>> UpsertOrder(
        int tableNumber,
        [FromBody] UpsertDiningTableOrderRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var order = await tableOrders.UpsertOrderAsync(tableNumber, request, cancellationToken).ConfigureAwait(false);
            return Ok(order);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("{tableNumber:int}/lines")]
    [Authorize(Policy = PermissionPolicies.OrdersWrite)]
    public async Task<ActionResult<DiningTableOrderDto>> AddLine(
        int tableNumber,
        [FromBody] AddDiningTableLineRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var order = await tableOrders.AddLineAsync(tableNumber, request, cancellationToken).ConfigureAwait(false);
            return Ok(order);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpDelete("{tableNumber:int}/order")]
    [Authorize(Policy = PermissionPolicies.OrdersWrite)]
    public async Task<IActionResult> ClearOrder(int tableNumber, CancellationToken cancellationToken)
    {
        try
        {
            await tableOrders.ClearOrderAsync(tableNumber, cancellationToken).ConfigureAwait(false);
            return NoContent();
        }
        catch (ArgumentOutOfRangeException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}