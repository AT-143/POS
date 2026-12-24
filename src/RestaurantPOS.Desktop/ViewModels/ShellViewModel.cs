using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using RestaurantPOS.Desktop.Configuration;
using RestaurantPOS.Desktop.Services;
using RestaurantPOS.Desktop.Views;

namespace RestaurantPOS.Desktop.ViewModels;

public sealed partial class ShellViewModel : ViewModelBase
{
    private readonly INavigationService _navigation;
    private readonly IApiSession _session;
    private readonly IUiThemeService _uiTheme;
    private readonly IPosSalesModeService _salesMode;
    private readonly ITableSessionService _tableSession;
    private readonly BillingViewModel _billing;
    private readonly IServiceProvider _serviceProvider;
    private OperationsViewModel? _operations;

    public ShellViewModel(
        INavigationService navigation,
        IApiSession session,
        IAppStatusService appStatus,
        IOptions<DesktopOptions> options,
        IUiThemeService uiTheme,
        IPosSalesModeService salesMode,
        ITableSessionService tableSession,
        BillingViewModel billing,
        IServiceProvider serviceProvider)
    {
        _navigation = navigation;
        _serviceProvider = serviceProvider;
        _session = session;
        _uiTheme = uiTheme;
        _salesMode = salesMode;
        _tableSession = tableSession;
        _billing = billing;
        _billing.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName is nameof(BillingViewModel.BillNumber) or nameof(BillingViewModel.TokenNumber))
            {
                OnPropertyChanged(nameof(BillNumber));
                OnPropertyChanged(nameof(TokenNumber));
            }
        };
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

    public bool IsDiningSalesMode => IsDiningMode;

    public bool IsTakeawaySalesMode => IsTakeawayMode;

    public string BillNumber => _billing.BillNumber;

    public string TokenNumber => _billing.TokenNumber;

    public bool ShowSalesModeToggle => false;

    public bool ShowExpenseAllListButton =>
        string.Equals(CurrentRoute, "expenses", StringComparison.OrdinalIgnoreCase);

    /// <summary>Billing and dining use the red POS ribbon — hide the shell title bar.</summary>
    public bool ShowPageHeader =>
        !string.Equals(CurrentRoute, "billing", StringComparison.OrdinalIgnoreCase)
        && !string.Equals(CurrentRoute, "dining", StringComparison.OrdinalIgnoreCase);

    private void NotifySalesMode()
    {
        OnPropertyChanged(nameof(IsDiningMode));
        OnPropertyChanged(nameof(IsTakeawayMode));
        OnPropertyChanged(nameof(IsDiningSalesMode));
        OnPropertyChanged(nameof(IsTakeawaySalesMode));
        OnPropertyChanged(nameof(PageTitle));
        OnPropertyChanged(nameof(SalesModeSubtitle));
        OnPropertyChanged(nameof(ShowSalesModeToggle));
    }

    private void OnNavigationChanged()
    {
        if (_operations is not null)
        {
            _operations.PropertyChanged -= OnOperationsPropertyChanged;
        }

        CurrentViewModel = _navigation.CurrentViewModel;
        CurrentRoute = _navigation.CurrentRoute;

        _operations = CurrentViewModel as OperationsViewModel;
        if (_operations is not null)
        {
            _operations.PropertyChanged += OnOperationsPropertyChanged;
        }

        if (string.Equals(CurrentRoute, "dining", StringComparison.OrdinalIgnoreCase)
            && _salesMode.Mode != PosSalesMode.Dining)
        {
            _salesMode.SetMode(PosSalesMode.Dining);
        }

        NotifyPageChrome();
        NotifySalesMode();
    }

    private void OnOperationsPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(OperationsViewModel.CurrentScreen)
            or nameof(OperationsViewModel.ScreenTitle)
            or nameof(OperationsViewModel.ScreenSubtitle)
            or nameof(OperationsViewModel.StatusMessage))
        {
            NotifyPageChrome();
        }
    }

    private void NotifyPageChrome()
    {
        OnPropertyChanged(nameof(PageTitle));
        OnPropertyChanged(nameof(PageSubtitle));
        OnPropertyChanged(nameof(SalesModeSubtitle));
        OnPropertyChanged(nameof(ShowSalesModeToggle));
        OnPropertyChanged(nameof(ShowPageHeader));
        OnPropertyChanged(nameof(ShowHeaderBackToHub));
        OnPropertyChanged(nameof(ShowNavSidebarToggle));
        OnPropertyChanged(nameof(ShowExpenseAllListButton));
    }

    public bool ShowHeaderBackToHub =>
        string.Equals(CurrentRoute, "operations", StringComparison.OrdinalIgnoreCase)
        && _operations is not null
        && _operations.CurrentScreen != OperationsManagementScreen.Hub;

    public bool ShowNavSidebarToggle => !ShowHeaderBackToHub;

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
        "operations" when _operations is not null && _operations.CurrentScreen != OperationsManagementScreen.Hub =>
            _operations.ScreenTitle,
        "operations" => "Operations",
        "reports" => "Analytics & Reports",
        "expenses" => "Expense tracker",
        "live" => "Live Kitchen",
        "waiters" => "Waiters",
        "appearance" => "Appearance",
        "printer" => "Receipt printer",
        "printers" => "Printers",
        "settings" => "Settings",
        "invoice-designer" => "Invoice Designer",
        "updates" => "Updates",
        _ => "Restaurant POS",
    };

    public string PageSubtitle => CurrentRoute switch
    {
        "operations" => _operations?.ScreenSubtitle ?? "Choose what to manage",
        "reports" => "Sales, tax, and exports for this branch",
        "expenses" => "Add costs anytime — daily, weekly, and monthly totals",
        "live" => "Kitchen tickets and order flow",
        "waiters" => "QR pairing and who is online from waiter phones",
        "appearance" => "Theme and layout for this terminal",
        "settings" => "Sign-in, APIs, and cloud sync",
        "billing" or "dining" => SalesModeSubtitle,
        _ => string.Empty,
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

    public GridLength SidebarExpandStripWidth => IsNavSidebarOpen ? new GridLength(0) : new GridLength(52);

    public string NavSidebarToggleToolTip =>
        IsNavSidebarOpen ? "Collapse sidebar" : "Expand sidebar";

    partial void OnIsNavSidebarOpenChanged(bool value)
    {
        OnPropertyChanged(nameof(SidebarColumnWidth));
        OnPropertyChanged(nameof(SidebarExpandStripWidth));
        OnPropertyChanged(nameof(NavSidebarToggleToolTip));
    }

    [RelayCommand]
    private void ToggleNavSidebar() => IsNavSidebarOpen = !IsNavSidebarOpen;

    [RelayCommand]
    private void OpenExpenseAllList()
    {
        var viewModel = _serviceProvider.GetRequiredService<ExpenseAllListViewModel>();
        var window = new ExpenseAllListWindow(viewModel)
        {
            Owner = System.Windows.Application.Current.MainWindow,
        };
        window.ShowDialog();
        if (CurrentViewModel is ExpenseTrackerViewModel tracker)
        {
            _ = tracker.RefreshAsync();
        }
    }

    [RelayCommand]
    private void HeaderBackToOperationsHub()
    {
        if (_operations?.OpenHubCommand.CanExecute(null) == true)
        {
            _operations.OpenHubCommand.Execute(null);
        }
    }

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

    /// <summary>Global POS ribbon — always opens a fresh takeaway order on billing.</summary>
    [RelayCommand]
    private void NewOrder()
    {
        _salesMode.SetMode(PosSalesMode.Takeaway);
        _tableSession.ClearSession();
        _navigation.NavigateTo("billing");
        if (_billing.NewOrderCommand.CanExecute(null))
        {
            _billing.NewOrderCommand.Execute(null);
        }
    }
}