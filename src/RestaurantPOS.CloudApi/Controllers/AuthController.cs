using Microsoft.AspNetCore.Mvc;
using RestaurantPOS.Application.Abstractions;
using RestaurantPOS.Contracts.Auth;

namespace RestaurantPOS.CloudApi.Controllers;

[ApiController]
[Route("api/v1/auth")]
public sealed class AuthController(IAuthService authService, IWebHostEnvironment environment) : ControllerBase
{
    [HttpPost("login")]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<LoginResponse>> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await authService.LoginAsync(request, cancellationToken).ConfigureAwait(false));
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }

    [HttpPost("refresh")]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<LoginResponse>> Refresh(
        [FromBody] RefreshTokenRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await authService.RefreshAsync(request, cancellationToken).ConfigureAwait(false));
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }

    [HttpPost("devices/register")]
    [ProducesResponseType(typeof(DeviceRegistrationResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<DeviceRegistrationResponse>> RegisterDevice(
        [FromBody] DeviceRegistrationRequest request,
        CancellationToken cancellationToken) =>
        Ok(await authService.RegisterDeviceAsync(request, cancellationToken).ConfigureAwait(false));

    /// <summary>LAN waiter/mobile: no password when branch + cloud APIs are on the same trusted Wi‑Fi (Development).</summary>
    [HttpPost("lan-access")]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<LoginResponse>> LanAccess(CancellationToken cancellationToken)
    {
        if (!environment.IsDevelopment())
        {
            return NotFound();
        }

        try
        {
            return Ok(await authService.IssueLanAccessAsync(cancellationToken).ConfigureAwait(false));
        }
        catch (InvalidOperationException ex)
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable, new { message = ex.Message });
        }
    }
}