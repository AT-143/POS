using System.Collections.ObjectModel;
using System.Text.Json;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Options;
using RestaurantPOS.Android.Views;
using RestaurantPOS.Client.Configuration;
using RestaurantPOS.Client.Models;
using RestaurantPOS.Client.Services;
using RestaurantPOS.Client.Session;
using RestaurantPOS.Contracts.Printing;
using RestaurantPOS.Gst;
using RestaurantPOS.Gst.Models;

namespace RestaurantPOS.Android.ViewModels;

public partial class PosViewModel(
    ICatalogService catalogService,
    IBranchPosApiClient branchApi,
    ILocalOrderStore localOrderStore,
    IGstBillComposer gstBillComposer,
    IApiSession session,
    IOptions<MobileClientOptions> options) : ObservableObject
{
    private readonly List<ProductItem> _allProducts = [];
    private GstTaxSnapshot? _taxSnapshot;
    private int _ticketCounter = 1;

    public ObservableCollection<CategoryItem> Categories { get; } = [];
    public ObservableCollection<ProductItem> Products { get; } = [];
    public ObservableCollection<CartLineItem> CartLines { get; } = [];
    public ObservableCollection<HeldOrderSnapshot> HeldOrders { get; } = [];

    [ObservableProperty]
    private CategoryItem? _selectedCategory;

    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private PosOrderType _orderType = PosOrderType.DineIn;

    [ObservableProperty]
    private string _billNumber = string.Empty;

    [ObservableProperty]
    private string _tokenNumber = string.Empty;

    [ObservableProperty]
    private Guid? _selectedTableId;

    [ObservableProperty]
    private string? _selectedTableName;

    [ObservableProperty]
    private string _customerName = string.Empty;

    [ObservableProperty]
    private string _customerPhone = string.Empty;

    [ObservableProperty]
    private decimal _discountAmount;

    [ObservableProperty]
    private decimal _subtotal;

    [ObservableProperty]
    private decimal _taxTotal;

    [ObservableProperty]
    private decimal _grandTotal;

    [ObservableProperty]
    private string _statusMessage = "Ready";

    partial void OnSelectedCategoryChanged(CategoryItem? value) => ApplyProductFilter();

    partial void OnSearchTextChanged(string value) => ApplyProductFilter();

    [RelayCommand]
    private async Task InitializeAsync()
    {
        AssignNewBillNumbers();
        await LoadCatalogAsync().ConfigureAwait(false);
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
            CartLines.Remove(existing);
            CartLines.Add(existing);
        }
        else
        {
            CartLines.Add(new CartLineItem
            {
                ProductId = product.Id,
                CategoryId = product.CategoryId,
                ProductName = product.Name,
                UnitPrice = product.UnitPrice,
                TaxProfile = product.TaxProfile,
            });
        }

        RecalculateTotals();
    }

    [RelayCommand]
    private void RemoveLine(CartLineItem? line)
    {
        if (line is null)
        {
            return;
        }

        CartLines.Remove(line);
        RecalculateTotals();
    }

    [RelayCommand]
    private void SetOrderType(string? type)
    {
        if (Enum.TryParse<PosOrderType>(type, out var parsed))
        {
            OrderType = parsed;
        }
    }

    [RelayCommand]
    private async Task HoldOrderAsync()
    {
        if (CartLines.Count == 0)
        {
            return;
        }

        var snapshot = CreateSnapshot("Held");
        await localOrderStore.SaveHeldOrderAsync(snapshot).ConfigureAwait(false);
        await RefreshHeldOrdersAsync().ConfigureAwait(false);
        ClearCart();
        StatusMessage = $"Held {snapshot.Label} — {snapshot.BillNumber}";
    }

    [RelayCommand]
    private async Task ResumeHeldOrderAsync(HeldOrderSnapshot? snapshot)
    {
        if (snapshot is null)
        {
            return;
        }

        var restored = await localOrderStore.TakeHeldOrderAsync(snapshot.Id).ConfigureAwait(false);
        if (restored is null)
        {
            return;
        }

        CartLines.Clear();
        foreach (var line in restored.Lines)
        {
            CartLines.Add(line);
        }

        OrderType = restored.OrderType;
        BillNumber = restored.BillNumber;
        TokenNumber = restored.TokenNumber;
        CustomerName = restored.CustomerName ?? string.Empty;
        CustomerPhone = restored.CustomerPhone ?? string.Empty;
        DiscountAmount = restored.DiscountAmount;
        SelectedTableId = restored.DiningTableId;
        SelectedTableName = restored.DiningTableName;
        RecalculateTotals();
        await RefreshHeldOrdersAsync().ConfigureAwait(false);
        StatusMessage = $"Resumed {restored.BillNumber}";
    }

    [RelayCommand]
    private async Task SendKotAsync()
    {
        if (CartLines.Count == 0)
        {
            StatusMessage = "Add items before sending KOT";
            return;
        }

        var idempotency = $"kot:{BillNumber}:{string.Join('-', CartLines.Select(line => $"{line.ProductId}:{line.Quantity}"))}";
        var snapshot = CreateSnapshot("KOT");
        await localOrderStore.EnqueuePendingAsync("kot.send", JsonSerializer.Serialize(snapshot), idempotency).ConfigureAwait(false);

        if (session.IsAuthenticated)
        {
            var request = new KotSendRequest(
                idempotency,
                BillNumber,
                TokenNumber,
                OrderType.ToString(),
                CartLines.Select(line => new KotSendLineDto(
                    line.ProductId,
                    line.CategoryId,
                    line.ProductName,
                    line.Quantity,
                    line.Notes)).ToList());

            var response = await branchApi.SendKotAsync(request).ConfigureAwait(false);
            StatusMessage = response is null
                ? "KOT queued locally (branch API unavailable)."
                : $"KOT sent — {response.Tickets.Count} ticket(s).";
            return;
        }

        StatusMessage = "KOT saved to offline queue.";
    }

    [RelayCommand]
    private async Task OpenPaymentAsync()
    {
        if (CartLines.Count == 0)
        {
            StatusMessage = "Cart is empty";
            return;
        }

        RecalculateTotals();
        await Shell.Current.Navigation.PushModalAsync(App.Services.GetRequiredService<PaymentPage>()).ConfigureAwait(false);
    }

    public void ClearCart()
    {
        CartLines.Clear();
        DiscountAmount = 0;
        RecalculateTotals();
        AssignNewBillNumbers();
    }

    public GstTaxSnapshot? CurrentTaxSnapshot => _taxSnapshot;

    private async Task LoadCatalogAsync()
    {
        var (categories, products) = await catalogService.GetCatalogSnapshotAsync().ConfigureAwait(false);

        Categories.Clear();
        foreach (var category in categories)
        {
            Categories.Add(category);
        }

        _allProducts.Clear();
        _allProducts.AddRange(products);
        SelectedCategory = Categories.FirstOrDefault(category =>
            _allProducts.Any(product => product.CategoryId == category.Id))
            ?? Categories.FirstOrDefault();
        StatusMessage = _allProducts.Count == 0
            ? "No menu items — check Cloud API (5031) token and PreferCloudCatalog."
            : $"Menu loaded ({_allProducts.Count} items).";
        await RefreshHeldOrdersAsync().ConfigureAwait(false);
        ApplyProductFilter();
    }

    private async Task RefreshHeldOrdersAsync()
    {
        HeldOrders.Clear();
        foreach (var held in await localOrderStore.ListHeldOrdersAsync().ConfigureAwait(false))
        {
            HeldOrders.Add(held);
        }
    }

    private void ApplyProductFilter()
    {
        Products.Clear();
        IEnumerable<ProductItem> query = _allProducts;
        if (SelectedCategory is not null)
        {
            query = query.Where(product => product.CategoryId == SelectedCategory.Id);
        }

        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            var key = SearchText.Trim().ToUpperInvariant();
            query = query.Where(product => product.SearchKey.Contains(key, StringComparison.Ordinal));
        }

        foreach (var product in query.OrderBy(product => product.Name))
        {
            Products.Add(product);
        }
    }

    private void RecalculateTotals()
    {
        if (CartLines.Count == 0)
        {
            _taxSnapshot = null;
            Subtotal = TaxTotal = GrandTotal = 0;
            return;
        }

        _taxSnapshot = gstBillComposer.Calculate(CartLines, DiscountAmount);
        Subtotal = _taxSnapshot.SubtotalBeforeDiscount;
        TaxTotal = _taxSnapshot.TaxTotal;
        GrandTotal = _taxSnapshot.GrandTotal;
    }

    private void AssignNewBillNumbers()
    {
        BillNumber = $"{options.Value.BillNumberPrefix}{DateTime.Now:yyMMdd}-{_ticketCounter:D4}";
        TokenNumber = $"{options.Value.TokenNumberPrefix}{_ticketCounter:D3}";
        _ticketCounter += 1;
    }

    private HeldOrderSnapshot CreateSnapshot(string label) =>
        new()
        {
            Id = Guid.NewGuid(),
            Label = label,
            HeldAtUtc = DateTimeOffset.UtcNow,
            OrderType = OrderType,
            BillNumber = BillNumber,
            TokenNumber = TokenNumber,
            DiningTableId = SelectedTableId,
            DiningTableName = SelectedTableName,
            CustomerName = string.IsNullOrWhiteSpace(CustomerName) ? null : CustomerName,
            CustomerPhone = string.IsNullOrWhiteSpace(CustomerPhone) ? null : CustomerPhone,
            DiscountAmount = DiscountAmount,
            Lines = CartLines.ToList(),
        };
}