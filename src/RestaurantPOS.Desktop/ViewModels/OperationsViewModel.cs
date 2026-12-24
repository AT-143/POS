using System.Collections.ObjectModel;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using Microsoft.Extensions.Options;
using RestaurantPOS.Desktop.Configuration;
using RestaurantPOS.Desktop.Models;
using RestaurantPOS.Desktop.Services;
using RestaurantPOS.Gst;
using RestaurantPOS.Desktop.Views;

namespace RestaurantPOS.Desktop.ViewModels;

public sealed partial class OperationsViewModel : ViewModelBase
{
    private readonly ILocalCatalogRepository _catalog;
    private readonly ICloudCatalogSyncService _catalogSync;
    private readonly IMenuCatalogExcelService _menuExcel;
    private readonly IOperationsBillPreviewBuilder _previewBuilder;
    private readonly ICloudBillingClient _cloudBilling;
    private readonly IBillPreviewService _billPreview;
    private readonly DesktopOptions _options;
    private readonly IDesktopLocalSettingsStore _localSettings;
    private readonly IReceiptPrintService _receiptPrint;
    private readonly SettingsViewModel _receiptPrinterSettings;

    public OperationsViewModel(
        DemoActivityStore demoActivity,
        IOperationsBillPreviewBuilder previewBuilder,
        ICloudBillingClient cloudBilling,
        IBillPreviewService billPreview,
        ILocalCatalogRepository catalog,
        ICloudCatalogSyncService catalogSync,
        IOptions<DesktopOptions> options,
        IMenuCatalogExcelService menuExcel,
        IDesktopLocalSettingsStore localSettings,
        IReceiptPrintService receiptPrint,
        SettingsViewModel receiptPrinterSettings)
    {
        RecentBills = demoActivity.RecentBills;
        _previewBuilder = previewBuilder;
        _cloudBilling = cloudBilling;
        _billPreview = billPreview;
        _catalog = catalog;
        _catalogSync = catalogSync;
        _options = options.Value;
        _menuExcel = menuExcel;
        _localSettings = localSettings;
        _receiptPrint = receiptPrint;
        _receiptPrinterSettings = receiptPrinterSettings;
        _catalog.CatalogChanged += OnCatalogChanged;
        _ = LoadCatalogAsync();
    }

    private bool UseCloudCatalog => _options.UseCloudMenuAndBills && !_options.UseSampleCatalog;

    public string Title => "Operations";

    public string Description =>
        "Management — menu, categories, receipt printer, and session orders. Changes apply to billing immediately.";

    public string ScreenTitle => CurrentScreen switch
    {
        OperationsManagementScreen.Hub => "Management",
        OperationsManagementScreen.MenuList => "Menu list",
        OperationsManagementScreen.Categories => "Categories",
        OperationsManagementScreen.AddMenuItem => "Add menu item",
        OperationsManagementScreen.EditMenuItem => "Edit menu item",
        OperationsManagementScreen.BulkExcel => "Excel import & export",
        OperationsManagementScreen.SessionOrders => "Session orders",
        OperationsManagementScreen.ReceiptPrinter => "Receipt printer",
        _ => "Management",
    };

    public string ScreenSubtitle => CurrentScreen switch
    {
        OperationsManagementScreen.Hub => "Choose what to manage",
        OperationsManagementScreen.MenuList => "All dishes and prices on this terminal",
        OperationsManagementScreen.Categories => "Create groups for the billing menu",
        OperationsManagementScreen.AddMenuItem => "New dish for takeaway and dining",
        OperationsManagementScreen.EditMenuItem => "Update name, price, category, or visibility",
        OperationsManagementScreen.BulkExcel => "Export menu, edit in Excel, import bulk updates",
        OperationsManagementScreen.SessionOrders => UseCloudCatalog
            ? "Finalized bills in cloud (Neon); menu edits save locally first"
            : "Bills completed this session",
        OperationsManagementScreen.ReceiptPrinter => "Thermal printer for this counter (saved on this PC)",
        _ => string.Empty,
    };

    public SettingsViewModel ReceiptPrinterSettings => _receiptPrinterSettings;

    public bool ShowBackButton => CurrentScreen != OperationsManagementScreen.Hub;

    /// <summary>Add/Edit forms use an in-page hero; hide the duplicate title block in the top bar.</summary>
    public bool ShowScreenHeaderDetails => CurrentScreen is not OperationsManagementScreen.AddMenuItem
        and not OperationsManagementScreen.EditMenuItem;

    public ObservableCollection<DemoBillSummary> RecentBills { get; }

    public ObservableCollection<CategoryItem> Categories { get; } = [];

    public ObservableCollection<ProductItem> MenuProducts { get; } = [];

    public ObservableCollection<ProductItem> FilteredMenuProducts { get; } = [];

    public ObservableCollection<MenuCategoryFilterItem> MenuCategoryFilters { get; } = [];

    [ObservableProperty]
    private OperationsManagementScreen _currentScreen = OperationsManagementScreen.Hub;

    [ObservableProperty]
    private bool _showGstOnViewBill = true;

    [ObservableProperty]
    private string _newCategoryName = string.Empty;

    [ObservableProperty]
    private string _newProductName = string.Empty;

    [ObservableProperty]
    private string _newProductSku = string.Empty;

    [ObservableProperty]
    private string _newProductDinePriceText = string.Empty;

    [ObservableProperty]
    private string _newProductTakeawayPriceText = string.Empty;

    [ObservableProperty]
    private CategoryItem? _selectedCategoryForProduct;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    [ObservableProperty]
    private CategoryItem? _selectedCategoryForRename;

    [ObservableProperty]
    private string _editCategoryName = string.Empty;

    [ObservableProperty]
    private Guid? _editingProductId;

    [ObservableProperty]
    private string _editProductName = string.Empty;

    [ObservableProperty]
    private string _editProductSku = string.Empty;

    [ObservableProperty]
    private string _editProductDinePriceText = string.Empty;

    [ObservableProperty]
    private string _editProductTakeawayPriceText = string.Empty;

    [ObservableProperty]
    private CategoryItem? _editProductCategory;

    [ObservableProperty]
    private bool _editProductIsAvailable = true;

    [ObservableProperty]
    private string _bulkImportSummary = "No import yet — use Import from Excel after you edit the exported workbook.";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(ImportMenuExcelCommand))]
    private bool _isImportingMenuExcel;

    [ObservableProperty]
    private string _menuListSearchText = string.Empty;

    [ObservableProperty]
    private MenuCategoryFilterItem? _selectedMenuCategoryFilter = MenuCategoryFilterItem.All;

    [ObservableProperty]
    private string _menuListFilterSummary = string.Empty;

    partial void OnMenuListSearchTextChanged(string value) => RefreshMenuListFilter();

    partial void OnSelectedMenuCategoryFilterChanged(MenuCategoryFilterItem? value) => RefreshMenuListFilter();

    partial void OnSelectedCategoryForRenameChanged(CategoryItem? value) =>
        EditCategoryName = value?.Name ?? string.Empty;

    partial void OnCurrentScreenChanged(OperationsManagementScreen value)
    {
        OnPropertyChanged(nameof(ScreenTitle));
        OnPropertyChanged(nameof(ScreenSubtitle));
        OnPropertyChanged(nameof(ShowBackButton));
        OnPropertyChanged(nameof(ShowScreenHeaderDetails));
        StatusMessage = string.Empty;
        OnPropertyChanged(nameof(CurrentScreen));

        if (value is OperationsManagementScreen.MenuList
            or OperationsManagementScreen.Categories
            or OperationsManagementScreen.AddMenuItem)
        {
            _ = LoadCatalogAsync();
        }

        if (value is OperationsManagementScreen.ReceiptPrinter)
        {
            _receiptPrinterSettings.RefreshInstalledPrinters();
        }
    }

    [RelayCommand]
    private void OpenHub() => CurrentScreen = OperationsManagementScreen.Hub;

    [RelayCommand]
    private async Task OpenMenuListAsync()
    {
        CurrentScreen = OperationsManagementScreen.MenuList;
        await LoadCatalogAsync().ConfigureAwait(true);
    }

    [RelayCommand]
    private async Task OpenCategoriesAsync()
    {
        CurrentScreen = OperationsManagementScreen.Categories;
        await LoadCatalogAsync().ConfigureAwait(true);
    }

    [RelayCommand]
    private void OpenAddMenuItem()
    {
        CurrentScreen = OperationsManagementScreen.AddMenuItem;
        if (SelectedCategoryForProduct is null)
        {
            SelectedCategoryForProduct = Categories.FirstOrDefault();
        }
    }

    [RelayCommand]
    private void OpenSessionOrders() => CurrentScreen = OperationsManagementScreen.SessionOrders;

    [RelayCommand]
    private void OpenBulkExcel() => CurrentScreen = OperationsManagementScreen.BulkExcel;

    [RelayCommand]
    private void OpenReceiptPrinter() => CurrentScreen = OperationsManagementScreen.ReceiptPrinter;

    public void ShowReceiptPrinterScreen() => CurrentScreen = OperationsManagementScreen.ReceiptPrinter;

    [RelayCommand]
    private async Task ExportMenuExcelAsync()
    {
        var dialog = new SaveFileDialog
        {
            Filter = "Excel workbook (*.xlsx)|*.xlsx",
            FileName = $"menu-export-{DateTime.Now:yyyyMMdd-HHmm}.xlsx",
            Title = "Export menu to Excel",
        };

        if (dialog.ShowDialog() != true)
        {
            return;
        }

        try
        {
            await _menuExcel.ExportToFileAsync(dialog.FileName).ConfigureAwait(true);
            StatusMessage = $"Menu exported to {dialog.FileName}";
        }
        catch (Exception ex)
        {
            StatusMessage = ex.Message;
        }
    }

    [RelayCommand]
    private async Task SyncMenuToNeonAsync()
    {
        if (!UseCloudCatalog)
        {
            StatusMessage = "Enable cloud menu in settings (not sample catalog).";
            return;
        }

        try
        {
            StatusMessage = "Syncing menu to Neon...";
            await _catalogSync.CleanDuplicateCategoriesAsync().ConfigureAwait(true);
            await _catalogSync.ReconcileLocalToCloudAsync(drainPendingFirst: true).ConfigureAwait(true);
            await LoadCatalogAsync().ConfigureAwait(true);
            StatusMessage = "Menu synced to Neon. Refresh the Neon console to confirm products.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Menu sync failed: {ex.Message}";
        }
    }

    [RelayCommand(CanExecute = nameof(CanImportMenuExcel))]
    private async Task ImportMenuExcelAsync()
    {
        var owner = System.Windows.Application.Current?.MainWindow;
        var picker = new MenuExcelImportWindow { Owner = owner };
        if (picker.ShowDialog() != true || string.IsNullOrWhiteSpace(picker.SelectedFilePath))
        {
            return;
        }

        IsImportingMenuExcel = true;
        try
        {
            var result = await _menuExcel.ImportFromFileAsync(picker.SelectedFilePath).ConfigureAwait(true);
            if (UseCloudCatalog)
            {
                await _catalogSync.ReconcileLocalToCloudAsync(drainPendingFirst: true).ConfigureAwait(true);
            }

            await LoadCatalogAsync().ConfigureAwait(true);

            BulkImportSummary =
                $"Import done — created {result.ItemsCreated} items, updated {result.ItemsUpdated}, " +
                $"{result.CategoriesCreated} new categories, skipped {result.RowsSkipped} rows.";

            if (result.Errors.Count > 0)
            {
                BulkImportSummary += Environment.NewLine + string.Join(Environment.NewLine, result.Errors.Take(8));
                if (result.Errors.Count > 8)
                {
                    BulkImportSummary += Environment.NewLine + $"...and {result.Errors.Count - 8} more.";
                }
            }

            StatusMessage = result.Success || result.ItemsCreated + result.ItemsUpdated > 0
                ? "Menu import completed."
                : "Import finished with issues — review the summary.";
        }
        catch (Exception ex)
        {
            StatusMessage = ex.Message;
            BulkImportSummary = $"Import failed: {ex.Message}";
        }
        finally
        {
            IsImportingMenuExcel = false;
        }
    }

    private bool CanImportMenuExcel() => !IsImportingMenuExcel;

    [RelayCommand]
    private async Task SaveCategoryRenameAsync()
    {
        if (SelectedCategoryForRename is null)
        {
            StatusMessage = "Select a category to rename.";
            return;
        }

        try
        {
            var updated = await _catalog
                .UpdateCategoryAsync(SelectedCategoryForRename.Id, EditCategoryName)
                .ConfigureAwait(true);
            if (UseCloudCatalog)
            {
                await _catalogSync.EnqueueAndTryPushAsync(
                        CatalogSyncOperations.CategoryUpdate,
                        new PendingCategoryUpdatePayload(updated.Id, updated.Name),
                        $"category-update-{updated.Id}")
                    .ConfigureAwait(true);
            }
            await LoadCatalogAsync().ConfigureAwait(true);
            SelectedCategoryForRename = Categories.FirstOrDefault(category => category.Id == updated.Id);
            StatusMessage = $"Category updated to “{updated.Name}”.";
        }
        catch (Exception ex)
        {
            StatusMessage = ex.Message;
        }
    }

    [RelayCommand]
    private async Task DeleteCategoryAsync()
    {
        if (SelectedCategoryForRename is null)
        {
            StatusMessage = "Select a category to remove.";
            return;
        }

        var categoryId = SelectedCategoryForRename.Id;
        var categoryName = SelectedCategoryForRename.Name;
        var categorySort = SelectedCategoryForRename.SortOrder;
        try
        {
            await _catalog.DeactivateCategoryAsync(categoryId).ConfigureAwait(true);
            if (UseCloudCatalog)
            {
                await _catalogSync.EnqueueAndTryPushAsync(
                        CatalogSyncOperations.CategoryDeactivate,
                        new PendingCategoryDeactivatePayload(categoryId, categoryName, categorySort),
                        $"category-deactivate-{categoryId}")
                    .ConfigureAwait(true);
            }

            await LoadCatalogAsync().ConfigureAwait(true);
            SelectedCategoryForRename = Categories.FirstOrDefault();
            StatusMessage = $"Category “{categoryName}” removed.";
        }
        catch (Exception ex)
        {
            StatusMessage = ex.Message;
        }
    }

    [RelayCommand]
    private async Task SaveCategoryAsync()
    {
        try
        {
            var created = await _catalog.AddCategoryAsync(NewCategoryName).ConfigureAwait(true);
            if (UseCloudCatalog)
            {
                await _catalogSync.EnqueueAndTryPushAsync(
                        CatalogSyncOperations.CategoryAdd,
                        new PendingCategoryAddPayload(created.Id, created.Name, created.SortOrder),
                        $"category-add-{created.Id}")
                    .ConfigureAwait(true);
            }
            Categories.Add(created);
            NewCategoryName = string.Empty;
            StatusMessage = $"Category “{created.Name}” added.";
        }
        catch (Exception ex)
        {
            StatusMessage = ex.Message;
        }
    }

    [RelayCommand]
    private async Task SaveMenuItemAsync()
    {
        if (SelectedCategoryForProduct is null)
        {
            StatusMessage = "Pick a category first.";
            return;
        }

        if (!TryParseMenuPrices(NewProductDinePriceText, NewProductTakeawayPriceText, out var dinePrice, out var takeawayPrice))
        {
            StatusMessage = "Enter valid dine-in and takeaway prices.";
            return;
        }

        try
        {
            var product = await _catalog.AddProductAsync(
                    SelectedCategoryForProduct.Id,
                    NewProductName,
                    NewProductSku,
                    dinePrice,
                    takeawayPrice)
                .ConfigureAwait(true);
            if (UseCloudCatalog)
            {
                await _catalogSync.EnqueueAndTryPushAsync(
                        CatalogSyncOperations.ProductAdd,
                        new PendingProductAddPayload(
                            product.Id,
                            product.CategoryId,
                            product.Name,
                            product.Sku,
                            product.DineInUnitPrice,
                            product.TakeawayUnitPrice),
                        $"product-add-{product.Id}")
                    .ConfigureAwait(true);
            }

            MenuProducts.Add(product);
            NewProductName = string.Empty;
            NewProductSku = string.Empty;
            NewProductDinePriceText = string.Empty;
            NewProductTakeawayPriceText = string.Empty;
            StatusMessage = $"Added “{product.Name}” to {product.CategoryName}."
                + (UseCloudCatalog ? " Syncing to Neon in the background." : string.Empty);
        }
        catch (Exception ex)
        {
            StatusMessage = ex.Message;
        }
    }

    [RelayCommand]
    private async Task OpenEditMenuItemAsync(ProductItem? product)
    {
        if (product is null)
        {
            return;
        }

        if (Categories.Count == 0)
        {
            await LoadCatalogAsync().ConfigureAwait(true);
        }

        EditingProductId = product.Id;
        EditProductName = product.Name;
        EditProductSku = product.Sku ?? string.Empty;
        EditProductDinePriceText = product.DineInUnitPrice.ToString("0.##");
        EditProductTakeawayPriceText = product.TakeawayUnitPrice.ToString("0.##");
        EditProductIsAvailable = product.IsAvailable;
        BindEditProductCategory(product.CategoryId);
        CurrentScreen = OperationsManagementScreen.EditMenuItem;
    }

    [RelayCommand]
    private async Task SaveProductEditsAsync()
    {
        if (EditingProductId is null)
        {
            StatusMessage = "Open a menu item to edit first.";
            return;
        }

        if (EditProductCategory is null)
        {
            BindEditProductCategory(
                MenuProducts.FirstOrDefault(item => item.Id == EditingProductId)?.CategoryId);
            if (EditProductCategory is null)
            {
                StatusMessage = "Pick a category for this item.";
                return;
            }
        }

        if (!TryParseMenuPrices(EditProductDinePriceText, EditProductTakeawayPriceText, out var dinePrice, out var takeawayPrice))
        {
            StatusMessage = "Enter valid dine-in and takeaway prices.";
            return;
        }

        try
        {
            var updated = await _catalog.UpdateProductAsync(
                    EditingProductId.Value,
                    EditProductCategory.Id,
                    EditProductName,
                    EditProductSku,
                    dinePrice,
                    takeawayPrice,
                    EditProductIsAvailable)
                .ConfigureAwait(true);
            if (UseCloudCatalog)
            {
                await _catalogSync.EnqueueAndTryPushAsync(
                        CatalogSyncOperations.ProductUpdate,
                        new PendingProductUpdatePayload(
                            updated.Id,
                            updated.CategoryId,
                            updated.Name,
                            updated.Sku,
                            updated.DineInUnitPrice,
                            updated.TakeawayUnitPrice,
                            updated.IsAvailable),
                        $"product-update-{updated.Id}-{DateTimeOffset.UtcNow.Ticks}")
                    .ConfigureAwait(true);
            }

            await LoadCatalogAsync().ConfigureAwait(true);
            StatusMessage = $"Updated “{updated.Name}”.";
            CurrentScreen = OperationsManagementScreen.MenuList;
        }
        catch (Exception ex)
        {
            StatusMessage = ex.Message;
        }
    }

    [RelayCommand]
    private async Task ToggleProductAvailabilityAsync(ProductItem? product)
    {
        if (product is null)
        {
            return;
        }

        var showOnMenu = !product.IsAvailable;
        await _catalog.SetProductAvailabilityAsync(product.Id, showOnMenu).ConfigureAwait(true);
        if (UseCloudCatalog)
        {
            await _catalogSync.EnqueueAndTryPushAsync(
                    CatalogSyncOperations.ProductAvailability,
                    new PendingProductAvailabilityPayload(product.Id, showOnMenu),
                    $"product-avail-{product.Id}-{showOnMenu}")
                .ConfigureAwait(true);
        }
        await LoadCatalogAsync().ConfigureAwait(true);
        StatusMessage = showOnMenu
            ? $"“{product.Name}” visible on billing menu."
            : $"“{product.Name}” hidden from billing menu.";
    }

    [RelayCommand]
    private async Task DeleteEditingMenuItemAsync()
    {
        if (EditingProductId is null)
        {
            return;
        }

        var productId = EditingProductId.Value;
        await _catalog.RemoveProductAsync(productId).ConfigureAwait(true);
        if (UseCloudCatalog)
        {
            await _catalogSync.EnqueueAndTryPushAsync(
                    CatalogSyncOperations.ProductDelete,
                    new PendingProductDeletePayload(productId),
                    $"product-delete-{productId}")
                .ConfigureAwait(true);
        }
        EditingProductId = null;
        await LoadCatalogAsync().ConfigureAwait(true);
        StatusMessage = "Menu item deleted.";
        CurrentScreen = OperationsManagementScreen.MenuList;
    }

    [RelayCommand]
    private async Task DeleteMenuItemAsync(ProductItem? product)
    {
        if (product is null)
        {
            return;
        }

        await _catalog.RemoveProductAsync(product.Id).ConfigureAwait(true);
        if (UseCloudCatalog)
        {
            await _catalogSync.EnqueueAndTryPushAsync(
                    CatalogSyncOperations.ProductDelete,
                    new PendingProductDeletePayload(product.Id),
                    $"product-delete-{product.Id}")
                .ConfigureAwait(true);
        }
        var existing = MenuProducts.FirstOrDefault(item => item.Id == product.Id);
        if (existing is not null)
        {
            MenuProducts.Remove(existing);
            RefreshMenuListFilter();
        }

        StatusMessage = $"Removed “{product.Name}”.";
    }

    [RelayCommand]
    private async Task ViewBillAsync(DemoBillSummary? bill)
    {
        if (bill is null)
        {
            return;
        }

        var body = await ResolvePreviewTextAsync(bill).ConfigureAwait(true);
        var result = _receiptPrint.PrintReceipt($"Bill {bill.BillNumber}", body, _localSettings.Current.BillPaperWidthMm);
        StatusMessage = result.Success ? $"Reprinted bill {bill.BillNumber}." : result.Message;
    }

    private void OnCatalogChanged() => _ = LoadCatalogAsync();

    private async Task LoadCatalogAsync()
    {
        try
        {
            await _catalog.EnsureSeededAsync().ConfigureAwait(true);
            var categories = await _catalog.GetCategoriesAsync().ConfigureAwait(true);
            var products = await _catalog.GetProductsAsync(includeUnavailable: true).ConfigureAwait(true);
            var mergedCategories = CatalogUiHelper.MergeCategoriesForDisplay(categories, products);

            Categories.Clear();
            foreach (var category in mergedCategories)
            {
                Categories.Add(category);
            }

            MenuProducts.Clear();
            foreach (var product in products)
            {
                MenuProducts.Add(product);
            }

            RebuildMenuCategoryFilters();
            RefreshMenuListFilter();

            if (SelectedCategoryForRename is null || Categories.All(category => category.Id != SelectedCategoryForRename.Id))
            {
                SelectedCategoryForRename = Categories.FirstOrDefault();
            }

            if (SelectedCategoryForRename is not null)
            {
                EditCategoryName = SelectedCategoryForRename.Name;
            }

            if (SelectedCategoryForProduct is null || Categories.All(category => category.Id != SelectedCategoryForProduct.Id))
            {
                SelectedCategoryForProduct = Categories.FirstOrDefault();
            }

            ResyncEditFormAfterCatalogReload();
        }
        catch (Exception ex)
        {
            StatusMessage = $"Could not load menu: {ex.Message}";
        }
    }

    private void ResyncEditFormAfterCatalogReload()
    {
        if (CurrentScreen != OperationsManagementScreen.EditMenuItem || EditingProductId is null)
        {
            return;
        }

        var categoryId = MenuProducts.FirstOrDefault(item => item.Id == EditingProductId)?.CategoryId
            ?? EditProductCategory?.Id;
        BindEditProductCategory(categoryId);
    }

    private void BindEditProductCategory(Guid? categoryId)
    {
        EditProductCategory = categoryId is null
            ? Categories.FirstOrDefault()
            : Categories.FirstOrDefault(category => category.Id == categoryId.Value)
              ?? Categories.FirstOrDefault();
    }

    private async Task<string> ResolvePreviewTextAsync(DemoBillSummary bill)
    {
        var regenerated = _previewBuilder.TryBuild(bill, ShowGstOnViewBill);
        if (!string.IsNullOrWhiteSpace(regenerated))
        {
            return regenerated;
        }

        if (UseCloudCatalog)
        {
            var fromCloud = await TryBuildPreviewFromCloudAsync(bill).ConfigureAwait(true);
            if (!string.IsNullOrWhiteSpace(fromCloud))
            {
                return fromCloud;
            }
        }

        if (ShowGstOnViewBill)
        {
            if (!string.IsNullOrWhiteSpace(bill.InvoicePreviewWithGst))
            {
                return bill.InvoicePreviewWithGst;
            }

            if (!string.IsNullOrWhiteSpace(bill.InvoicePreviewText))
            {
                return bill.InvoicePreviewText;
            }
        }
        else if (!string.IsNullOrWhiteSpace(bill.InvoicePreviewWithoutGst))
        {
            return bill.InvoicePreviewWithoutGst;
        }

        return BuildFallbackPreview(bill, ShowGstOnViewBill);
    }

    private async Task<string?> TryBuildPreviewFromCloudAsync(DemoBillSummary bill)
    {
        try
        {
            var detail = await _cloudBilling.GetBillDetailAsync(bill.BillNumber).ConfigureAwait(true);
            if (detail is null || string.IsNullOrWhiteSpace(detail.TaxSnapshotJson))
            {
                return null;
            }

            var snapshot = GstTaxSnapshotSerializer.Deserialize(detail.TaxSnapshotJson);
            if (snapshot is null)
            {
                return null;
            }

            return _billPreview.BuildInvoicePreview(
                detail.BillNumber,
                detail.TokenNumber ?? bill.TokenNumber,
                customerName: null,
                cashierName: _options.CashierName,
                orderType: "Takeaway",
                lines: [],
                snapshot,
                ShowGstOnViewBill,
                detail.PaymentMethod);
        }
        catch
        {
            return null;
        }
    }

    private static string BuildFallbackPreview(DemoBillSummary bill, bool withGst)
    {
        var builder = new StringBuilder();
        builder.AppendLine(withGst ? "TAX INVOICE (summary)" : "BILL (summary, no GST breakdown)");
        builder.AppendLine($"Bill: {bill.BillNumber}");
        if (!string.IsNullOrWhiteSpace(bill.TokenNumber))
        {
            builder.AppendLine($"Token: {bill.TokenNumber}");
        }

        builder.AppendLine($"Payment: {bill.PaymentMethod}");
        builder.AppendLine($"Total: {bill.GrandTotal:C}");
        builder.AppendLine($"Completed: {bill.CompletedAtUtc:g}");
        builder.AppendLine();
        builder.AppendLine("Complete a new payment to enable full GST replay on this screen.");
        return builder.ToString();
    }

    private static bool TryParseMenuPrices(
        string dineText,
        string takeawayText,
        out decimal dinePrice,
        out decimal takeawayPrice)
    {
        dinePrice = 0;
        takeawayPrice = 0;
        return decimal.TryParse(dineText.Trim(), out dinePrice)
            && decimal.TryParse(takeawayText.Trim(), out takeawayPrice)
            && dinePrice >= 0
            && takeawayPrice >= 0;
    }

    private void RebuildMenuCategoryFilters()
    {
        var previousCategoryId = SelectedMenuCategoryFilter?.CategoryId;
        MenuCategoryFilters.Clear();
        MenuCategoryFilters.Add(MenuCategoryFilterItem.All);
        foreach (var category in Categories)
        {
            MenuCategoryFilters.Add(MenuCategoryFilterItem.FromCategory(category));
        }

        SelectedMenuCategoryFilter = previousCategoryId is Guid id
            ? MenuCategoryFilters.FirstOrDefault(filter => filter.CategoryId == id) ?? MenuCategoryFilterItem.All
            : MenuCategoryFilterItem.All;
    }

    private void RefreshMenuListFilter()
    {
        var query = MenuListSearchText.Trim();
        var categoryId = SelectedMenuCategoryFilter?.CategoryId;

        FilteredMenuProducts.Clear();
        foreach (var product in MenuProducts)
        {
            if (categoryId is Guid id && product.CategoryId != id)
            {
                continue;
            }

            if (query.Length > 0 && !MatchesMenuListSearch(product, query))
            {
                continue;
            }

            FilteredMenuProducts.Add(product);
        }

        var total = MenuProducts.Count;
        var shown = FilteredMenuProducts.Count;
        MenuListFilterSummary = total == shown
            ? $"{shown} item{(shown == 1 ? "" : "s")}"
            : $"Showing {shown} of {total}";
    }

    private static bool MatchesMenuListSearch(ProductItem product, string query) =>
        product.Name.Contains(query, StringComparison.OrdinalIgnoreCase)
        || product.CategoryName.Contains(query, StringComparison.OrdinalIgnoreCase)
        || (product.Sku?.Contains(query, StringComparison.OrdinalIgnoreCase) ?? false);

    [RelayCommand]
    private void ClearMenuListFilters()
    {
        MenuListSearchText = string.Empty;
        SelectedMenuCategoryFilter = MenuCategoryFilterItem.All;
    }
}