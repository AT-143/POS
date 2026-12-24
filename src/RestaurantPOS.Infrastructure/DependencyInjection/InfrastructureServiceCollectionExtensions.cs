using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using RestaurantPOS.Application.Abstractions;
using RestaurantPOS.Infrastructure.Services.Dining;
using RestaurantPOS.Infrastructure.Services.Waiters;
using RestaurantPOS.Domain.Common;
using RestaurantPOS.Infrastructure.Persistence;
using RestaurantPOS.Infrastructure.Security;
using RestaurantPOS.Infrastructure.Services;
using RestaurantPOS.Infrastructure.Services.Analytics;
using RestaurantPOS.Infrastructure.Services.Gst;
using RestaurantPOS.Infrastructure.Services.Printing;
using RestaurantPOS.Printing.Transport;

namespace RestaurantPOS.Infrastructure.DependencyInjection;

public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddRestaurantPosInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        InfrastructureDbProfile profile)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        switch (profile)
        {
            case InfrastructureDbProfile.Cloud:
                RegisterDatabase<CloudDbContext>(services, configuration, "CloudDatabase");
                RegisterDatabase<BranchDbContext>(services, configuration, "CloudDatabase");
                services.AddScoped(typeof(IBranchCrudService<>), typeof(BranchCrudService<>));
                services.AddScoped<IBillFinalizationService, BillFinalizationService>();
                services.AddScoped<IInvoiceTemplateService, InvoiceTemplateService>();
                services.AddScoped<IAuthService, AuthService>();
                services.AddScoped<CloudTenancyService>();
                services.AddScoped<IAnalyticsService, BranchAnalyticsService>();
                services.AddScoped<IAnalyticsExportService, AnalyticsExportService>();
                break;
            case InfrastructureDbProfile.Branch:
                RegisterDatabase<BranchDbContext>(services, configuration, "BranchDatabase");
                services.AddScoped(typeof(IBranchCrudService<>), typeof(BranchCrudService<>));
                services.AddScoped<IBillFinalizationService, BillFinalizationService>();
                services.AddScoped<IInvoiceTemplateService, InvoiceTemplateService>();
                services.AddScoped<KotRoutingService>();
                services.AddScoped<IBranchTableOrderService, BranchTableOrderService>();
                services.AddSingleton<IWaiterPresenceService, WaiterPresenceService>();
                services.AddScoped<Application.Abstractions.Printing.IKotWorkflowService, KotWorkflowService>();
                services.AddScoped<Application.Abstractions.Printing.IPrintQueueService, PrintQueueService>();
                services.AddSingleton<IPrinterTransport, TcpRawPrinterTransport>();
                services.AddSingleton<IPrinterTransport, WindowsSpoolerPrinterTransport>();
                services.AddSingleton<IPrinterTransport, AndroidBluetoothPrinterTransport>();
                services.AddSingleton<PrinterTransportRouter>();
                services.AddScoped<IAnalyticsService, BranchAnalyticsService>();
                services.AddScoped<IAnalyticsExportService, AnalyticsExportService>();
                break;
            case InfrastructureDbProfile.None:
            case InfrastructureDbProfile.DeviceSqlite:
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(profile), profile, "Unsupported database profile.");
        }

        services.AddHttpContextAccessor();
        services.AddScoped<ITenantContext, HttpTenantContext>();
        services.AddSingleton<IJwtTokenService, JwtTokenService>();

        return services;
    }

    private static void RegisterDatabase<TContext>(
        IServiceCollection services,
        IConfiguration configuration,
        string connectionName)
        where TContext : DbContext
    {
        var connectionString = configuration.GetConnectionString(connectionName);
        var testingSqlitePath = configuration["Testing:SqliteDatabasePath"];
        var environmentName = configuration["ASPNETCORE_ENVIRONMENT"] ?? configuration["DOTNET_ENVIRONMENT"];

        services.AddDbContext<TContext>((serviceProvider, options) =>
        {
            var hostEnvironment = serviceProvider.GetRequiredService<IHostEnvironment>();
            var config = serviceProvider.GetRequiredService<IConfiguration>();
            var sqliteOverride = config["Testing:SqliteDatabasePath"];
            var pgConnection = config.GetConnectionString(connectionName);

            if (hostEnvironment.IsEnvironment("Testing"))
            {
                var testSqlitePath = string.IsNullOrWhiteSpace(sqliteOverride)
                    ? $"testing_{connectionName.ToLowerInvariant()}.db"
                    : sqliteOverride;

                options.UseSqlite($"Data Source={testSqlitePath}");
                return;
            }

            if (!string.IsNullOrWhiteSpace(sqliteOverride))
            {
                options.UseSqlite($"Data Source={sqliteOverride}");
                return;
            }

            if (!string.IsNullOrWhiteSpace(pgConnection))
            {
                options.UseNpgsql(pgConnection, builder =>
                    builder.MigrationsAssembly(typeof(TContext).Assembly.FullName));
                return;
            }

            var sqlitePath = Path.Combine(AppContext.BaseDirectory, $"data_{connectionName.ToLowerInvariant()}.db");
            options.UseSqlite(
                $"Data Source={sqlitePath}",
                builder => builder.MigrationsAssembly(typeof(TContext).Assembly.FullName));
        });
    }
}