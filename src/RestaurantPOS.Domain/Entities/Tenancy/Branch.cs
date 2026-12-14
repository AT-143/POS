using RestaurantPOS.Domain.Common;

namespace RestaurantPOS.Domain.Entities.Tenancy;

public sealed class Branch : TenantEntity
{
    public string Name { get; set; } = string.Empty;

    public string Code { get; set; } = string.Empty;

    public string? AddressLine1 { get; set; }

    public string? City { get; set; }

    public string? State { get; set; }

    public string? PostalCode { get; set; }

    public bool IsActive { get; set; } = true;

    public Organization Organization { get; set; } = null!;
}