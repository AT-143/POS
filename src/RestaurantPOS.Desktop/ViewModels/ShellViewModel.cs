using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Options;
using RestaurantPOS.Desktop.Configuration;
using RestaurantPOS.Desktop.Services;

namespace RestaurantPOS.Desktop.ViewModels;

public sealed partial class ShellViewModel : ViewModelBase
{
    private readonly INavigationService _navigation;
    private readonly IApiSession _session;
    private readonly IUiThemeService _uiTheme;
    private readonly IPosSalesModeService _salesMode;
    private readonly ITableSessionService _tableSession;

    public ShellViewModel(
        INavigationService navigation,
        IApiSession session,
        IAppStatusService appStatus,
        IOptions<DesktopOptions> options,
        IUiThemeService uiTheme,
        IPosSalesModeService salesMode,
        ITableSessionService tableSession)
    {
        _navigation = navigation;
        _session = session;
        _uiTheme = uiTheme;
        _salesMode = salesMode;
        _tableSession = tableSession;
        AppStatus = appStatus;
        TerminalTitle = $"{options.Value.TerminalName} · RestaurantPOS";

        _uiTheme.ThemeChanged += (_, _) => OnPropertyChanged(nameof(UiFontScale));
        _salesMode.ModeChanged += (_, _) => NotifySalesMode();
        _tableSession.SessionChanged += (_, _) =>
        {
            OnPropertyChanged(nameof(PageTitle));
            OnPropertyChanged(nameof(SalesModeSubtitle));
        };
        _navigation.CurrentViewModelChanged += OnNavigationChanged;
        _salesMode.SetMode(PosSalesMode.Takeaway);
        _navigation.NavigateTo("billing");
        OnNavigationChanged();
        NotifySalesMode();
    }

    public bool IsDiningMode => _salesMode.Mode == PosSalesMode.Dining;

    public bool IsTakeawayMode => _salesMode.Mode == PosSalesMode.Takeaway;

    public bool ShowSalesModeToggle =>
        string.Equals(CurrentRoute, "billing", StringComparison.OrdinalIgnoreCase)
        || string.Equals(CurrentRoute, "dining", StringComparison.OrdinalIgnoreCase);

    private void NotifySalesMode()
    {
        OnPropertyChanged(nameof(IsDiningMode));
        OnPropertyChanged(nameof(IsTakeawayMode));
        OnPropertyChanged(nameof(PageTitle));
        OnPropertyChanged(nameof(SalesModeSubtitle));
        OnPropertyChanged(nameof(ShowSalesModeToggle));
    }

    private void OnNavigationChanged()
    {
        CurrentViewModel = _navigation.CurrentViewModel;
        CurrentRoute = _navigation.CurrentRoute;

        if (string.Equals(CurrentRoute, "dining", StringComparison.OrdinalIgnoreCase)
            && _salesMode.Mode != PosSalesMode.Dining)
        {
            _salesMode.SetMode(PosSalesMode.Dining);
        }

        OnPropertyChanged(nameof(PageTitle));
        OnPropertyChanged(nameof(SalesModeSubtitle));
        OnPropertyChanged(nameof(ShowSalesModeToggle));
        NotifySalesMode();
    }

    public string SalesModeSubtitle => _salesMode.Mode switch
    {
        PosSalesMode.Dining when _tableSession.ActiveTableNumber is int table =>
            $"Dining · Table {table} — add items, pay to clear",
        PosSalesMode.Dining => "Dining — pick a table, then add items",
        _ => "Takeaway — counter orders (no table)",
    };

    public string PageTitle => CurrentRoute switch
    {
        "billing" when _tableSession.ActiveTableNumber is int table => $"Table {table}",
        "billing" => "Takeaway billing",
        "dining" => "Dining area",
        "operations" => "Operations",
        "reports" => "Analytics & Reports",
        "live" => "Live Kitchen",
        "appearance" => "Appearance",
        "printer" => "Receipt printer",
        "printers" => "Printers",
        "settings" => "Settings",
        "invoice-designer" => "Invoice Designer",
        "updates" => "Updates",
        _ => "Restaurant POS",
    };

    public IAppStatusService AppStatus { get; }

    public string TerminalTitle { get; }

    public double UiFontScale => _uiTheme.Preferences.FontScale;

    [ObservableProperty]
    private object? _currentViewModel;

    [ObservableProperty]
    private string _currentRoute = "billing";

    [ObservableProperty]
    private bool _isNavSidebarOpen = true;

    public GridLength SidebarColumnWidth => IsNavSidebarOpen ? new GridLength(248) : new GridLength(0);

    partial void OnIsNavSidebarOpenChanged(bool value) => OnPropertyChanged(nameof(SidebarColumnWidth));

    [RelayCommand]
    private void ToggleNavSidebar() => IsNavSidebarOpen = !IsNavSidebarOpen;

    [RelayCommand]
    private void Navigate(string destination)
    {
        if (string.Equals(destination, "end-session", StringComparison.Ordinal))
        {
            _session.Clear();
            destination = "billing";
        }

        if (string.Equals(destination, "billing", StringComparison.OrdinalIgnoreCase))
        {
            _tableSession.ClearSession();
            _salesMode.SetMode(PosSalesMode.Takeaway);
        }

        _navigation.NavigateTo(destination);
    }

    [RelayCommand]
    private void SetSalesMode(string mode)
    {
        if (!Enum.TryParse<PosSalesMode>(mode, out var parsed))
        {
            return;
        }

        _salesMode.SetMode(parsed);
        if (parsed == PosSalesMode.Dining)
        {
            _navigation.NavigateTo("dining");
            return;
        }

        _tableSession.ClearSession();
        _navigation.NavigateTo("billing");
    }
}