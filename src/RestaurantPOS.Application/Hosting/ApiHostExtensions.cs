using System.Text;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using RestaurantPOS.Application.Authorization;
using RestaurantPOS.Application.Configuration;
using RestaurantPOS.Application.Validation;

namespace RestaurantPOS.Application.Hosting;

public static class ApiHostExtensions
{
    public static IServiceCollection AddRestaurantPosJwtAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        var jwtSection = configuration.GetSection(JwtOptions.SectionName);
        var signingKey = jwtSection.GetValue<string>(nameof(JwtOptions.SigningKey)) ?? string.Empty;

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateIssuerSigningKey = true,
                    ValidateLifetime = true,
                    ValidIssuer = jwtSection[nameof(JwtOptions.Issuer)],
                    ValidAudience = jwtSection[nameof(JwtOptions.Audience)],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey)),
                    ClockSkew = TimeSpan.FromMinutes(1),
                };
            });

        services.AddAuthorization(options => PermissionPolicies.Register(options));
        services.AddSingleton<IAuthorizationHandler, PermissionAuthorizationHandler>();

        return services;
    }

    /// <summary>
    /// Registers OpenAPI generation (use with <c>AddOpenApi()</c> and <c>MapOpenApi()</c> on the host).
    /// </summary>
    public static IServiceCollection AddRestaurantPosApiDocumentation(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        return services;
    }

    public static IServiceCollection AddRestaurantPosFluentValidation(this IServiceCollection services)
    {
        services.AddFluentValidationAutoValidation();
        services.AddValidatorsFromAssemblyContaining<LoginRequestValidator>();
        return services;
    }

    public static WebApplication UseRestaurantPosApiDocumentation(this WebApplication app)
    {
        // OpenAPI JSON is served via MapOpenApi() in each API Program (Development: /openapi/v1.json).
        return app;
    }
}