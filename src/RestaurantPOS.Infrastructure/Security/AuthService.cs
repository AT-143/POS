using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using RestaurantPOS.Application.Abstractions;
using RestaurantPOS.Application.Configuration;
using RestaurantPOS.Contracts.Auth;
using RestaurantPOS.Domain.Constants;
using RestaurantPOS.Domain.Entities.Devices;
using RestaurantPOS.Infrastructure.Persistence;

namespace RestaurantPOS.Infrastructure.Security;

public sealed class AuthService(
    CloudDbContext dbContext,
    IJwtTokenService jwtTokenService,
    IOptions<JwtOptions> jwtOptions) : IAuthService
{
    public async Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var user = await dbContext.Users
            .Include(entity => entity.UserRoles)
            .ThenInclude(entity => entity.Role)
            .ThenInclude(entity => entity.RolePermissions)
            .ThenInclude(entity => entity.Permission)
            .FirstOrDefaultAsync(entity => entity.Email == normalizedEmail && entity.IsActive, cancellationToken)
            .ConfigureAwait(false)
            ?? throw new UnauthorizedAccessException("Invalid credentials.");

        if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedAccessException("Invalid credentials.");
        }

        return await IssueTokensForUserAsync(user, cancellationToken).ConfigureAwait(false);
    }

    public async Task<LoginResponse> IssueLanAccessAsync(CancellationToken cancellationToken = default)
    {
        var user = await dbContext.Users
            .Include(entity => entity.UserRoles)
            .ThenInclude(entity => entity.Role)
            .ThenInclude(entity => entity.RolePermissions)
            .ThenInclude(entity => entity.Permission)
            .Where(entity => entity.IsActive)
            .OrderBy(entity => entity.Email == "admin@demo.local" ? 0 : 1)
            .ThenBy(entity => entity.Email)
            .FirstOrDefaultAsync(cancellationToken)
            .ConfigureAwait(false)
            ?? throw new InvalidOperationException("No active user in cloud database.");

        return await IssueTokensForUserAsync(user, cancellationToken).ConfigureAwait(false);
    }

    private async Task<LoginResponse> IssueTokensForUserAsync(
        Domain.Entities.Identity.UserAccount user,
        CancellationToken cancellationToken)
    {
        var permissions = user.UserRoles
            .SelectMany(entity => entity.Role.RolePermissions)
            .Select(entity => entity.Permission.Code)
            .Distinct(StringComparer.Ordinal)
            .ToList();

        var (accessToken, expiresAtUtc) = jwtTokenService.CreateAccessToken(
            user.Id,
            user.OrganizationId,
            user.BranchId,
            permissions);

        var refreshToken = jwtTokenService.GenerateRefreshToken();
        dbContext.RefreshTokens.Add(new Domain.Entities.Identity.RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            TokenHash = jwtTokenService.HashToken(refreshToken),
            CreatedAtUtc = DateTimeOffset.UtcNow,
            ExpiresAtUtc = DateTimeOffset.UtcNow.AddDays(jwtOptions.Value.RefreshTokenDays),
        });

        await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return new LoginResponse(
            accessToken,
            refreshToken,
            expiresAtUtc,
            user.Id,
            user.OrganizationId,
            user.BranchId,
            permissions);
    }

    public async Task<LoginResponse> RefreshAsync(RefreshTokenRequest request, CancellationToken cancellationToken = default)
    {
        var tokenHash = jwtTokenService.HashToken(request.RefreshToken);
        var existing = await dbContext.RefreshTokens
            .Include(entity => entity.User)
            .ThenInclude(entity => entity.UserRoles)
            .ThenInclude(entity => entity.Role)
            .ThenInclude(entity => entity.RolePermissions)
            .ThenInclude(entity => entity.Permission)
            .FirstOrDefaultAsync(entity => entity.TokenHash == tokenHash, cancellationToken)
            .ConfigureAwait(false)
            ?? throw new UnauthorizedAccessException("Refresh token not found.");

        if (!existing.IsActive)
        {
            throw new UnauthorizedAccessException("Refresh token is expired or revoked.");
        }

        existing.RevokedAtUtc = DateTimeOffset.UtcNow;

        var user = existing.User;
        var permissions = user.UserRoles
            .SelectMany(entity => entity.Role.RolePermissions)
            .Select(entity => entity.Permission.Code)
            .Distinct(StringComparer.Ordinal)
            .ToList();

        var (accessToken, expiresAtUtc) = jwtTokenService.CreateAccessToken(
            user.Id,
            user.OrganizationId,
            user.BranchId,
            permissions);

        var newRefreshToken = jwtTokenService.GenerateRefreshToken();
        var newHash = jwtTokenService.HashToken(newRefreshToken);
        existing.ReplacedByTokenHash = newHash;

        dbContext.RefreshTokens.Add(new Domain.Entities.Identity.RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            TokenHash = newHash,
            CreatedAtUtc = DateTimeOffset.UtcNow,
            ExpiresAtUtc = DateTimeOffset.UtcNow.AddDays(jwtOptions.Value.RefreshTokenDays),
        });

        await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return new LoginResponse(
            accessToken,
            newRefreshToken,
            expiresAtUtc,
            user.Id,
            user.OrganizationId,
            user.BranchId,
            permissions);
    }

    public async Task<DeviceRegistrationResponse> RegisterDeviceAsync(
        DeviceRegistrationRequest request,
        CancellationToken cancellationToken = default)
    {
        if (!string.Equals(request.RegistrationCode, "DEV-REGISTER", StringComparison.Ordinal))
        {
            return new DeviceRegistrationResponse(Guid.Empty, false, "Invalid registration code.");
        }

        var exists = await dbContext.Devices
            .FirstOrDefaultAsync(
                entity => entity.OrganizationId == request.OrganizationId
                    && entity.BranchId == request.BranchId
                    && entity.DeviceKey == request.DeviceKey,
                cancellationToken)
            .ConfigureAwait(false);

        if (exists is not null)
        {
            exists.IsRegistered = true;
            exists.RegisteredAtUtc = DateTimeOffset.UtcNow;
            exists.Name = request.Name;
            exists.Platform = request.Platform;
            await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return new DeviceRegistrationResponse(exists.Id, true, "Device re-registered.");
        }

        var device = new Device
        {
            OrganizationId = request.OrganizationId,
            BranchId = request.BranchId,
            DeviceKey = request.DeviceKey,
            Name = request.Name,
            Platform = request.Platform,
            IsRegistered = true,
            RegisteredAtUtc = DateTimeOffset.UtcNow,
        };

        dbContext.Devices.Add(device);
        await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return new DeviceRegistrationResponse(device.Id, true, "Device registered.");
    }
}