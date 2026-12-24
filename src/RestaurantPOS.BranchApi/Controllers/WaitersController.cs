using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantPOS.Application.Abstractions;
using RestaurantPOS.Application.Authorization;
using RestaurantPOS.Contracts.Waiters;

namespace RestaurantPOS.BranchApi.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/waiters")]
public sealed class WaitersController(IWaiterPresenceService presence) : ControllerBase
{
    [HttpGet("presence")]
    [Authorize(Policy = PermissionPolicies.OrdersWrite)]
    public async Task<ActionResult<IReadOnlyList<WaiterPresenceDto>>> ListPresence(CancellationToken cancellationToken) =>
        Ok(await presence.ListAsync(cancellationToken).ConfigureAwait(false));

    [HttpPost("presence")]
    [Authorize(Policy = PermissionPolicies.OrdersWrite)]
    public async Task<ActionResult<WaiterPresenceDto>> Heartbeat(
        [FromBody] WaiterPresenceHeartbeatRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var row = await presence.RecordHeartbeatAsync(request, cancellationToken).ConfigureAwait(false);
            return Ok(row);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}