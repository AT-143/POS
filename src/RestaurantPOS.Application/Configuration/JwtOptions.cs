using System.ComponentModel.DataAnnotations;

namespace RestaurantPOS.Application.Configuration;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    [Required]
    public string Issuer { get; set; } = "RestaurantPOS";

    [Required]
    public string Audience { get; set; } = "RestaurantPOS.Clients";

    [Required]
    [MinLength(32)]
    public string SigningKey { get; set; } = string.Empty;

    public int AccessTokenMinutes { get; set; } = 60;

    public int RefreshTokenDays { get; set; } = 14;
}