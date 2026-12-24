using System.Reflection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using RestaurantPOS.Android.Services;
using RestaurantPOS.Android.ViewModels;
using RestaurantPOS.Android.Views;
using RestaurantPOS.Client.Configuration;
using RestaurantPOS.Client.DependencyInjection;
using RestaurantPOS.Client.Persistence;
using RestaurantPOS.Printing.Transport;

namespace RestaurantPOS.Android;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        using var settingsStream = Assembly.GetExecutingAssembly().GetManifestResourceStream("RestaurantPOS.Android.appsettings.json");
        if (settingsStream is not null)
        {
            builder.Configuration.AddJsonStream(settingsStream);
        }

        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "mobile-pos.db");
        Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);

        builder.Services.Configure<MobileClientOptions>(builder.Configuration.GetSection(MobileClientOptions.SectionName));
        builder.Services.AddRestaurantPosMobileClient();
        builder.Services.AddRestaurantPosMobileSqlite(dbPath);

        builder.Services.AddSingleton<TcpRawPrinterTransport>();
        builder.Services.AddSingleton<IBluetoothPrinterService, Platforms.Android.Services.BluetoothPrinterService>();
        builder.Services.AddSingleton<IMobilePrintService, MobilePrintService>();
        builder.Services.AddSingleton<MobileWorkerCoordinator>();

        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<SetupViewModel>();
        builder.Services.AddSingleton<ShellViewModel>();
        builder.Services.AddSingleton<PosViewModel>();
        builder.Services.AddTransient<TablesViewModel>();
        builder.Services.AddTransient<HistoryViewModel>();
        builder.Services.AddTransient<SettingsViewModel>();
        builder.Services.AddTransient<PaymentViewModel>();

        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<SetupPage>();
        builder.Services.AddSingleton<AppShell>();
        builder.Services.AddSingleton<PosPage>();
        builder.Services.AddTransient<TablesPage>();
        builder.Services.AddTransient<HistoryPage>();
        builder.Services.AddTransient<SettingsPage>();
        builder.Services.AddTransient<PaymentPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        var app = builder.Build();

        app.Services.GetRequiredService<MobilePosDbContext>().Database.EnsureCreated();
        app.Services.GetRequiredService<RestaurantPOS.Client.Services.IMobileApiEndpoints>()
            .LoadFromDeviceSettingsAsync().GetAwaiter().GetResult();
        RestoreSession(app.Services);

        return app;
    }

    private static void RestoreSession(IServiceProvider services)
    {
        var settings = services.GetRequiredService<RestaurantPOS.Client.Services.IDeviceSettingsService>();
        var session = services.GetRequiredService<RestaurantPOS.Client.Session.IApiSession>();
        var token = settings.GetAsync("access_token").GetAwaiter().GetResult();
        if (string.IsNullOrWhiteSpace(token))
        {
            return;
        }

        var refresh = settings.GetAsync("refresh_token").GetAwaiter().GetResult();
        Guid? branchId = Guid.TryParse(settings.GetAsync("branch_id").GetAwaiter().GetResult(), out var parsedBranch)
            ? parsedBranch
            : null;

        session.Restore(token, refresh, userId: null, organizationId: null, branchId: branchId);
    }
}