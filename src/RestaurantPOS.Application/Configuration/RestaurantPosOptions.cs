using System.ComponentModel.DataAnnotations;
using RestaurantPOS.Contracts.Configuration;

namespace RestaurantPOS.Application.Configuration;

public sealed class RestaurantPosOptions
{
    public const string SectionName = RestaurantPosConfigurationSections.Root;

    [Required]
    public string ServiceName { get; set; } = "RestaurantPOS";

    [Required]
    public string ServiceRole { get; set; } = "Unspecified";

    public string? OrganizationId { get; set; }

    public string? BranchId { get; set; }

    public string? DeviceId { get; set; }

    public bool EnableDetailedErrors { get; set; }
}