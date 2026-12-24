using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using RestaurantPOS.Contracts.Auth;
using RestaurantPOS.Desktop.Configuration;
using RestaurantPOS.Desktop.Models;
using RestaurantPOS.Desktop.Services;
using RestaurantPOS.Desktop.Persistence;
using RestaurantPOS.Contracts.Analytics;
using RestaurantPOS.Contracts.Printing;
using RestaurantPOS.Desktop.ViewModels;

namespace RestaurantPOS.Desktop.Tests;

public sealed class NavigationTests
{
    [Theory]
    [InlineData("billing", typeof(BillingViewModel))]
    [InlineData("operations", typeof(OperationsViewModel))]
    [InlineData("reports", typeof(ReportsViewModel))]
    [InlineData("expenses", typeof(ExpenseTrackerViewModel))]
    [InlineData("live", typeof(LiveViewViewModel))]
    [InlineData("dining", typeof(DiningAreaViewModel))]
    public void NavigateTo_Returns_ExpectedViewModel(string route, Type expectedType)
    {
        var provider = BuildNavigationTestServices(new DesktopOptions()).BuildServiceProvider();
        var navigation = provider.GetRequiredService<INavigationService>();
        navigation.NavigateTo(route);
        Assert.IsType(expectedType, navigation.CurrentViewModel);
    }

    [Theory]
    [InlineData("settings")]
    [InlineData("printers")]
    [InlineData("invoice-designer")]
    [InlineData("updates")]
    public void CashierMode_Blocks_Admin_Routes(string route)
    {
        var services = BuildNavigationTestServices(new DesktopOptions { EnableAdminNavigation = false });
        var provider = services.BuildServiceProvider();
        var navigation = provider.GetRequiredService<INavigationService>();
        navigation.NavigateTo(route);

        Assert.Equal("billing", navigation.CurrentRoute);
        Assert.IsType<BillingViewModel>(navigation.CurrentViewModel);
    }

    [Fact]
    public void DevMode_Allows_Admin_Settings_Route()
    {
        var services = new ServiceCollection();
        services.AddSingleton(Options.Create(new DesktopOptions { EnableAdminNavigation = true }));
        services.AddSingleton<INavigationService, NavigationService>();
        services.AddSingleton<IPosSalesModeService, PosSalesModeService>();
        services.AddSingleton<ITableSessionService, TableSessionService>();
        services.AddSingleton<ITableOrderStore, NavigationStubTableOrders>();
        services.AddSingleton<ICatalogService, NavigationStubCatalog>();
        services.AddSingleton<IAuthClient, NavigationStubAuth>();
        services.AddSingleton<IApiSession, ApiSession>();
        services.AddSingleton<IAnalyticsClient, NavigationStubAnalytics>();
        services.AddSingleton<IBranchBillArchiveSyncService, NavigationStubBranchBillSync>();
        services.AddSingleton<IDesktopLocalSettingsStore, NavigationStubLocalSettings>();
        services.AddSingleton<ICloudCatalogSyncService, NavigationStubCatalogSync>();
        services.AddSingleton<ICloudBillSyncService, NavigationStubBillSync>();
        services.AddSingleton<ICloudSessionBootstrap, NavigationStubSessionBootstrap>();
        services.AddSingleton<IBranchKotSyncService, NavigationStubKotSync>();
        services.AddSingleton<ILocalBillArchiveService, NavigationStubBillArchive>();
        services.AddSingleton<IThermalReceiptPrintService, ThermalReceiptPrintService>();
        services.AddSingleton<IReceiptPrintService, ReceiptPrintService>();
        services.AddSingleton<IUiThemeService, UiThemeService>();
        services.AddSingleton<DemoActivityStore>();
        services.AddSingleton<ICloudBillingClient, NavigationStubCloudBilling>();
        services.AddTransient<SettingsViewModel>();

        var provider = services.BuildServiceProvider();
        var navigation = provider.GetRequiredService<INavigationService>();
        navigation.NavigateTo("settings");

        Assert.Equal("settings", navigation.CurrentRoute);
        Assert.IsType<SettingsViewModel>(navigation.CurrentViewModel);
    }

    private static ServiceCollection BuildNavigationTestServices(DesktopOptions desktopOptions)
    {
        var services = new ServiceCollection();
        services.AddSingleton(Options.Create(desktopOptions));
        services.AddSingleton<INavigationService, NavigationService>();
        services.AddSingleton<ICatalogService, NavigationStubCatalog>();
        services.AddSingleton<ILocalOrderStore>(_ => new LocalOrderStore(new TestLocalPosDbContextFactory()));
        services.AddSingleton<IAuthClient, NavigationStubAuth>();
        services.AddSingleton<IApiSession, ApiSession>();
        services.AddSingleton<IUILayoutService, LayoutService>();
        services.AddSingleton<IPosSalesModeService, PosSalesModeService>();
        services.AddSingleton<ITableSessionService, TableSessionService>();
        services.AddSingleton<ITableOrderStore, NavigationStubTableOrders>();
        services.AddSingleton<ICounterGstSettings, CounterGstSettings>();
        services.AddSingleton<IGstBillComposer, GstBillComposer>();
        services.AddSingleton<IBranchKitchenClient, NavigationStubKitchen>();
        services.AddSingleton<IBranchBillingClient, NavigationStubBilling>();
        services.AddSingleton<ICloudBillingClient, NavigationStubCloudBilling>();
        services.AddSingleton<ICloudCatalogClient, NavigationStubCloudCatalog>();
        services.AddSingleton<IBillPreviewService, NavigationStubBillPreview>();
        services.AddSingleton<IKotPreviewService, NavigationStubKotPreview>();
        services.AddSingleton<IDemoKitchenBoard, DemoKitchenBoard>();
        services.AddSingleton<DemoActivityStore>();
        services.AddSingleton<ILocalCatalogRepository, NavigationStubLocalCatalog>();
        services.AddSingleton<IMenuCatalogExcelService, NavigationStubMenuExcel>();
        services.AddSingleton<IOperationsBillPreviewBuilder, NavigationStubOperationsPreview>();
        services.AddSingleton<IAnalyticsClient, NavigationStubAnalytics>();
        services.AddSingleton<IBranchBillArchiveSyncService, NavigationStubBranchBillSync>();
        services.AddSingleton<IDesktopLocalSettingsStore, NavigationStubLocalSettings>();
        services.AddSingleton<ICloudCatalogSyncService, NavigationStubCatalogSync>();
        services.AddSingleton<ICloudBillSyncService, NavigationStubBillSync>();
        services.AddSingleton<ICloudSessionBootstrap, NavigationStubSessionBootstrap>();
        services.AddSingleton<IBranchKotSyncService, NavigationStubKotSync>();
        services.AddSingleton<ILocalBillArchiveService, NavigationStubBillArchive>();
        services.AddSingleton<IThermalReceiptPrintService, ThermalReceiptPrintService>();
        services.AddSingleton<IReceiptPrintService, ReceiptPrintService>();
        services.AddSingleton<IUiThemeService, UiThemeService>();
        services.AddSingleton<BillingViewModel>();
        services.AddTransient<OperationsViewModel>();
        services.AddTransient<ReportsViewModel>();
        services.AddSingleton<ILocalExpenseStore, NavigationStubExpenseStore>();
        services.AddSingleton<IBranchExpenseClient, NavigationStubBranchExpense>();
        services.AddSingleton<ICloudExpenseClient, NavigationStubCloudExpense>();
        services.AddSingleton<ICloudExpenseSyncService, NavigationStubCloudExpenseSync>();
        services.AddTransient<ExpenseTrackerViewModel>();
        services.AddTransient<LiveViewViewModel>();
        services.AddTransient<DiningAreaViewModel>();
        services.AddTransient<SettingsViewModel>();
        services.AddTransient<InvoiceDesignerViewModel>();
        services.AddTransient<PrinterSettingsViewModel>();
        services.AddTransient<UpdatesViewModel>();
        return services;
    }

    private sealed class NavigationStubBillArchive : ILocalBillArchiveService
    {
        public Task SaveCompletedBillAsync(DemoBillSummary bill, bool syncedToCloud, CancellationToken cancellationToken = default) =>
            Task.CompletedTask;

        public Task<IReadOnlyList<DemoBillSummary>> ListRecentAsync(int take = 100, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<DemoBillSummary>>([]);
    }

    private sealed class NavigationStubBillSync : ICloudBillSyncService
    {
        public Task<int> DrainPendingBillsAsync(CancellationToken cancellationToken = default) => Task.FromResult(0);
    }

    private sealed class NavigationStubSessionBootstrap : ICloudSessionBootstrap
    {
        public Task<bool> EnsureSignedInAsync(CancellationToken cancellationToken = default) => Task.FromResult(false);
    }

    private sealed class NavigationStubKotSync : IBranchKotSyncService
    {
        public Task<int> DrainPendingKotsAsync(CancellationToken cancellationToken = default) => Task.FromResult(0);
    }

    private sealed class NavigationStubCatalogSync : ICloudCatalogSyncService
    {
        public Task EnqueueAndTryPushAsync(string operationType, object payload, string idempotencyKey, CancellationToken cancellationToken = default) =>
            Task.CompletedTask;

        public Task<int> DrainPendingAsync(CancellationToken cancellationToken = default) => Task.FromResult(0);

        public Task<bool> PullFromCloudAsync(CancellationToken cancellationToken = default) => Task.FromResult(true);

        public Task ReconcileLocalToCloudAsync(bool drainPendingFirst = false, CancellationToken cancellationToken = default) =>
            Task.CompletedTask;

        public Task<int> CleanDuplicateCategoriesAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(0);
    }

    private sealed class NavigationStubLocalSettings : IDesktopLocalSettingsStore
    {
        public DesktopLocalSettings Current { get; } = new();

        public event Action? SettingsChanged;

        public void Save(DesktopLocalSettings settings)
        {
        }

        public int ReserveNextDailyTicketNumber() => 1;

        public int PeekNextDailyTicketNumber() => 1;
    }

    private sealed class NavigationStubLocalCatalog : ILocalCatalogRepository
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

    private sealed class NavigationStubMenuExcel : IMenuCatalogExcelService
    {
        public Task ExportToFileAsync(string filePath, CancellationToken cancellationToken = default) => Task.CompletedTask;

        public Task<MenuBulkImportResult> ImportFromFileAsync(string filePath, CancellationToken cancellationToken = default) =>
            Task.FromResult(new MenuBulkImportResult());
    }

    private sealed class NavigationStubOperationsPreview : IOperationsBillPreviewBuilder
    {
        public string? TryBuild(DemoBillSummary bill, bool showGstBreakdown) => null;
    }

    private sealed class NavigationStubTableOrders : ITableOrderStore
    {
        public Task<TableOrderState?> GetAsync(int tableNumber, CancellationToken cancellationToken = default) =>
            Task.FromResult<TableOrderState?>(null);

        public Task SaveAsync(TableOrderState state, CancellationToken cancellationToken = default) => Task.CompletedTask;

        public Task ClearAsync(int tableNumber, CancellationToken cancellationToken = default) => Task.CompletedTask;

        public Task<IReadOnlyList<TableOrderSummary>> ListSummariesAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<TableOrderSummary>>(Enumerable.Range(1, 8).Select(n => new TableOrderSummary { TableNumber = n }).ToList());
    }

    private sealed class NavigationStubKitchen : IBranchKitchenClient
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

    private sealed class NavigationStubBilling : IBranchBillingClient
    {
        public Task<RestaurantPOS.Contracts.Gst.FinalizeBillResponse?> FinalizeAsync(
            RestaurantPOS.Contracts.Gst.FinalizeBillRequest request,
            CancellationToken cancellationToken = default) =>
            Task.FromResult<RestaurantPOS.Contracts.Gst.FinalizeBillResponse?>(null);
    }

    private sealed class NavigationStubBillPreview : IBillPreviewService
    {
        public string BuildInvoicePreview(
            string billNumber,
            string? tokenNumber,
            string? customerName,
            string cashierName,
            string orderType,
            IEnumerable<CartLineItem> lines,
            RestaurantPOS.Gst.Models.GstTaxSnapshot taxSnapshot,
            bool? showGstBreakdown = null,
            string? paymentMethod = null,
            decimal? cashReceived = null,
            decimal? changeReturned = null) => "preview";
    }

    private sealed class NavigationStubKotPreview : IKotPreviewService
    {
        public string BuildKotPreview(
            string ticketNumber,
            string billNumber,
            string? tokenNumber,
            string orderType,
            IEnumerable<CartLineItem> lines,
            bool isIncremental = false) => "kot";
    }

    private sealed class NavigationStubBranchBillSync : IBranchBillArchiveSyncService
    {
        public Task<int> PushUnsyncedBillsAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(0);
    }

    private sealed class NavigationStubExpenseStore : ILocalExpenseStore
    {
        public Task<ExpenseRecord> AddAsync(ExpenseRecord record, CancellationToken cancellationToken = default) =>
            Task.FromResult(record);

        public Task DeleteAsync(Guid id, CancellationToken cancellationToken = default) => Task.CompletedTask;

        public Task<IReadOnlyList<ExpenseRecord>> ListBetweenLocalDatesAsync(
            DateOnly startLocalInclusive,
            DateOnly endLocalInclusive,
            CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<ExpenseRecord>>([]);

        public Task<IReadOnlyList<ExpenseRecord>> ListUnsyncedToBranchAsync(int take, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<ExpenseRecord>>([]);

        public Task<IReadOnlyList<ExpenseRecord>> ListUnsyncedToCloudAsync(int take, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<ExpenseRecord>>([]);

        public Task MarkSyncedToBranchAsync(Guid id, CancellationToken cancellationToken = default) => Task.CompletedTask;

        public Task MarkSyncedToCloudAsync(Guid id, CancellationToken cancellationToken = default) => Task.CompletedTask;

        public Task<int> CountAllAsync(CancellationToken cancellationToken = default) => Task.FromResult(0);

        public Task<IReadOnlyList<ExpenseRecord>> ListPagedAsync(
            int pageIndex,
            int pageSize,
            CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<ExpenseRecord>>([]);
    }

    private sealed class NavigationStubBranchExpense : IBranchExpenseClient
    {
        public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default) => Task.FromResult(true);

        public Task<bool> PushAsync(ExpenseRecord record, CancellationToken cancellationToken = default) =>
            Task.FromResult(true);
    }

    private sealed class NavigationStubCloudExpense : ICloudExpenseClient
    {
        public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default) => Task.FromResult(true);

        public Task<bool> PushAsync(ExpenseRecord record, CancellationToken cancellationToken = default) =>
            Task.FromResult(true);
    }

    private sealed class NavigationStubCloudExpenseSync : ICloudExpenseSyncService
    {
        public Task<int> PushUnsyncedAsync(CancellationToken cancellationToken = default) => Task.FromResult(0);
    }

    private sealed class NavigationStubAnalytics : IAnalyticsClient
    {
        public Task<AnalyticsClientResult<AnalyticsReportDto>> GetReportAsync(
            AnalyticsQueryRequest request,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(AnalyticsClientResult<AnalyticsReportDto>.Fail("stub"));

        public Task<AnalyticsClientResult<AnalyticsExportResult>> ExportAsync(
            AnalyticsExportRequest request,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(AnalyticsClientResult<AnalyticsExportResult>.Fail("stub"));
    }

    private sealed class NavigationStubAuth : IAuthClient
    {
        public Task<LoginResponse?> LoginAsync(string email, string password, CancellationToken cancellationToken = default) =>
            Task.FromResult<LoginResponse?>(null);
    }

    private sealed class NavigationStubCatalog : ICatalogService
    {
        public Task<IReadOnlyList<CategoryItem>> GetCategoriesAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(SampleCatalogService.GetCategories());

        public Task<IReadOnlyList<ProductItem>> GetProductsAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(SampleCatalogService.GetProducts());
    }

    private sealed class NavigationStubCloudBilling : ICloudBillingClient
    {
        public Task<RestaurantPOS.Contracts.Gst.FinalizeBillResponse?> FinalizeAsync(
            RestaurantPOS.Contracts.Gst.FinalizeBillRequest request,
            CancellationToken cancellationToken = default) =>
            Task.FromResult<RestaurantPOS.Contracts.Gst.FinalizeBillResponse?>(null);

        public Task<IReadOnlyList<RestaurantPOS.Contracts.Catalog.BillSummaryDto>> ListRecentBillsAsync(
            int take = 100,
            CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<RestaurantPOS.Contracts.Catalog.BillSummaryDto>>([]);

        public Task<RestaurantPOS.Contracts.Catalog.BillDetailDto?> GetBillDetailAsync(
            string billNumber,
            CancellationToken cancellationToken = default) =>
            Task.FromResult<RestaurantPOS.Contracts.Catalog.BillDetailDto?>(null);
    }

    private sealed class NavigationStubCloudCatalog : ICloudCatalogClient
    {
        public Task<IReadOnlyList<CategoryItem>> GetCategoriesAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(SampleCatalogService.GetCategories());

        public Task<IReadOnlyList<ProductItem>> GetProductsAsync(bool includeUnavailable = false, CancellationToken cancellationToken = default) =>
            GetProductsAsync(includeUnavailable, null, cancellationToken);

        public Task<IReadOnlyList<ProductItem>> GetProductsAsync(
            bool includeUnavailable,
            IReadOnlyList<CategoryItem>? categoriesCache,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(SampleCatalogService.GetProducts());

        public Task<CategoryItem> AddCategoryAsync(string name, CancellationToken cancellationToken = default) =>
            AddCategoryAsync(name, null, cancellationToken);

        public Task<CategoryItem> AddCategoryAsync(string name, Guid? preferredCategoryId, CancellationToken cancellationToken = default) =>
            Task.FromResult(new CategoryItem { Id = preferredCategoryId ?? Guid.NewGuid(), Name = name });

        public Task<CategoryItem> UpdateCategoryAsync(Guid categoryId, string name, CancellationToken cancellationToken = default) =>
            UpdateCategoryAsync(categoryId, name, null, cancellationToken);

        public Task<CategoryItem> UpdateCategoryAsync(
            Guid categoryId,
            string name,
            int? sortOrder,
            CancellationToken cancellationToken = default) =>
            UpdateCategoryAsync(categoryId, name, sortOrder, true, cancellationToken);

        public Task<CategoryItem> UpdateCategoryAsync(
            Guid categoryId,
            string name,
            int? sortOrder,
            bool isActive,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(new CategoryItem { Id = categoryId, Name = name, SortOrder = sortOrder ?? 0, IsActive = isActive });

        public Task<CategoryItem> SetCategoryActiveAsync(Guid categoryId, bool isActive, CancellationToken cancellationToken = default) =>
            Task.FromResult(new CategoryItem { Id = categoryId, Name = "Category", IsActive = isActive });

        public Task<bool> TrySetCategoryActiveOnCloudAsync(
            Guid categoryId,
            string name,
            int sortOrder,
            bool isActive,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(true);

        public Task<ProductItem> AddProductAsync(
            Guid categoryId,
            string name,
            string? sku,
            decimal dineInUnitPrice,
            decimal takeawayUnitPrice,
            CancellationToken cancellationToken = default) =>
            AddProductAsync(categoryId, name, sku, dineInUnitPrice, takeawayUnitPrice, null, cancellationToken);

        public Task<ProductItem> AddProductAsync(
            Guid categoryId,
            string name,
            string? sku,
            decimal dineInUnitPrice,
            decimal takeawayUnitPrice,
            Guid? preferredProductId,
            CancellationToken cancellationToken = default) =>
            AddProductAsync(categoryId, name, sku, dineInUnitPrice, takeawayUnitPrice, preferredProductId, null, cancellationToken);

        public Task<ProductItem> AddProductAsync(
            Guid categoryId,
            string name,
            string? sku,
            decimal dineInUnitPrice,
            decimal takeawayUnitPrice,
            Guid? preferredProductId,
            string? categoryName,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(new ProductItem
            {
                Id = preferredProductId ?? Guid.NewGuid(),
                CategoryId = categoryId,
                Name = name,
                DineInUnitPrice = dineInUnitPrice,
                TakeawayUnitPrice = takeawayUnitPrice,
                UnitPrice = takeawayUnitPrice,
                CategoryName = categoryName ?? "Menu",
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
            UpdateProductAsync(productId, categoryId, name, sku, dineInUnitPrice, takeawayUnitPrice, isAvailable, null, cancellationToken);

        public Task<ProductItem> UpdateProductAsync(
            Guid productId,
            Guid categoryId,
            string name,
            string? sku,
            decimal dineInUnitPrice,
            decimal takeawayUnitPrice,
            bool isAvailable,
            string? categoryName,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(new ProductItem { Id = productId, CategoryId = categoryId, Name = name, IsAvailable = isAvailable });

        public Task SetProductAvailabilityAsync(Guid productId, bool isAvailable, CancellationToken cancellationToken = default) =>
            Task.CompletedTask;

        public Task RemoveProductAsync(Guid productId, CancellationToken cancellationToken = default) => Task.CompletedTask;
    }
}