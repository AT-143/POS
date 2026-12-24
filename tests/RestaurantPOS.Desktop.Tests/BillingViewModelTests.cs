using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using RestaurantPOS.Desktop.Configuration;
using RestaurantPOS.Desktop.Models;
using RestaurantPOS.Desktop.Services;
using RestaurantPOS.Desktop.Persistence;
using RestaurantPOS.Contracts.Printing;
using RestaurantPOS.Gst.Models;
using RestaurantPOS.Desktop.ViewModels;

namespace RestaurantPOS.Desktop.Tests;

public sealed class BillingViewModelTests
{
    [Fact]
    public async Task AddProduct_Updates_Totals()
    {
        await using var dbFactory = new TestLocalPosDbContextFactory();
        var catalog = new StubCatalogService();
        var store = new LocalOrderStore(dbFactory);
        var gstSettings = new InMemoryCounterGstSettings { IsGstEnabled = true };
        var gst = new GstBillComposer(Options.Create(new DesktopOptions()), gstSettings);
        var viewModel = CreateViewModel(catalog, store, gst, gstSettings);

        viewModel.AddProductCommand.Execute(catalog.Products[0]);

        Assert.Single(viewModel.CartLines);
        Assert.True(viewModel.GrandTotal > 0);
    }

    [Fact]
    public async Task HoldAndResume_Preserves_CartLines()
    {
        await using var dbFactory = new TestLocalPosDbContextFactory();
        var catalog = new StubCatalogService();
        var store = new LocalOrderStore(dbFactory);
        var gstSettings = new InMemoryCounterGstSettings { IsGstEnabled = true };
        var gst = new GstBillComposer(Options.Create(new DesktopOptions()), gstSettings);
        var viewModel = CreateViewModel(catalog, store, gst, gstSettings);

        viewModel.AddProductCommand.Execute(catalog.Products[0]);
        await viewModel.HoldOrderCommand.ExecuteAsync(null);
        Assert.Empty(viewModel.CartLines);

        var held = viewModel.HeldOrders.Single();
        await viewModel.ResumeHeldOrderCommand.ExecuteAsync(held);
        Assert.Single(viewModel.CartLines);
    }

    [Fact]
    public async Task GstOff_Sets_Tax_To_Zero()
    {
        await using var dbFactory = new TestLocalPosDbContextFactory();
        var catalog = new StubCatalogService();
        var store = new LocalOrderStore(dbFactory);
        var gstSettings = new InMemoryCounterGstSettings { IsGstEnabled = true };
        var gst = new GstBillComposer(Options.Create(new DesktopOptions()), gstSettings);
        var viewModel = CreateViewModel(catalog, store, gst, gstSettings);

        viewModel.AddProductCommand.Execute(catalog.Products[0]);
        var withTax = viewModel.GrandTotal;

        viewModel.IsGstEnabled = false;
        Assert.Equal(0, viewModel.TaxTotal);
        Assert.True(viewModel.GrandTotal <= withTax);
    }

    private static BillingViewModel CreateViewModel(
        StubCatalogService catalog,
        LocalOrderStore store,
        GstBillComposer gst,
        ICounterGstSettings counterGst)
    {
        var options = Options.Create(new DesktopOptions());
        return new BillingViewModel(
            catalog,
            new StubLocalCatalog(),
            store,
            gst,
            new StubKitchenClient(),
            new StubBillingClient(),
            new StubCloudBillingClient(),
            new StubBillPreview(),
            new StubKotPreview(),
            new DemoKitchenBoard(),
            new DemoActivityStore(),
            new ApiSession(),
            options,
            counterGst,
            new LayoutService(),
            new StubTableOrderStore(),
            new TableSessionService(),
            new StubNavigation(),
            new PosSalesModeService(),
            new StubLocalSettings(),
            new StubReceiptPrint(),
            new StubLocalBillArchive());
    }

    private sealed class StubReceiptPrint : IReceiptPrintService
    {
        public ReceiptPrintResult PrintReceipt(string jobTitle, string markedUpBody, int paperWidthMm, bool openPreviewOnFailure = true) =>
            new(true, "Printed (test).", false);
    }

    private sealed class StubLocalSettings : IDesktopLocalSettingsStore
    {
        public DesktopLocalSettings Current { get; private set; } = new();

        public event Action? SettingsChanged;

        public void Save(DesktopLocalSettings settings) => Current = settings;

        public int ReserveNextDailyTicketNumber()
        {
            var assigned = Current.DailyTicketNext;
            Current = new DesktopLocalSettings
            {
                ThermalPrinterName = Current.ThermalPrinterName,
                BillPaperWidthMm = Current.BillPaperWidthMm,
                UseEscPosThermalPrint = Current.UseEscPosThermalPrint,
                DailyTicketDate = Current.DailyTicketDate,
                DailyTicketNext = assigned + 1,
            };
            return assigned;
        }

        public int PeekNextDailyTicketNumber() =>
            Current.DailyTicketNext > 0 ? Current.DailyTicketNext : 1;
    }

    private sealed class StubTableOrderStore : ITableOrderStore
    {
        public Task<TableOrderState?> GetAsync(int tableNumber, CancellationToken cancellationToken = default) =>
            Task.FromResult<TableOrderState?>(null);

        public Task SaveAsync(TableOrderState state, CancellationToken cancellationToken = default) => Task.CompletedTask;

        public Task ClearAsync(int tableNumber, CancellationToken cancellationToken = default) => Task.CompletedTask;

        public Task<IReadOnlyList<TableOrderSummary>> ListSummariesAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<TableOrderSummary>>(Array.Empty<TableOrderSummary>());
    }

    private sealed class StubNavigation : INavigationService
    {
        public object? CurrentViewModel { get; private set; }

        public string CurrentRoute { get; private set; } = "billing";

        public event Action? CurrentViewModelChanged;

        public void NavigateTo(string destination, bool preserveTableSession = false)
        {
            CurrentRoute = destination;
            CurrentViewModelChanged?.Invoke();
        }
    }

    private sealed class StubLocalBillArchive : ILocalBillArchiveService
    {
        public Task SaveCompletedBillAsync(DemoBillSummary bill, bool syncedToCloud, CancellationToken cancellationToken = default) =>
            Task.CompletedTask;

        public Task<IReadOnlyList<DemoBillSummary>> ListRecentAsync(int take = 100, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<DemoBillSummary>>([]);
    }

    private sealed class StubLocalCatalog : ILocalCatalogRepository
    {
        public event Action? CatalogChanged;

        public Task EnsureSeededAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;

        public Task<IReadOnlyList<CategoryItem>> GetCategoriesAsync(
            bool includeInactive = false,
            CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<CategoryItem>>([]);

        public Task<IReadOnlyList<ProductItem>> GetProductsAsync(bool includeUnavailable = false, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<ProductItem>>([]);

        public Task<CategoryItem> AddCategoryAsync(string name, CancellationToken cancellationToken = default) =>
            Task.FromResult(new CategoryItem { Id = Guid.NewGuid(), Name = name });

        public Task<CategoryItem> UpdateCategoryAsync(Guid categoryId, string name, CancellationToken cancellationToken = default) =>
            Task.FromResult(new CategoryItem { Id = categoryId, Name = name });

        public Task DeactivateCategoryAsync(Guid categoryId, CancellationToken cancellationToken = default) =>
            Task.CompletedTask;

        public Task<int> ConsolidateDuplicateCategoriesAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(0);

        public Task<ProductItem> AddProductAsync(
            Guid categoryId,
            string name,
            string? sku,
            decimal dineInUnitPrice,
            decimal takeawayUnitPrice,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(new ProductItem
            {
                Id = Guid.NewGuid(),
                CategoryId = categoryId,
                Name = name,
                Sku = sku,
                DineInUnitPrice = dineInUnitPrice,
                TakeawayUnitPrice = takeawayUnitPrice,
                UnitPrice = takeawayUnitPrice,
            });

        public Task<ProductItem> UpdateProductAsync(
            Guid productId,
            Guid categoryId,
            string name,
            string? sku,
            decimal dineInUnitPrice,
            decimal takeawayUnitPrice,
            bool isAvailable,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(new ProductItem
            {
                Id = productId,
                CategoryId = categoryId,
                Name = name,
                Sku = sku,
                DineInUnitPrice = dineInUnitPrice,
                TakeawayUnitPrice = takeawayUnitPrice,
                UnitPrice = takeawayUnitPrice,
                IsAvailable = isAvailable,
            });

        public Task SetProductAvailabilityAsync(Guid productId, bool isAvailable, CancellationToken cancellationToken = default) => Task.CompletedTask;

        public Task RemoveProductAsync(Guid productId, CancellationToken cancellationToken = default) => Task.CompletedTask;

        public Task<MenuBulkImportResult> ApplyBulkMenuRowsAsync(IReadOnlyList<MenuBulkRow> rows, CancellationToken cancellationToken = default) =>
            Task.FromResult(new MenuBulkImportResult());

        public Task MergeCloudSnapshotAsync(
            IReadOnlyList<CategoryItem> categories,
            IReadOnlyList<ProductItem> products,
            IReadOnlyCollection<Guid> preserveCategoryIds,
            IReadOnlyCollection<Guid> preserveProductIds,
            CancellationToken cancellationToken = default) => Task.CompletedTask;

        public Task RemapCategoryIdAsync(Guid localCategoryId, Guid cloudCategoryId, CancellationToken cancellationToken = default) =>
            Task.CompletedTask;

        public Task RemapProductIdAsync(Guid localProductId, Guid cloudProductId, CancellationToken cancellationToken = default) =>
            Task.CompletedTask;
    }

    private sealed class InMemoryCounterGstSettings : ICounterGstSettings
    {
        public bool IsGstEnabled { get; set; }

        public void Save()
        {
        }
    }

    private sealed class StubKitchenClient : IBranchKitchenClient
    {
        public Task<KotSendResponse?> SendKotAsync(KotSendRequest request, CancellationToken cancellationToken = default) =>
            Task.FromResult<KotSendResponse?>(null);

        public Task<IReadOnlyList<KotTicketSummaryDto>> GetLiveTicketsAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<KotTicketSummaryDto>>([]);

        public Task<IReadOnlyList<PrinterDto>> GetPrintersAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<PrinterDto>>([]);

        public Task<IReadOnlyList<string>> DiscoverWindowsPrintersAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<string>>([]);

        public Task<PrintJobDto?> TestPrintAsync(Guid printerId, CancellationToken cancellationToken = default) =>
            Task.FromResult<PrintJobDto?>(null);

        public Task<PrinterDto?> SavePrinterAsync(UpsertPrinterRequest request, Guid? printerId = null, CancellationToken cancellationToken = default) =>
            Task.FromResult<PrinterDto?>(null);

        public Task<IReadOnlyList<PrintJobDto>> GetPrintJobsAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<PrintJobDto>>([]);

        public Task<bool> UpdateKotStatusAsync(Guid ticketId, string status, CancellationToken cancellationToken = default) =>
            Task.FromResult(true);
    }

    private sealed class StubBillingClient : IBranchBillingClient
    {
        public Task<RestaurantPOS.Contracts.Gst.FinalizeBillResponse?> FinalizeAsync(
            RestaurantPOS.Contracts.Gst.FinalizeBillRequest request,
            CancellationToken cancellationToken = default) =>
            Task.FromResult<RestaurantPOS.Contracts.Gst.FinalizeBillResponse?>(null);
    }

    private sealed class StubCloudBillingClient : ICloudBillingClient
    {
        public Task<RestaurantPOS.Contracts.Gst.FinalizeBillResponse?> FinalizeAsync(
            RestaurantPOS.Contracts.Gst.FinalizeBillRequest request,
            CancellationToken cancellationToken = default) =>
            Task.FromResult<RestaurantPOS.Contracts.Gst.FinalizeBillResponse?>(null);

        public Task<IReadOnlyList<RestaurantPOS.Contracts.Catalog.BillSummaryDto>> ListRecentBillsAsync(
            int take = 100,
            CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<RestaurantPOS.Contracts.Catalog.BillSummaryDto>>([]);
    }

    private sealed class StubBillPreview : IBillPreviewService
    {
        public string BuildInvoicePreview(
            string billNumber,
            string? tokenNumber,
            string? customerName,
            string cashierName,
            string orderType,
            IEnumerable<CartLineItem> lines,
            GstTaxSnapshot taxSnapshot,
            bool? showGstBreakdown = null,
            string? paymentMethod = null,
            decimal? cashReceived = null,
            decimal? changeReturned = null) => "bill-preview";
    }

    private sealed class StubKotPreview : IKotPreviewService
    {
        public string BuildKotPreview(
            string ticketNumber,
            string billNumber,
            string? tokenNumber,
            string orderType,
            IEnumerable<CartLineItem> lines,
            bool isIncremental = false) => "kot-preview";
    }

    private sealed class StubCatalogService : ICatalogService
    {
        public IReadOnlyList<ProductItem> Products { get; } = SampleCatalogService.GetProducts();

        public Task<IReadOnlyList<CategoryItem>> GetCategoriesAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(SampleCatalogService.GetCategories());

        public Task<IReadOnlyList<ProductItem>> GetProductsAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(Products);
    }
}