using System.ComponentModel.DataAnnotations;

namespace RestaurantPOS.Application.Configuration;

/// <summary>First-run seed into Cloud/Neon identity tables (one org, one branch, one administrator).</summary>
public sealed class CloudSeedOptions
{
    public const string SectionName = "RestaurantPOS:CloudSeed";

    [Required]
    public string OrganizationName { get; set; } = "Chittibabu";

    [Required]
    public string OrganizationCode { get; set; } = "CHITTI";

    public string? OrganizationGstin { get; set; } = "37MNPK0223JIZI";

    [Required]
    public string BranchName { get; set; } = "Main Counter";

    [Required]
    public string BranchCode { get; set; } = "MAIN";

    public string BranchCity { get; set; } = "Samarlakota";

    [Required, EmailAddress]
    public string AdminEmail { get; set; } = "admin@chittibabu.in";

    [Required]
    public string AdminDisplayName { get; set; } = "Administrator";

    /// <summary>Required when Neon has no organization yet. Set via .env.local or user secrets — not committed.</summary>
    public string AdminPassword { get; set; } = string.Empty;

    public static CloudSeedOptions IntegrationTestDefaults { get; } = new()
    {
        OrganizationName = "Demo Restaurant Group",
        OrganizationCode = "DEMO",
        OrganizationGstin = "29ABCDE1234F1Z5",
        BranchName = "Main Branch",
        BranchCity = "Bengaluru",
        AdminEmail = "admin@demo.local",
        AdminDisplayName = "Demo Admin",
        AdminPassword = "Password123!",
    };
}