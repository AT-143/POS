using System.Collections.ObjectModel;
using System.Text.Json;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Options;
using RestaurantPOS.Desktop.Configuration;
using RestaurantPOS.Desktop.Models;
using RestaurantPOS.Contracts.Gst;
using RestaurantPOS.Contracts.Printing;
using RestaurantPOS.Desktop.Services;
using RestaurantPOS.Gst;
using RestaurantPOS.Gst.Models;
using RestaurantPOS.Invoicing.Rendering;
using RestaurantPOS.Printing.Rendering;

namespace RestaurantPOS.Desktop.ViewModels;

public sealed partial class BillingViewModel : ViewModelBase
{
    private readonly ICatalogService _catalogService;
    private readonly ILocalOrderStore _localOrderStore;
    private readonly IGstBillComposer _gstBillComposer;
    private readonly IBranchKitchenClient _branchKitchen;
    private readonly IBranchBillingClient _branchBilling;
    private readonly ICloudBillingClient _cloudBilling;
    private readonly IBillPreviewService _billPreview;
    private readonly IKotPreviewService _kotPreview;
    private readonly IDemoKitchenBoard _demoKitchen;
    private readonly DemoActivityStore _demoActivity;
    private readonly IApiSession _apiSession;
    private readonly DesktopOptions _options;
    private readonly ICounterGstSettings _counterGst;
    private readonly IUILayoutService _layout;
    private readonly ITableOrderStore _tableOrderStore;
    private readonly ITableSessionService _tableSession;
    private readonly INavigationService _navigation;
    private readonly IPosSalesModeService _salesMode;
    private readonly IDesktopLocalSettingsStore _localSettings;
    private readonly IReceiptPrintService _receiptPrint;
    private readonly ILocalBillArchiveService _billArchive;
    private int? _lastLoadedTableNumber;
    private bool _dailySequenceReserved;
    private GstTaxSnapshot? _taxSnapshot;
    private readonly List<ProductItem> _allProducts = [];
    private int _catalogLoadVersion;
    private CancellationTokenSource? _catalogReloadDebounce;
    public BillingViewModel(
        ICatalogService catalogService,
        ILocalCatalogRepository localCatalog,
        ILocalOrderStore localOrderStore,
        IGstBillComposer gstBillComposer,
        IBranchKitchenClient branchKitchen,
        IBranchBillingClient branchBilling,
        ICloudBillingClient cloudBilling,
        IBillPreviewService billPreview,
        IKotPreviewService kotPreview,
        IDemoKitchenBoard demoKitchen,
        DemoActivityStore demoActivity,
        IApiSession apiSession,
        IOptions<DesktopOptions> options,
        ICounterGstSettings counterGst,
        IUILayoutService layout,
        ITableOrderStore tableOrderStore,
        ITableSessionService tableSession,
        INavigationService navigation,
        IPosSalesModeService salesMode,
        IDesktopLocalSettingsStore localSettings,
        IReceiptPrintService receiptPrint,
        ILocalBillArchiveService billArchive)
    {
        _catalogService = catalogService;
        localCatalog.CatalogChanged += ScheduleCatalogReload;
        _localOrderStore = localOrderStore;
        _gstBillComposer = gstBillComposer;
        _branchKitchen = branchKitchen;
        _branchBilling = branchBilling;
        _cloudBilling = cloudBilling;
        _billPreview = billPreview;
        _kotPreview = kotPreview;
        _demoKitchen = demoKitchen;
        _demoActivity = demoActivity;
        _apiSession = apiSession;
        _options = options.Value;
        _counterGst = counterGst;
        _layout = layout;
        _tableOrderStore = tableOrderStore;
        _tableSession = tableSession;
        _navigation = navigation;
        _salesMode = salesMode;
        _localSettings = localSettings;
        _receiptPrint = receiptPrint;
        _billArchive = billArchive;
        _salesMode.ModeChanged += (_, _) => NotifySalesMode();
        _layout.LayoutChanged += (_, _) =>
        {
            OnPropertyChanged(nameof(ShowCategoryRail));
            OnPropertyChanged(nameof(CartPanelWidth));
        };
        _navigation.CurrentViewModelChanged += () => _ = HandleNavigationAsync();
        _tableSession.SessionChanged += (_, _) => _ = HandleNavigationAsync();
        CashierName = _options.CashierName;
        IsGstEnabled = _counterGst.IsGstEnabled;
        AssignDisplayBillNumbers();
        CartLines.CollectionChanged += (_, _) => NotifyCartPresentation();
        _ = LoadCatalogAsync();
    }

    private void NotifyCartPresentation()
    {
        OnPropertyChanged(nameof(HasCartLines));
        OnPropertyChanged(nameof(CartLineCount));
        OnPropertyChanged(nameof(CartUnitsTotal));
        OnPropertyChanged(nameof(CartSectionTitle));
        OnPropertyChanged(nameof(CartSubtitle));
    }

    private void NotifySalesMode()
    {
        OnPropertyChanged(nameof(IsDiningSalesMode));
        OnPropertyChanged(nameof(IsTakeawaySalesMode));
        OnPropertyChanged(nameof(UsesDineInPricing));
        OnPropertyChanged(nameof(MenuPriceListLabel));
        ApplyProductFilter();
    }

    public bool UsesDineInPricing => MenuPricing.UseDineInPrices(IsTableService, OrderType);

    public string MenuPriceListLabel =>
        UsesDineInPricing ? "Dine-in menu prices" : "Takeaway menu prices";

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

    [RelayCommand]
    private async Task BackToDiningAsync()
    {
        await PersistTableOrderAsync().ConfigureAwait(true);
        _tableSession.ClearSession();
        _navigation.NavigateTo("dining");
        StatusMessage = "Saved table — pick another table or continue later";
    }

    public bool ShowCategoryRail => Categories.Count > 0 || _layout.ShowCategoryRail;

    public double CartPanelWidth =>
        IsTableService
            ? (_layout.IsWideLayout ? 500 : 420)
            : (_layout.IsWideLayout ? 400 : 360);

    public bool IsTableService => _tableSession.ActiveTableNumber is not null;

    public bool ShowCounterFulfillmentTypes => !IsTableService;

    public bool ShowHeldOrdersSection => !IsTableService;

    public bool HasCartLines => CartLines.Count > 0;

    public int CartLineCount => CartLines.Count;

    public decimal CartUnitsTotal => CartLines.Sum(line => line.Quantity);

    public string OrderContextTitle =>
        _tableSession.ActiveTableNumber is int table ? $"Table {table}" : "Takeaway order";

    public string CartSectionTitle =>
        IsTableService
            ? $"Items on table ({CartLineCount})"
            : $"Cart ({CartLineCount})";

    public string CartSubtitle =>
        IsTableService
            ? $"{CartUnitsTotal:G0} units · saved on this table until payment"
            : $"{CartUnitsTotal:G0} items · takeaway counter";

    public bool IsDiningSalesMode => _salesMode.Mode == PosSalesMode.Dining;

    public bool IsTakeawaySalesMode => _salesMode.Mode == PosSalesMode.Takeaway;

    public ObservableCollection<CategoryItem> Categories { get; } = [];

    public ObservableCollection<ProductItem> Products { get; } = [];

    public ObservableCollection<CartLineItem> CartLines { get; } = [];

    public ObservableCollection<HeldOrderSnapshot> HeldOrders { get; } = [];

    [ObservableProperty]
    private CategoryItem? _selectedCategory;

    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private PosOrderType _orderType = PosOrderType.Takeaway;

    [ObservableProperty]
    private string _billNumber = string.Empty;

    [ObservableProperty]
    private string _tokenNumber = string.Empty;

    [ObservableProperty]
    private string? _customerName;

    [ObservableProperty]
    private string? _customerPhone;

    [ObservableProperty]
    private decimal _discountAmount;

    [ObservableProperty]
    private string _cashierName = string.Empty;

    [ObservableProperty]
    private decimal _subtotal;

    [ObservableProperty]
    private decimal _taxTotal;

    [ObservableProperty]
    private decimal _cgstTotal;

    [ObservableProperty]
    private decimal _sgstTotal;

    [ObservableProperty]
    private decimal _igstTotal;

    [ObservableProperty]
    private decimal _grandTotal;

    [ObservableProperty]
    private decimal _roundOffAmount;

    [ObservableProperty]
    private string _documentType = "TaxInvoice";

    [ObservableProperty]
    private string _statusMessage = "Ready";

    [ObservableProperty]
    private bool _isPaymentPanelOpen;

    [ObservableProperty]
    private string _paymentMethod = "Cash";

    [ObservableProperty]
    private decimal _cashReceivedAmount;

    [ObservableProperty]
    private bool _isGstEnabled = true;

    public bool ShowCashTenderPanel =>
        string.Equals(PaymentMethod, "Cash", StringComparison.OrdinalIgnoreCase);

    public decimal ChangeDue =>
        ShowCashTenderPanel ? Math.Max(0, CashReceivedAmount - GrandTotal) : 0;

    public bool CanConfirmPayment =>
        !ShowCashTenderPanel || CashReceivedAmount >= GrandTotal;

    public string CashMinimumHint => $"Enter at least {IndianMoney.Format(GrandTotal)} for cash.";

    partial void OnCashReceivedAmountChanged(decimal value) => NotifyPaymentTender();

    partial void OnPaymentMethodChanged(string value) => NotifyPaymentTender();

    private void NotifyPaymentTender()
    {
        OnPropertyChanged(nameof(ShowCashTenderPanel));
        OnPropertyChanged(nameof(ChangeDue));
        OnPropertyChanged(nameof(CanConfirmPayment));
        OnPropertyChanged(nameof(CashMinimumHint));
        CompletePaymentCommand.NotifyCanExecuteChanged();
    }

    partial void OnSelectedCategoryChanged(CategoryItem? value)
    {
        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            SearchText = string.Empty;
            return;
        }

        ApplyProductFilter();
    }

    partial void OnOrderTypeChanged(PosOrderType value)
    {
        OnPropertyChanged(nameof(UsesDineInPricing));
        OnPropertyChanged(nameof(MenuPriceListLabel));
        ApplyProductFilter();
    }

    partial void OnIsGstEnabledChanged(bool value)
    {
        _counterGst.IsGstEnabled = value;
        _counterGst.Save();
        RecalculateTotals();
        StatusMessage = value ? "GST on — tax added to bill" : "GST off — no tax on this counter";
    }

    partial void OnSearchTextChanged(string value) => ApplyProductFilter();

    partial void OnDiscountAmountChanged(decimal value) => RecalculateTotals();

    [RelayCommand]
    private void SetOrderType(string type)
    {
        if (Enum.TryParse<PosOrderType>(type, out var parsed))
        {
            OrderType = parsed;
        }
    }

    [RelayCommand]
    private void AddProduct(ProductItem? product)
    {
        if (product is null)
        {
            return;
        }

        var existing = CartLines.FirstOrDefault(line => line.ProductId == product.Id);
        if (existing is not null)
        {
            existing.Quantity += 1;
        }
        else
        {
            CartLines.Add(new CartLineItem
            {
                ProductId = product.Id,
                CategoryId = product.CategoryId,
                ProductName = product.Name,
                UnitPrice = product.UnitPrice,
                Quantity = 1,
                TaxProfile = product.TaxProfile,
            });
        }

        RecalculateTotals();
        StatusMessage = $"Added {product.Name}";
        SearchText = string.Empty;
        MenuSearchFocusRequested?.Invoke();
    }

    /// <summary>View focuses the menu search box for rapid keyboard entry.</summary>
    public event Action? MenuSearchFocusRequested;

    [RelayCommand]
    private void IncreaseQty(CartLineItem? line)
    {
        if (line is null)
        {
            return;
        }

        line.Quantity += 1;
        RecalculateTotals();
    }

    [RelayCommand]
    private void DecreaseQty(CartLineItem? line)
    {
        if (line is null)
        {
            return;
        }

        if (line.Quantity <= 1)
        {
            CartLines.Remove(line);
        }
        else
        {
            line.Quantity -= 1;
        }

        RecalculateTotals();
    }

    [RelayCommand]
    private void RemoveCartLine(CartLineItem? line)
    {
        if (line is null)
        {
            return;
        }

        CartLines.Remove(line);
        RecalculateTotals();
    }

    [RelayCommand]
    private void ClearCart()
    {
        var hadLines = CartLines.Count > 0;
        CartLines.Clear();
        DiscountAmount = 0;
        CustomerName = null;
        CustomerPhone = null;
        RecalculateTotals();
        if (hadLines || _dailySequenceReserved)
        {
            AssignNewBillNumbers();
        }
        else
        {
            AssignDisplayBillNumbers();
        }

        StatusMessage = "Cart cleared";
    }

    [RelayCommand]
    private void NewOrder() => ClearCart();

    [RelayCommand]
    private async Task HoldOrderAsync()
    {
        if (CartLines.Count == 0)
        {
            StatusMessage = "Nothing to hold";
            return;
        }

        EnsureBillNumbersReservedForCurrentCart();
        var snapshot = CreateSnapshot($"Hold #{HeldOrders.Count + 1}");
        await _localOrderStore.SaveHeldOrderAsync(snapshot).ConfigureAwait(true);
        await RefreshHeldOrdersAsync().ConfigureAwait(true);
        ClearCartCommand.Execute(null);
        StatusMessage = $"Order held ({snapshot.Label})";
    }

    [RelayCommand]
    private async Task ResumeHeldOrderAsync(HeldOrderSnapshot? snapshot)
    {
        if (snapshot is null)
        {
            return;
        }

        var restored = await _localOrderStore.TakeHeldOrderAsync(snapshot.Id).ConfigureAwait(true);
        if (restored is null)
        {
            return;
        }

        CartLines.Clear();
        foreach (var line in restored.Lines)
        {
            CartLines.Add(new CartLineItem
            {
                ProductId = line.ProductId,
                ProductName = line.ProductName,
                UnitPrice = line.UnitPrice,
                Quantity = line.Quantity,
                Notes = line.Notes,
            });
        }

        OrderType = restored.OrderType;
        BillNumber = restored.BillNumber;
        TokenNumber = restored.TokenNumber;
        _dailySequenceReserved = true;
        CustomerName = restored.CustomerName;
        CustomerPhone = restored.CustomerPhone;
        DiscountAmount = restored.DiscountAmount;
        IsGstEnabled = restored.IsGstEnabled;
        await RefreshHeldOrdersAsync().ConfigureAwait(true);
        RecalculateTotals();
        StatusMessage = $"Resumed {restored.Label}";
    }

    [RelayCommand]
    private async Task SendKotAsync()
    {
        if (CartLines.Count == 0)
        {
            StatusMessage = "Add items before sending KOT";
            return;
        }

        StatusMessage = await SendKotForCurrentCartAsync(printKitchenTicket: true, isPaymentUpdate: false).ConfigureAwait(true);
    }

    [RelayCommand]
    private void SetPaymentMethod(string? method)
    {
        if (string.IsNullOrWhiteSpace(method))
        {
            return;
        }

        PaymentMethod = method;
        if (string.Equals(method, "Cash", StringComparison.OrdinalIgnoreCase) && CashReceivedAmount <= 0)
        {
            CashReceivedAmount = 0;
        }
    }

    [RelayCommand]
    private async Task QuickPayAsync(string? method)
    {
        if (!string.IsNullOrWhiteSpace(method))
        {
            PaymentMethod = method;
        }

        await CompletePaymentAsync().ConfigureAwait(true);
    }

    [RelayCommand]
    private void OpenPayment() => IsPaymentPanelOpen = true;

    [RelayCommand]
    private void ClosePayment() => IsPaymentPanelOpen = false;

    [RelayCommand]
    private void PreviewBill()
    {
        if (CartLines.Count == 0)
        {
            StatusMessage = "Add items before printing the bill";
            return;
        }

        PaymentMethod = "Cash";
        CashReceivedAmount = 0;
        IsPaymentPanelOpen = true;
        NotifyPaymentTender();
    }

    [RelayCommand(CanExecute = nameof(CanConfirmPayment))]
    private async Task CompletePaymentAsync()
    {
        if (CartLines.Count == 0)
        {
            StatusMessage = "Cart is empty";
            return;
        }

        if (ShowCashTenderPanel && CashReceivedAmount < GrandTotal)
        {
            StatusMessage = $"Enter cash received (minimum {GrandTotal:C})";
            return;
        }

        EnsureBillNumbersReservedForCurrentCart();
        _taxSnapshot = _gstBillComposer.Calculate(CartLines, DiscountAmount);
        var paidBillNumber = BillNumber;
        var paidToken = TokenNumber;
        var paidTotal = GrandTotal;

        var cloudBillSaved = false;
        var branchBillSaved = false;
        if (_apiSession.IsAuthenticated)
        {
            var finalizeRequest = BuildFinalizeRequest();
            branchBillSaved = await _branchBilling.FinalizeAsync(finalizeRequest).ConfigureAwait(true) is not null;
            if (!branchBillSaved)
            {
                StatusMessage = "Branch bill save failed — Reports may be missing this sale until synced.";
            }

            if (_options.UseCloudMenuAndBills)
            {
                cloudBillSaved = await _cloudBilling.FinalizeAsync(finalizeRequest).ConfigureAwait(true) is not null;
                if (!cloudBillSaved)
                {
                    StatusMessage = "Cloud bill save failed — queued for retry when Neon is reachable.";
                }
            }
            else
            {
                cloudBillSaved = branchBillSaved;
            }
        }

        var lines = CartLines.ToList();
        var snapshotWithGst = _gstBillComposer.Calculate(lines, DiscountAmount, applyGst: true, forceRegisteredGst: true);
        var snapshotWithoutGst = _gstBillComposer.Calculate(lines, DiscountAmount, applyGst: false);
        var previewWithGst = BuildInvoicePreview(
            paidBillNumber,
            paidToken,
            lines,
            snapshotWithGst,
            showGstBreakdown: true);
        var previewWithoutGst = BuildInvoicePreview(
            paidBillNumber,
            paidToken,
            lines,
            snapshotWithoutGst,
            showGstBreakdown: false);
        var preview = IsGstEnabled ? previewWithGst : previewWithoutGst;
        var paperWidth = _localSettings.Current.BillPaperWidthMm;
        var kotHeader = ThermalCounterKotBlockBuilder.Build(new ThermalCounterKotBlockBuilder.Request
        {
            OrderType = OrderType.ToString(),
            TokenNumber = paidToken,
            BillNumber = paidBillNumber,
            PaperWidthMm = paperWidth,
            Lines = lines.Select(line => new ThermalCounterKotBlockBuilder.Line
            {
                ItemName = line.ProductName,
                Quantity = line.Quantity,
                Notes = line.Notes,
            }).ToList(),
        });
        var printBody = kotHeader + ThermalEscPosMarkers.PaperCut + Environment.NewLine + preview;
        var printResult = _receiptPrint.PrintReceipt(
            $"Bill {paidBillNumber} — paid",
            printBody,
            paperWidth);

        var kotStatus = await SendKotForCurrentCartAsync(printKitchenTicket: false, isPaymentUpdate: true).ConfigureAwait(true);

        var replay = JsonSerializer.Serialize(new DemoBillReplayData
        {
            BillNumber = paidBillNumber,
            TokenNumber = paidToken,
            CustomerName = OptionalCustomerName,
            CashierName = CashierName,
            OrderType = OrderType.ToString(),
            DiscountAmount = DiscountAmount,
            Lines = lines,
        });
        var taxSnapshotJson = _taxSnapshot is null ? null : GstTaxSnapshotSerializer.Serialize(_taxSnapshot);
        var summary = new DemoBillSummary(
            paidBillNumber,
            paidToken,
            PaymentMethod,
            paidTotal,
            DateTimeOffset.Now,
            previewWithGst,
            previewWithGst,
            previewWithoutGst,
            replay,
            taxSnapshotJson);
        _demoActivity.RecordBill(
            paidBillNumber,
            paidToken,
            PaymentMethod,
            paidTotal,
            previewWithGst,
            previewWithoutGst,
            replay);
        await _billArchive.SaveCompletedBillAsync(summary, cloudBillSaved, branchBillSaved).ConfigureAwait(true);

        if (_options.UseCloudMenuAndBills && _apiSession.IsAuthenticated && !cloudBillSaved)
        {
            var pendingPayload = JsonSerializer.Serialize(new PendingBillPayload
            {
                BillNumber = paidBillNumber,
                TokenNumber = paidToken,
                PaymentMethod = PaymentMethod,
                GrandTotal = paidTotal,
                TaxSnapshotJson = GstTaxSnapshotSerializer.Serialize(_taxSnapshot),
                DocumentType = _taxSnapshot!.DocumentType.ToString(),
                CustomerName = OptionalCustomerName,
                CustomerPhone = OptionalCustomerPhone,
                DiscountAmount = DiscountAmount,
                Lines = lines,
            });
            await _localOrderStore.EnqueuePendingAsync("bill.finalize", pendingPayload, paidBillNumber)
                .ConfigureAwait(true);
        }

        if (cloudBillSaved && _options.UseCloudMenuAndBills)
        {
            await _demoActivity.MergeFromCloudAndLocalAsync(_cloudBilling, _billArchive).ConfigureAwait(true);
        }
        IsPaymentPanelOpen = false;

        if (_tableSession.ActiveTableNumber is int tableNumber)
        {
            await _tableOrderStore.ClearAsync(tableNumber).ConfigureAwait(true);
            _tableSession.ClearSession();
            ClearCartCommand.Execute(null);
            StatusMessage = BuildPaidStatusMessage(paidTotal, PaymentMethod, printResult, kotStatus, $"Table {tableNumber} cleared after bill");
            _navigation.NavigateTo("dining");
            NotifyCartPresentation();
            return;
        }

        StatusMessage = BuildPaidStatusMessage(paidTotal, PaymentMethod, printResult, kotStatus, null);
        ClearCartCommand.Execute(null);
    }

    private static string BuildPaidStatusMessage(
        decimal paidTotal,
        string paymentMethod,
        ReceiptPrintResult printResult,
        string kotStatus,
        string? prefix)
    {
        var receiptPart = printResult.Success
            ? "Receipt printed."
            : printResult.Message;
        var core = $"{prefix ?? $"Paid via {paymentMethod} — {paidTotal:C}"}. {receiptPart}";
        return string.IsNullOrWhiteSpace(kotStatus) ? core : $"{core} {kotStatus}";
    }

    private async Task<string> SendKotForCurrentCartAsync(bool printKitchenTicket, bool isPaymentUpdate)
    {
        if (CartLines.Count == 0)
        {
            return "No KOT sent (cart empty).";
        }

        EnsureBillNumbersReservedForCurrentCart();
        var cartFingerprint = string.Join('-', CartLines.Select(line => $"{line.ProductId}:{line.Quantity}"));
        var idempotency = isPaymentUpdate
            ? $"kot:payment:{BillNumber}:{cartFingerprint}"
            : $"kot:{BillNumber}:{cartFingerprint}";

        var kotRequest = new KotSendRequest(
            idempotency,
            BillNumber,
            TokenNumber,
            OrderType.ToString(),
            CartLines.Select(line => new KotSendLineDto(
                line.ProductId,
                line.CategoryId,
                line.ProductName,
                line.Quantity,
                isPaymentUpdate ? AppendPaymentNote(line.Notes) : line.Notes)).ToList());

        var demoTicket = _demoKitchen.AddTicket(
            BillNumber,
            TokenNumber,
            OrderType.ToString(),
            kotRequest.Lines,
            isIncremental: isPaymentUpdate);

        if (printKitchenTicket)
        {
            var kotPreviewText = _kotPreview.BuildKotPreview(
                demoTicket.TicketNumber,
                BillNumber,
                TokenNumber,
                OrderType.ToString(),
                CartLines,
                isPaymentUpdate);
            var kotPrint = _receiptPrint.PrintReceipt(
                $"KOT {demoTicket.TicketNumber}",
                kotPreviewText,
                _localSettings.Current.BillPaperWidthMm);
            if (!kotPrint.Success)
            {
                return kotPrint.Message;
            }
        }

        if (_apiSession.IsAuthenticated)
        {
            var response = await _branchKitchen.SendKotAsync(kotRequest).ConfigureAwait(true);
            if (response is not null)
            {
                return $"KOT {(isPaymentUpdate ? "update" : "sent")} — {response.Tickets.Count} ticket(s), {response.PrintJobIds.Count} print job(s).";
            }
        }

        var payload = JsonSerializer.Serialize(CreateSnapshot(isPaymentUpdate ? "KOT-PAY" : "KOT"));
        await _localOrderStore.EnqueuePendingAsync("kot.send", payload, idempotency).ConfigureAwait(true);
        return isPaymentUpdate
            ? $"KOT update queued locally — {demoTicket.TicketNumber} (branch API busy)."
            : $"KOT {demoTicket.TicketNumber} queued — will sync when branch API is ready.";
    }

    private static string? AppendPaymentNote(string? notes) =>
        string.IsNullOrWhiteSpace(notes) ? "PAID" : $"{notes.Trim()} · PAID";

    private string BuildInvoicePreview(
        string billNumber,
        string tokenNumber,
        IEnumerable<CartLineItem> lines,
        GstTaxSnapshot taxSnapshot,
        bool showGstBreakdown)
    {
        decimal? cashReceived = ShowCashTenderPanel ? CashReceivedAmount : null;
        decimal? changeReturned = ShowCashTenderPanel ? ChangeDue : null;
        return _billPreview.BuildInvoicePreview(
            billNumber,
            tokenNumber,
            OptionalCustomerName,
            CashierName,
            OrderType.ToString(),
            lines,
            taxSnapshot,
            showGstBreakdown: showGstBreakdown,
            paymentMethod: PaymentMethod,
            cashReceived: cashReceived,
            changeReturned: changeReturned);
    }

    private FinalizeBillRequest BuildFinalizeRequest() =>
        new(
            BillNumber,
            TokenNumber,
            OptionalCustomerName,
            OptionalCustomerPhone,
            DiscountAmount,
            _options.PlaceOfSupplyStateCode,
            PaymentMethod,
            null,
            CartLines.Select(line => new GstBillLineRequestDto(
                line.Id,
                line.ProductId,
                line.ProductName,
                line.Quantity,
                line.UnitPrice,
                line.TaxProfile.ClassificationId,
                line.TaxProfile.ClassificationCode,
                line.TaxProfile.SupplyCategory.ToString(),
                line.TaxProfile.HsnSac,
                line.TaxProfile.CgstRate,
                line.TaxProfile.SgstRate,
                line.TaxProfile.IgstRate,
                line.TaxProfile.CessRate,
                line.TaxProfile.IsInclusive)).ToList());

    [RelayCommand]
    private void ApplyPercentDiscount(string percentText)
    {
        if (decimal.TryParse(percentText, out var percent) && percent >= 0 && percent <= 100)
        {
            DiscountAmount = Math.Round(Subtotal * (percent / 100m), 2);
            RecalculateTotals();
        }
    }

    private void ScheduleCatalogReload()
    {
        _catalogReloadDebounce?.Cancel();
        _catalogReloadDebounce = new CancellationTokenSource();
        var token = _catalogReloadDebounce.Token;
        _ = DebouncedCatalogReloadAsync(token);
    }

    private async Task DebouncedCatalogReloadAsync(CancellationToken cancellationToken)
    {
        try
        {
            await Task.Delay(350, cancellationToken).ConfigureAwait(true);
            await LoadCatalogAsync().ConfigureAwait(true);
        }
        catch (OperationCanceledException)
        {
        }
    }

    private async Task LoadCatalogAsync()
    {
        var version = Interlocked.Increment(ref _catalogLoadVersion);
        var previousCategoryId = SelectedCategory?.Id;

        var categoryRows = await _catalogService.GetCategoriesAsync().ConfigureAwait(true);
        var productRows = await _catalogService.GetProductsAsync().ConfigureAwait(true);
        if (version != Volatile.Read(ref _catalogLoadVersion))
        {
            return;
        }

        var mergedCategories = CatalogUiHelper.MergeCategoriesForDisplay(categoryRows, productRows);
        _allProducts.Clear();
        _allProducts.AddRange(productRows);

        SyncCategoryCollection(mergedCategories);
        SelectedCategory = Categories.FirstOrDefault(category => category.Id == previousCategoryId)
            ?? Categories.FirstOrDefault();

        await RefreshHeldOrdersAsync().ConfigureAwait(true);
        ApplyProductFilter();
        OnPropertyChanged(nameof(ShowCategoryRail));
    }

    private void SyncCategoryCollection(IReadOnlyList<CategoryItem> mergedCategories)
    {
        var unchanged = Categories.Count == mergedCategories.Count;
        if (unchanged)
        {
            for (var i = 0; i < Categories.Count; i++)
            {
                var left = Categories[i];
                var right = mergedCategories[i];
                if (left.Id != right.Id
                    || !string.Equals(left.Name, right.Name, StringComparison.Ordinal)
                    || left.SortOrder != right.SortOrder
                    || left.IsActive != right.IsActive)
                {
                    unchanged = false;
                    break;
                }
            }
        }

        if (unchanged)
        {
            return;
        }

        Categories.Clear();
        foreach (var category in mergedCategories)
        {
            Categories.Add(category);
        }
    }

    private async Task RefreshHeldOrdersAsync()
    {
        HeldOrders.Clear();
        foreach (var held in await _localOrderStore.ListHeldOrdersAsync().ConfigureAwait(true))
        {
            HeldOrders.Add(held);
        }
    }

    private void ApplyProductFilter()
    {
        Products.Clear();
        var query = _allProducts.Where(product => product.IsAvailable);

        if (SelectedCategory is not null)
        {
            query = query.Where(product => product.CategoryId == SelectedCategory.Id);
        }

        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            var key = SearchText.Trim().ToUpperInvariant();
            query = query.Where(product => product.SearchKey.Contains(key, StringComparison.Ordinal));
        }

        var useDineIn = UsesDineInPricing;
        foreach (var product in query.OrderBy(product => product.Name))
        {
            Products.Add(product.WithBillingUnitPrice(useDineIn));
        }
    }

    private void RecalculateTotals()
    {
        if (CartLines.Count == 0)
        {
            _taxSnapshot = null;
            Subtotal = 0;
            TaxTotal = 0;
            CgstTotal = 0;
            SgstTotal = 0;
            IgstTotal = 0;
            GrandTotal = 0;
            RoundOffAmount = 0;
            _ = PersistTableOrderAsync();
            NotifyPaymentTender();
            return;
        }

        _taxSnapshot = _gstBillComposer.Calculate(CartLines, DiscountAmount);
        Subtotal = _taxSnapshot.SubtotalBeforeDiscount;
        TaxTotal = _taxSnapshot.TaxTotal;
        CgstTotal = _taxSnapshot.CgstTotal;
        SgstTotal = _taxSnapshot.SgstTotal;
        IgstTotal = _taxSnapshot.IgstTotal;
        GrandTotal = _taxSnapshot.GrandTotal;
        RoundOffAmount = _taxSnapshot.RoundOffAmount;
        DocumentType = _taxSnapshot.DocumentType.ToString();
        _ = PersistTableOrderAsync();
        NotifyCartPresentation();
        NotifyPaymentTender();
        OnPropertyChanged(nameof(CashMinimumHint));
    }

    private void AssignDisplayBillNumbers()
    {
        (BillNumber, TokenNumber) = BillNumberFormatter.PeekNext(_localSettings, _options);
        _dailySequenceReserved = false;
    }

    private void AssignNewBillNumbers()
    {
        var sequence = _localSettings.ReserveNextDailyTicketNumber();
        BillNumber = $"{_options.BillNumberPrefix}{DateTime.Now:yyMMdd}-{sequence:D4}";
        TokenNumber = $"{_options.TokenNumberPrefix}{sequence:D3}";
        _dailySequenceReserved = true;
    }

    private void EnsureBillNumbersReservedForCurrentCart()
    {
        if (_dailySequenceReserved
            && !string.IsNullOrWhiteSpace(BillNumber)
            && !string.IsNullOrWhiteSpace(TokenNumber))
        {
            return;
        }

        AssignNewBillNumbers();
    }

    private bool TableOrderNeedsBillIdentity() =>
        CartLines.Count > 0
        && (string.IsNullOrWhiteSpace(BillNumber) || string.IsNullOrWhiteSpace(TokenNumber));

    private string? OptionalCustomerName => string.IsNullOrWhiteSpace(CustomerName) ? null : CustomerName.Trim();

    private string? OptionalCustomerPhone => string.IsNullOrWhiteSpace(CustomerPhone) ? null : CustomerPhone.Trim();

    private HeldOrderSnapshot CreateSnapshot(string label) =>
        new()
        {
            Id = Guid.NewGuid(),
            Label = label,
            HeldAtUtc = DateTimeOffset.UtcNow,
            OrderType = OrderType,
            BillNumber = BillNumber,
            TokenNumber = TokenNumber,
            CustomerName = OptionalCustomerName,
            CustomerPhone = OptionalCustomerPhone,
            DiscountAmount = DiscountAmount,
            IsGstEnabled = IsGstEnabled,
            Lines = CartLines.Select(line => new CartLineItem
            {
                ProductId = line.ProductId,
                ProductName = line.ProductName,
                UnitPrice = line.UnitPrice,
                Quantity = line.Quantity,
                Notes = line.Notes,
            }).ToList(),
        };

    private async Task HandleNavigationAsync()
    {
        if (!ReferenceEquals(_navigation.CurrentViewModel, this))
        {
            return;
        }

        OnPropertyChanged(nameof(IsTableService));
        OnPropertyChanged(nameof(OrderContextTitle));
        OnPropertyChanged(nameof(ShowCounterFulfillmentTypes));
        OnPropertyChanged(nameof(ShowHeldOrdersSection));
        OnPropertyChanged(nameof(CartPanelWidth));
        NotifyCartPresentation();
        OnPropertyChanged(nameof(UsesDineInPricing));
        OnPropertyChanged(nameof(MenuPriceListLabel));
        ApplyProductFilter();

        if (_tableSession.ActiveTableNumber is int table)
        {
            await LoadTableOrderAsync(table).ConfigureAwait(true);
            _lastLoadedTableNumber = table;
            return;
        }

        if (_lastLoadedTableNumber is not null)
        {
            CartLines.Clear();
            DiscountAmount = 0;
            AssignNewBillNumbers();
            RecalculateTotals();
            _lastLoadedTableNumber = null;
            OrderType = PosOrderType.Takeaway;
            StatusMessage = "Takeaway billing";
        }

        MenuSearchFocusRequested?.Invoke();
    }

    private async Task LoadTableOrderAsync(int tableNumber)
    {
        OrderType = PosOrderType.DineIn;
        var state = await _tableOrderStore.GetAsync(tableNumber).ConfigureAwait(true);
        CartLines.Clear();
        DiscountAmount = 0;

        if (state is null || state.Lines.Count == 0)
        {
            AssignNewBillNumbers();
            RecalculateTotals();
            StatusMessage = $"Table {tableNumber} — add items";
            MenuSearchFocusRequested?.Invoke();
            return;
        }

        BillNumber = state.BillNumber;
        TokenNumber = state.TokenNumber;
        DiscountAmount = state.DiscountAmount;
        IsGstEnabled = state.IsGstEnabled;
        foreach (var line in TableOrderStore.ToCartLines(state.Lines))
        {
            CartLines.Add(line);
        }

        if (TableOrderNeedsBillIdentity())
        {
            AssignNewBillNumbers();
            await PersistTableOrderAsync().ConfigureAwait(true);
        }
        else
        {
            _dailySequenceReserved = true;
        }

        RecalculateTotals();
        StatusMessage = $"Table {tableNumber} — {CartLines.Count} line(s)";
        MenuSearchFocusRequested?.Invoke();
    }

    private async Task PersistTableOrderAsync()
    {
        if (_tableSession.ActiveTableNumber is not int tableNumber)
        {
            return;
        }

        if (CartLines.Count == 0)
        {
            await _tableOrderStore.ClearAsync(tableNumber).ConfigureAwait(false);
            return;
        }

        EnsureBillNumbersReservedForCurrentCart();

        var state = new TableOrderState
        {
            TableNumber = tableNumber,
            BillNumber = BillNumber,
            TokenNumber = TokenNumber,
            DiscountAmount = DiscountAmount,
            IsGstEnabled = IsGstEnabled,
            Lines = TableOrderStore.FromCartLines(CartLines),
        };

        await _tableOrderStore.SaveAsync(state).ConfigureAwait(false);
    }
}