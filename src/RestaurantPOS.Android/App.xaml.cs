using Microsoft.Extensions.DependencyInjection;
using RestaurantPOS.Android.Views;
using RestaurantPOS.Client.Services;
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
        var session = Services.GetRequiredService<IApiSession>();
        var coordinator = Services.GetRequiredService<Services.MobileWorkerCoordinator>();
        coordinator.Start();

        var page = session.IsAuthenticated
            ? (Page)Services.GetRequiredService<AppShell>()
            : new NavigationPage(Services.GetRequiredService<LoginPage>());

        return new Window(page);
    }
}