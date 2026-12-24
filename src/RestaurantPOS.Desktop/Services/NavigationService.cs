using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using RestaurantPOS.Desktop.Configuration;

namespace RestaurantPOS.Desktop.Services;

public sealed class NavigationService(
    IServiceProvider serviceProvider,
    IOptions<DesktopOptions> options,
    ITableSessionService tableSession) : INavigationService
{
    private static readonly HashSet<string> AdminRoutes = new(StringComparer.OrdinalIgnoreCase)
    {
        "printers",
        "settings",
        "invoice-designer",
        "updates",
    };

    public object? CurrentViewModel { get; private set; }

    public string CurrentRoute { get; private set; } = "billing";

    public event Action? CurrentViewModelChanged;

    public void NavigateTo(string destination, bool preserveTableSession = false)
    {
        if (!options.Value.EnableAdminNavigation && AdminRoutes.Contains(destination))
        {
            destination = "billing";
        }

        if (string.Equals(destination, "billing", StringComparison.OrdinalIgnoreCase) && !preserveTableSession)
        {
            tableSession.ClearSession();
        }

        if (string.Equals(destination, "printer", StringComparison.OrdinalIgnoreCase))
        {
            destination = "operations";
        }

        CurrentRoute = destination;
        CurrentViewModel = destination switch
        {
            "billing" => serviceProvider.GetRequiredService<ViewModels.BillingViewModel>(),
            "dining" => serviceProvider.GetRequiredService<ViewModels.DiningAreaViewModel>(),
            "operations" => serviceProvider.GetRequiredService<ViewModels.OperationsViewModel>(),
            "reports" => serviceProvider.GetRequiredService<ViewModels.ReportsViewModel>(),
            "expenses" => serviceProvider.GetRequiredService<ViewModels.ExpenseTrackerViewModel>(),
            "live" => serviceProvider.GetRequiredService<ViewModels.LiveViewViewModel>(),
            "waiters" => serviceProvider.GetRequiredService<ViewModels.WaitersViewModel>(),
            "appearance" => serviceProvider.GetRequiredService<ViewModels.AppearanceViewModel>(),
            "printer" => OpenOperationsReceiptPrinter(),
            "printers" => serviceProvider.GetRequiredService<ViewModels.PrinterSettingsViewModel>(),
            "settings" => serviceProvider.GetRequiredService<ViewModels.SettingsViewModel>(),
            "invoice-designer" => serviceProvider.GetRequiredService<ViewModels.InvoiceDesignerViewModel>(),
            "updates" => serviceProvider.GetRequiredService<ViewModels.UpdatesViewModel>(),
            _ => CurrentViewModel,
        };

        CurrentViewModelChanged?.Invoke();
    }

    private object OpenOperationsReceiptPrinter()
    {
        var operations = serviceProvider.GetRequiredService<ViewModels.OperationsViewModel>();
        operations.ShowReceiptPrinterScreen();
        return operations;
    }
}