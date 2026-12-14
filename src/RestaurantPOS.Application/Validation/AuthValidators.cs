using FluentValidation;
using RestaurantPOS.Contracts.Auth;

namespace RestaurantPOS.Application.Validation;

public sealed class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(request => request.Email).NotEmpty().EmailAddress();
        RuleFor(request => request.Password).NotEmpty().MinimumLength(8);
    }
}

public sealed class RefreshTokenRequestValidator : AbstractValidator<RefreshTokenRequest>
{
    public RefreshTokenRequestValidator()
    {
        RuleFor(request => request.RefreshToken).NotEmpty();
    }
}

public sealed class DeviceRegistrationRequestValidator : AbstractValidator<DeviceRegistrationRequest>
{
    public DeviceRegistrationRequestValidator()
    {
        RuleFor(request => request.OrganizationId).NotEmpty();
        RuleFor(request => request.BranchId).NotEmpty();
        RuleFor(request => request.DeviceKey).NotEmpty().MaximumLength(100);
        RuleFor(request => request.Name).NotEmpty().MaximumLength(200);
        RuleFor(request => request.Platform).NotEmpty().MaximumLength(50);
        RuleFor(request => request.RegistrationCode).NotEmpty();
    }
}