using System.IO;
using System.Windows;
using System.Windows.Threading;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RestaurantPOS.Application.Hosting;
using RestaurantPOS.Desktop.Configuration;
using RestaurantPOS.Desktop.Persistence;
using RestaurantPOS.Desktop.Services;
using RestaurantPOS.Desktop.ViewModels;
using RestaurantPOS.Desktop.Views;

namespace RestaurantPOS.Desktop;

public partial class App : System.Windows.Application
{
    private IHost? _host;

    internal static IServiceProvider? Services => (Current as App)?._host?.Services;

    public App()
    {
        DispatcherUnhandledException += OnDispatcherUnhandledException;
    }

    protected override async void OnStartup(StartupEventArgs e)
    {
        IndianMoney.ApplyApplicationCulture();

        var splash = new SplashWindow();
        splash.Show();
        await PumpSplashUiAsync().ConfigureAwait(true);

        try
        {
            splash.SetStatus("Loading configuration…");
            _host = await Task.Run(BuildHost).ConfigureAwait(true);
            await PumpSplashUiAsync().ConfigureAwait(true);

            splash.SetStatus("Starting services…");
            await _host.StartAsync().ConfigureAwait(true);

            var desktopOptions = _host.Services.GetRequiredService<IOptions<DesktopOptions>>().Value;
            if (desktopOptions.UseCloudMenuAndBills && !desktopOptions.UseSampleCatalog)
            {
                var sessionBootstrap = _host.Services.GetRequiredService<ICloudSessionBootstrap>();
                var logger = _host.Services.GetRequiredService<ILogger<App>>();

                if (NeonEnvFileLoader.UsesLocalDevelopmentDataStore)
                {
                    splash.SetStatus("Local cloud API — sync continues in background…");
                    _ = Task.Run(async () =>
                    {
                        try
                        {
                            await sessionBootstrap.EnsureSignedInAsync().ConfigureAwait(false);
                        }
                        catch (Exception ex) when (ex is not OperationCanceledException)
                        {
                            logger.LogDebug(ex, "Background local cloud sign-in failed; will retry.");
                        }
                    });
                }
                else
                {
                    splash.SetStatus("Connecting to cloud (auto sign-in)…");
                    using var signInTimeout = new CancellationTokenSource(TimeSpan.FromSeconds(25));
                    try
                    {
                        await sessionBootstrap.EnsureSignedInAsync(signInTimeout.Token).ConfigureAwait(true);
                    }
                    catch (OperationCanceledException)
                    {
                        logger.LogInformation(
                            "Cloud sign-in still in progress — opening counter; background sync will retry.");
                    }
                }
            }

            splash.SetStatus("Applying appearance…");
            _host.Services.GetRequiredService<IUiThemeService>().Load();

            try
            {
                splash.SetStatus("Preparing local menu and bills…");
                await InitializeLocalDatabaseAsync().ConfigureAwait(true);
            }
            catch (Exception ex)
            {
                _host.Services.GetRequiredService<ILogger<App>>()
                    .LogError(ex, "Local database setup failed — POS will open without full offline cache.");
            }

            splash.SetStatus("Opening counter…");
            await PumpSplashUiAsync().ConfigureAwait(true);

            var shell = _host.Services.GetRequiredService<ShellWindow>();
            MainWindow = shell;
            shell.Show();
            splash.Close();
        }
        catch (Exception ex)
        {
            splash.SetStatus("Startup failed.");
            MessageBox.Show(
                $"The POS could not start:\n\n{ex.Message}",
                "Chittibabu POS",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            splash.Close();
            Shutdown(1);
            return;
        }

        base.OnStartup(e);
    }

    private static IHost BuildHost() =>
        Host.CreateDefaultBuilder()
            .UseContentRoot(AppContext.BaseDirectory)
            .ConfigureAppConfiguration((context, config) =>
            {
                config.SetBasePath(context.HostingEnvironment.ContentRootPath);
                var preliminary = new ConfigurationBuilder()
                    .SetBasePath(context.HostingEnvironment.ContentRootPath)
                    .AddJsonFile("appsettings.json", optional: false)
                    .Build();
                if (preliminary.GetValue<bool>($"{DesktopOptions.SectionName}:EmbeddedCloudUsesSqlite"))
                {
                    Environment.SetEnvironmentVariable("RESTAURANTPOS_LOCAL_DATABASE_ONLY", "1");
                }

                NeonEnvFileLoader.TryApplySyncCredentialsFromEnvFile(context.HostingEnvironment.ContentRootPath);
                NeonEnvFileLoader.TryApplyProcessEnvironment(context.HostingEnvironment.ContentRootPath);
                config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
                config.AddJsonFile("appsettings.Development.json", optional: true, reloadOnChange: true);
                var syncEmail = Environment.GetEnvironmentVariable("RESTAURANTPOS_SYNC_EMAIL")
                    ?? Environment.GetEnvironmentVariable("RESTAURANTPOS_SEED_ADMIN_EMAIL");
                var syncPassword = NeonEnvFileLoader.SanitizeEnvValue(
                    "RESTAURANTPOS_SEED_ADMIN_PASSWORD",
                    Environment.GetEnvironmentVariable("RESTAURANTPOS_SYNC_PASSWORD")
                    ?? Environment.GetEnvironmentVariable("RESTAURANTPOS_SEED_ADMIN_PASSWORD")
                    ?? string.Empty);
                if (!string.IsNullOrWhiteSpace(syncEmail) && !string.IsNullOrWhiteSpace(syncPassword))
                {
                    config.AddInMemoryCollection(
                        new Dictionary<string, string?>
                        {
                            ["Desktop:CloudSyncEmail"] = syncEmail,
                            ["Desktop:CloudSyncPassword"] = syncPassword,
                            ["Desktop:DemoAutoSignIn"] = "true",
                        });
                }
            })
            .ConfigureServices(ConfigureServices)
            .Build();

    private async Task PumpSplashUiAsync()
    {
        await Dispatcher.InvokeAsync(() => { }, DispatcherPriority.Render).Task.ConfigureAwait(true);
        await Task.Yield();
    }

    private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        var logger = _host?.Services.GetService<ILogger<App>>();
        logger?.LogError(e.Exception, "Unhandled UI exception — keeping POS open.");
        e.Handled = true;
    }

    protected override void OnExit(ExitEventArgs e)
    {
        if (_host is not null)
        {
            try
            {
                // WPF does not reliably await async OnExit — block until embedded APIs are stopped.
                _host.StopAsync(TimeSpan.FromSeconds(15)).GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                _host.Services.GetService<ILogger<App>>()?.LogWarning(ex, "Host stop did not complete cleanly.");
                EmbeddedServerProcessRegistry.StopRegisteredProcesses(
                    _host.Services.GetRequiredService<ILoggerFactory>().CreateLogger("EmbeddedServerShutdown"));
            }

            _host.Dispose();
        }

        base.OnExit(e);
    }

    private static void ConfigureServices(HostBuilderContext context, IServiceCollection services)
    {
        services.Configure<DesktopOptions>(context.Configuration.GetSection(DesktopOptions.SectionName));

        var localDbPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "RestaurantPOS",
            "pos-local.db");

        Directory.CreateDirectory(Path.GetDirectoryName(localDbPath)!);
        services.AddDbContextFactory<LocalPosDbContext>(options => options.UseSqlite($"Data Source={localDbPath}"));
        services.Configure<HostOptions>(options =>
        {
            options.BackgroundServiceExceptionBehavior = BackgroundServiceExceptionBehavior.Ignore;
        });

        services.AddSingleton<IApiSession, ApiSession>();
        services.AddSingleton<IAppStatusService, AppStatusService>();
        services.AddSingleton<IUiThemeService, UiThemeService>();
        services.AddSingleton<IDesktopLocalSettingsStore, DesktopLocalSettingsStore>();
        services.AddSingleton<IUILayoutService, LayoutService>();
        services.AddSingleton<IPosSalesModeService, PosSalesModeService>();
        services.AddSingleton<ITableSessionService, TableSessionService>();
        services.AddSingleton<TableOrderStore>();
        services.AddSingleton<IBranchTableOrderClient, BranchTableOrderClient>();
        services.AddSingleton<IBranchWaitersClient, BranchWaitersClient>();
        services.AddSingleton<WaiterPairingPayloadBuilder>();
        services.AddSingleton<ITableOrderStore, BranchSyncedTableOrderStore>();
        services.AddSingleton<INavigationService, NavigationService>();
        services.AddSingleton<ILocalCatalogRepository, LocalCatalogRepository>();
        services.AddTransient<ICloudCatalogClient, CloudCatalogClient>();
        services.AddTransient<ICloudBillingClient, CloudBillingClient>();
        services.AddSingleton<IMenuCatalogExcelService, MenuCatalogExcelService>();
        services.AddSingleton<ICatalogService, CatalogService>();
        services.AddSingleton<ICloudSessionBootstrap, CloudSessionBootstrap>();
        services.AddSingleton<ICloudCatalogSyncService, CloudCatalogSyncService>();
        services.AddSingleton<IBranchCatalogReplicationService, BranchCatalogReplicationService>();
        services.AddSingleton<ICloudBillSyncService, CloudBillSyncService>();
        services.AddSingleton<IBranchKotSyncService, BranchKotSyncService>();
        services.AddSingleton<ILocalBillArchiveService, LocalBillArchiveService>();
        services.AddSingleton<ILocalOrderStore, LocalOrderStore>();
        services.AddSingleton<ICounterGstSettings, CounterGstSettings>();
        services.AddSingleton<IGstBillComposer, GstBillComposer>();
        services.AddSingleton<IBillPreviewService, BillPreviewService>();
        services.AddSingleton<IThermalReceiptPrintService, ThermalReceiptPrintService>();
        services.AddSingleton<IReceiptPrintService, ReceiptPrintService>();
        services.AddSingleton<IKotPreviewService, KotPreviewService>();
        services.AddSingleton<IDemoKitchenBoard, DemoKitchenBoard>();
        services.AddSingleton<DemoActivityStore>();
        services.AddSingleton<IOperationsBillPreviewBuilder, OperationsBillPreviewBuilder>();
        services.AddTransient<IAuthClient, AuthClient>();
        services.AddTransient<IBranchKitchenClient, BranchKitchenClient>();
        services.AddTransient<IBranchBillingClient, BranchBillingClient>();
        services.AddSingleton<ILocalAnalyticsReportService, LocalAnalyticsReportService>();
        services.AddSingleton<ILocalAnalyticsExportService, LocalAnalyticsExportService>();
        services.AddTransient<ICloudBillLocalIngestService, CloudBillLocalIngestService>();
        services.AddTransient<IAnalyticsClient, AnalyticsClient>();
        services.AddTransient<IBranchBillArchiveSyncService, BranchBillArchiveSyncService>();
        services.AddSingleton<ILocalExpenseStore, LocalExpenseStore>();
        services.AddTransient<IBranchExpenseClient, BranchExpenseClient>();
        services.AddTransient<ICloudExpenseClient, CloudExpenseClient>();
        services.AddSingleton<ICloudExpenseSyncService, CloudExpenseSyncService>();

        services.AddHttpClient("BranchApi", (provider, client) =>
        {
            var options = provider.GetRequiredService<IOptions<DesktopOptions>>().Value;
            client.BaseAddress = new Uri(options.BranchApiBaseUrl);
            client.Timeout = TimeSpan.FromSeconds(8);
        });

        services.AddHttpClient("CloudApi", (provider, client) =>
        {
            var options = provider.GetRequiredService<IOptions<DesktopOptions>>().Value;
            client.BaseAddress = new Uri(options.CloudApiBaseUrl);
            client.Timeout = TimeSpan.FromSeconds(8);
        });

        services.AddSingleton<ShellViewModel>();
        services.AddSingleton<ShellWindow>();
        services.AddSingleton<BillingViewModel>();
        services.AddTransient<DiningAreaViewModel>();
        services.AddTransient<OperationsViewModel>();
        services.AddTransient<ReportsViewModel>();
        services.AddTransient<ExpenseTrackerViewModel>();
        services.AddTransient<ExpenseAllListViewModel>();
        services.AddTransient<LiveViewViewModel>();
        services.AddTransient<WaitersViewModel>();
        services.AddTransient<PrinterSettingsViewModel>();
        services.AddTransient<SettingsViewModel>();
        services.AddTransient<AppearanceViewModel>();
        services.AddTransient<InvoiceDesignerViewModel>();
        services.AddTransient<UpdatesViewModel>();

        services.AddHostedService<EmbeddedServerLauncherHostedService>();
        services.AddHostedService<ConnectivityMonitorService>();
        services.AddHostedService<CloudCatalogSyncBackgroundService>();
        services.AddHostedService<DemoSignInHostedService>();
    }

    private async Task InitializeLocalDatabaseAsync()
    {
        if (_host is null)
        {
            return;
        }

        var dbFactory = _host.Services.GetRequiredService<IDbContextFactory<LocalPosDbContext>>();
        await using var db = await dbFactory.CreateDbContextAsync().ConfigureAwait(true);
        await db.Database.EnsureCreatedAsync().ConfigureAwait(true);
        await CatalogSchemaMigrator.EnsureDualMenuPricingAsync(db).ConfigureAwait(true);
        await _host.Services.GetRequiredService<ILocalCatalogRepository>().EnsureSeededAsync().ConfigureAwait(true);
        await db.Database.ExecuteSqlRawAsync(
            """
            CREATE TABLE IF NOT EXISTS "TableOrders" (
                "TableNumber" INTEGER NOT NULL CONSTRAINT "PK_TableOrders" PRIMARY KEY,
                "PayloadJson" TEXT NOT NULL,
                "UpdatedAtUtc" TEXT NOT NULL
            );
            """).ConfigureAwait(true);
        try
        {
            await db.Database.ExecuteSqlRawAsync(
                """
                ALTER TABLE "CachedProducts" ADD COLUMN "IsAvailable" INTEGER NOT NULL DEFAULT 1;
                """).ConfigureAwait(true);
        }
        catch
        {
            // Column already exists on upgraded databases.
        }

        await db.Database.ExecuteSqlRawAsync(
            """
            CREATE TABLE IF NOT EXISTS "CompletedBills" (
                "Id" TEXT NOT NULL CONSTRAINT "PK_CompletedBills" PRIMARY KEY,
                "BillNumber" TEXT NOT NULL,
                "TokenNumber" TEXT NULL,
                "PaymentMethod" TEXT NOT NULL,
                "GrandTotal" REAL NOT NULL,
                "CompletedAtUtc" TEXT NOT NULL,
                "PreviewWithGst" TEXT NULL,
                "PreviewWithoutGst" TEXT NULL,
                "ReplayJson" TEXT NULL,
                "SyncedToCloud" INTEGER NOT NULL
            );
            CREATE UNIQUE INDEX IF NOT EXISTS "IX_CompletedBills_BillNumber" ON "CompletedBills" ("BillNumber");
            """).ConfigureAwait(true);

        try
        {
            await db.Database.ExecuteSqlRawAsync(
                """
                ALTER TABLE "CompletedBills" ADD COLUMN "SyncedToBranch" INTEGER NOT NULL DEFAULT 0;
                """).ConfigureAwait(true);
        }
        catch
        {
            // Column already exists on upgraded databases.
        }

        try
        {
            await db.Database.ExecuteSqlRawAsync(
                """
                ALTER TABLE "CompletedBills" ADD COLUMN "BranchSyncAttempts" INTEGER NOT NULL DEFAULT 0;
                """).ConfigureAwait(true);
        }
        catch
        {
            // Column already exists on upgraded databases.
        }

        try
        {
            await db.Database.ExecuteSqlRawAsync(
                """
                ALTER TABLE "CompletedBills" ADD COLUMN "TaxSnapshotJson" TEXT NULL;
                """).ConfigureAwait(true);
        }
        catch
        {
            // Column already exists on upgraded databases.
        }

        await db.Database.ExecuteSqlRawAsync(
            """
            CREATE TABLE IF NOT EXISTS "Expenses" (
                "Id" TEXT NOT NULL CONSTRAINT "PK_Expenses" PRIMARY KEY,
                "Category" TEXT NOT NULL,
                "Description" TEXT NOT NULL,
                "Amount" REAL NOT NULL,
                "ExpenseDateUtc" TEXT NOT NULL,
                "Vendor" TEXT NULL,
                "SyncedToBranch" INTEGER NOT NULL DEFAULT 0,
                "SyncedToCloud" INTEGER NOT NULL DEFAULT 0
            );
            """).ConfigureAwait(true);

        try
        {
            await db.Database.ExecuteSqlRawAsync(
                """
                ALTER TABLE "Expenses" ADD COLUMN "SyncedToCloud" INTEGER NOT NULL DEFAULT 0;
                """).ConfigureAwait(true);
        }
        catch
        {
            // Column already exists.
        }

        await _host.Services.GetRequiredService<DemoActivityStore>()
            .HydrateFromLocalArchiveAsync(_host.Services.GetRequiredService<ILocalBillArchiveService>())
            .ConfigureAwait(true);
    }
}