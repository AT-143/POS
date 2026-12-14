using Microsoft.AspNetCore.Mvc;
using RestaurantPOS.Application.Abstractions;
using RestaurantPOS.Contracts.Auth;

namespace RestaurantPOS.CloudApi.Controllers;

[ApiController]
[Route("api/v1/auth")]
public sealed class AuthController(IAuthService authService) : ControllerBase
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
}