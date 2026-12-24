using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;

namespace RestaurantPOS.Application.Hosting;

/// <summary>
/// Loads Neon credentials from repo-root <c>.env.local</c> (from <c>neon init</c>)
/// into the process environment and maps Postgres URLs to Cloud API connection strings.
/// </summary>
public static class NeonEnvFileLoader
{
    /// <summary>
    /// When <c>RESTAURANTPOS_LOCAL_DATABASE_ONLY=1</c>, skip repo <c>.env.local</c> so
    /// <c>appsettings</c> / explicit env vars (e.g. Docker Postgres) are used — never Neon/production.
    /// </summary>
    public static bool IsLocalDatabaseOnly =>
        string.Equals(
            Environment.GetEnvironmentVariable("RESTAURANTPOS_LOCAL_DATABASE_ONLY"),
            "1",
            StringComparison.Ordinal);

    /// <summary>Opt-in to Neon / <c>.env.local</c> while <c>DOTNET_ENVIRONMENT=Development</c>.</summary>
    public static bool AllowNeonInDevelopment =>
        string.Equals(
            Environment.GetEnvironmentVariable("RESTAURANTPOS_ALLOW_NEON_IN_DEV"),
            "1",
            StringComparison.Ordinal);

    /// <summary>True when this process should use Docker/local Postgres and never load Neon URLs from <c>.env.local</c>.</summary>
    public static bool UsesLocalDevelopmentDataStore =>
        IsLocalDatabaseOnly || (IsDotNetDevelopmentEnvironment() && !AllowNeonInDevelopment);

    /// <summary>Whether repo-root <c>.env.local</c> (Neon credentials) may be loaded into this process.</summary>
    public static bool ShouldLoadNeonEnvFile => !UsesLocalDevelopmentDataStore;

    public static void ApplyTo(WebApplicationBuilder builder)
    {
        if (string.Equals(
                Environment.GetEnvironmentVariable("RESTAURANTPOS_EMBEDDED"),
                "1",
                StringComparison.Ordinal))
        {
            return;
        }

        if (!ShouldLoadNeonEnvFile)
        {
            return;
        }

        TryApplyProcessEnvironment(builder.Environment.ContentRootPath);

        var cloudConnection = ResolveNeonConnectionString();

        if (!string.IsNullOrWhiteSpace(cloudConnection))
        {
            builder.Configuration.AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    ["ConnectionStrings:CloudDatabase"] = cloudConnection,
                });
        }
    }

    /// <summary>Loads repo-root <c>.env.local</c> into the current process (for embedded Cloud API child processes).</summary>
    public static bool TryApplyProcessEnvironment(string searchFromContentRoot)
    {
        if (!ShouldLoadNeonEnvFile)
        {
            return false;
        }

        var envPath = FindNeonEnvFile(searchFromContentRoot);
        if (envPath is null)
        {
            return false;
        }

        foreach (var (key, value) in ReadEnvFile(envPath))
        {
            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(key)))
            {
                Environment.SetEnvironmentVariable(key, value);
            }
        }

        PromoteSeedEnvAliases();

        var cloudConnection = ResolveNeonConnectionString();
        if (!string.IsNullOrWhiteSpace(cloudConnection))
        {
            Environment.SetEnvironmentVariable("ConnectionStrings__CloudDatabase", cloudConnection);
        }

        return true;
    }

    private static bool IsDotNetDevelopmentEnvironment()
    {
        foreach (var key in new[] { "DOTNET_ENVIRONMENT", "ASPNETCORE_ENVIRONMENT" })
        {
            var value = Environment.GetEnvironmentVariable(key);
            if (string.Equals(value, "Development", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }

    private static string? ResolveNeonConnectionString()
    {
        var raw =
            Environment.GetEnvironmentVariable("DATABASE_URL_UNPOOLED")
            ?? Environment.GetEnvironmentVariable("DATABASE_URL");
        return NeonConnectionStringNormalizer.NormalizeForNpgsql(raw);
    }

    private static void PromoteSeedEnvAliases()
    {
        PromoteEnv("RESTAURANTPOS_SEED_ADMIN_EMAIL", "RestaurantPOS__CloudSeed__AdminEmail");
        PromoteEnv("RESTAURANTPOS_SEED_ADMIN_PASSWORD", "RestaurantPOS__CloudSeed__AdminPassword");
        PromoteEnv("RESTAURANTPOS_SEED_ADMIN_NAME", "RestaurantPOS__CloudSeed__AdminDisplayName");
        PromoteEnv("RESTAURANTPOS_SEED_ORG_NAME", "RestaurantPOS__CloudSeed__OrganizationName");
    }

    private static void PromoteEnv(string sourceKey, string configurationKey)
    {
        var value = Environment.GetEnvironmentVariable(sourceKey);
        if (string.IsNullOrWhiteSpace(value))
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(configurationKey)))
        {
            Environment.SetEnvironmentVariable(configurationKey, value);
        }
    }

    private static readonly string[] SyncCredentialEnvKeys =
    [
        "RESTAURANTPOS_SYNC_EMAIL",
        "RESTAURANTPOS_SYNC_PASSWORD",
        "RESTAURANTPOS_SEED_ADMIN_EMAIL",
        "RESTAURANTPOS_SEED_ADMIN_PASSWORD",
    ];

    /// <summary>
    /// Loads only cloud sign-in keys from repo <c>.env.local</c> (never Neon database URLs).
    /// Safe in local Docker dev so reports and sync can auto-login without <c>RESTAURANTPOS_ALLOW_NEON_IN_DEV</c>.
    /// </summary>
    public static bool TryApplySyncCredentialsFromEnvFile(string searchFromContentRoot)
    {
        var envPath = FindNeonEnvFile(searchFromContentRoot);
        if (envPath is null)
        {
            return false;
        }

        var applied = false;
        foreach (var (key, value) in ReadEnvFile(envPath))
        {
            if (!SyncCredentialEnvKeys.Contains(key, StringComparer.Ordinal))
            {
                continue;
            }

            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(key)))
            {
                Environment.SetEnvironmentVariable(key, value);
                applied = true;
            }
        }

        if (applied)
        {
            PromoteSeedEnvAliases();
        }

        return applied;
    }

    private static string? FindNeonEnvFile(string contentRoot)
    {
        var dir = new DirectoryInfo(contentRoot);
        while (dir is not null)
        {
            var envLocal = Path.Combine(dir.FullName, ".env.local");
            if (File.Exists(envLocal))
            {
                return envLocal;
            }

            dir = dir.Parent;
        }

        return null;
    }

    private static IEnumerable<(string Key, string Value)> ReadEnvFile(string path)
    {
        foreach (var rawLine in File.ReadLines(path))
        {
            var line = rawLine.Trim();
            if (line.Length == 0 || line.StartsWith('#'))
            {
                continue;
            }

            var eq = line.IndexOf('=');
            if (eq <= 0)
            {
                continue;
            }

            var key = line[..eq].Trim();
            var value = line[(eq + 1)..].Trim();
            if (value.Length >= 2 && value.StartsWith('"') && value.EndsWith('"'))
            {
                value = value[1..^1];
            }

            yield return (key, SanitizeEnvValue(key, value));
        }
    }

    /// <summary>Fixes accidental paste-duplicated secrets in <c>.env.local</c> (e.g. password typed twice).</summary>
    public static string SanitizeEnvValue(string key, string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return value;
        }

        if (key.Contains("PASSWORD", StringComparison.OrdinalIgnoreCase)
            || key.Contains("SECRET", StringComparison.OrdinalIgnoreCase))
        {
            return UnwrapAccidentalDuplicate(value);
        }

        return value;
    }

    private static string UnwrapAccidentalDuplicate(string value)
    {
        if (value.Length < 4 || value.Length % 2 != 0)
        {
            return value;
        }

        var half = value.Length / 2;
        return value.AsSpan(0, half).SequenceEqual(value.AsSpan(half)) ? value[..half] : value;
    }
}