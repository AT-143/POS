using Microsoft.Extensions.DependencyInjection;
using RestaurantPOS.Android.Views;
using RestaurantPOS.Client.Session;

namespace RestaurantPOS.Android;

public partial class App : Application
{
    public static IServiceProvider Services { get; private set; } = null!;

    public App(IServiceProvider services)
    {
        Services = services;
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        MobileSessionBootstrap.TryLanEntryAsync(Services).GetAwaiter().GetResult();

        var session = Services.GetRequiredService<IApiSession>();
        var coordinator = Services.GetRequiredService<Services.MobileWorkerCoordinator>();
        coordinator.Start();

        var settings = Services.GetRequiredService<RestaurantPOS.Client.Services.IDeviceSettingsService>();
        var savedBranch = settings.GetAsync("branch_id").GetAwaiter().GetResult();

        Page page;
        if (session.IsAuthenticated)
        {
            page = string.IsNullOrWhiteSpace(savedBranch)
                ? new NavigationPage(Services.GetRequiredService<SetupPage>())
                : Services.GetRequiredService<AppShell>();
        }
        else
        {
            page = new NavigationPage(Services.GetRequiredService<LoginPage>());
        }

        return new Window(page);
    }
}