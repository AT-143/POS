using System.Globalization;
using ClosedXML.Excel;
using RestaurantPOS.Desktop.Models;

namespace RestaurantPOS.Desktop.Services;

public sealed class MenuCatalogExcelService(ILocalCatalogRepository catalog) : IMenuCatalogExcelService
{
    private const string MenuSheetName = "MenuItems";
    private const string CategoriesSheetName = "Categories";
    private const string InstructionsSheetName = "Instructions";

    public async Task ExportToFileAsync(string filePath, CancellationToken cancellationToken = default)
    {
        await catalog.EnsureSeededAsync(cancellationToken).ConfigureAwait(false);
        var categories = await catalog.GetCategoriesAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var products = await catalog.GetProductsAsync(includeUnavailable: true, cancellationToken).ConfigureAwait(false);

        using var workbook = new XLWorkbook();

        var instructions = workbook.Worksheets.Add(InstructionsSheetName);
        instructions.Cell(1, 1).Value = "RestaurantPOS menu bulk edit";
        instructions.Cell(2, 1).Value = "Edit MenuItems sheet and re-import to update existing rows or add new ones.";
        instructions.Cell(4, 1).Value = "ItemId — leave blank for new items; keep value to update existing.";
        instructions.Cell(5, 1).Value = "CategoryName — renames/moves item; creates category if missing on import.";
        instructions.Cell(6, 1).Value = "DineInPrice / TakeawayPrice — separate lists for table vs counter.";
        instructions.Cell(7, 1).Value = "Legacy Price column still imports as both prices if dine/takeaway blank.";
        instructions.Cell(8, 1).Value = "ShowOnMenu — TRUE or FALSE (billing visibility).";

        var categorySheet = workbook.Worksheets.Add(CategoriesSheetName);
        categorySheet.Cell(1, 1).Value = "CategoryId";
        categorySheet.Cell(1, 2).Value = "CategoryName";
        categorySheet.Cell(1, 3).Value = "SortOrder";
        categorySheet.Row(1).Style.Font.Bold = true;
        var categoryRow = 2;
        foreach (var category in categories)
        {
            categorySheet.Cell(categoryRow, 1).Value = category.Id.ToString();
            categorySheet.Cell(categoryRow, 2).Value = category.Name;
            categorySheet.Cell(categoryRow, 3).Value = category.SortOrder;
            categoryRow++;
        }

        var menu = workbook.Worksheets.Add(MenuSheetName);
        menu.Cell(1, 1).Value = "ItemId";
        menu.Cell(1, 2).Value = "CategoryName";
        menu.Cell(1, 3).Value = "ItemName";
        menu.Cell(1, 4).Value = "SKU";
        menu.Cell(1, 5).Value = "DineInPrice";
        menu.Cell(1, 6).Value = "TakeawayPrice";
        menu.Cell(1, 7).Value = "ShowOnMenu";
        menu.Row(1).Style.Font.Bold = true;

        var row = 2;
        foreach (var product in products)
        {
            menu.Cell(row, 1).Value = product.Id.ToString();
            menu.Cell(row, 2).Value = product.CategoryName;
            menu.Cell(row, 3).Value = product.Name;
            menu.Cell(row, 4).Value = product.Sku ?? string.Empty;
            menu.Cell(row, 5).Value = product.DineInUnitPrice;
            menu.Cell(row, 6).Value = product.TakeawayUnitPrice;
            menu.Cell(row, 7).Value = product.IsAvailable ? "TRUE" : "FALSE";
            row++;
        }

        menu.Columns().AdjustToContents();
        categorySheet.Columns().AdjustToContents();
        instructions.Columns().AdjustToContents();
        workbook.SaveAs(filePath);
    }

    public async Task<MenuBulkImportResult> ImportFromFileAsync(string filePath, CancellationToken cancellationToken = default)
    {
        using var workbook = new XLWorkbook(filePath);
        var menuSheet = workbook.Worksheets.FirstOrDefault(worksheet =>
                string.Equals(worksheet.Name, MenuSheetName, StringComparison.OrdinalIgnoreCase))
            ?? workbook.Worksheet(1);

        var parseErrors = new List<string>();
        var rows = ParseMenuSheet(menuSheet, parseErrors);
        if (rows.Count == 0)
        {
            return new MenuBulkImportResult
            {
                RowsSkipped = 0,
                Errors = parseErrors.Count > 0
                    ? parseErrors
                    : ["No menu rows found. Use the MenuItems sheet with header row."],
            };
        }

        var result = await catalog.ApplyBulkMenuRowsAsync(rows, cancellationToken).ConfigureAwait(false);
        if (parseErrors.Count == 0)
        {
            return result;
        }

        return new MenuBulkImportResult
        {
            CategoriesCreated = result.CategoriesCreated,
            ItemsCreated = result.ItemsCreated,
            ItemsUpdated = result.ItemsUpdated,
            RowsSkipped = result.RowsSkipped + parseErrors.Count,
            Errors = result.Errors.Concat(parseErrors).ToList(),
        };
    }

    private static List<MenuBulkRow> ParseMenuSheet(IXLWorksheet sheet, ICollection<string> errors)
    {
        var rows = new List<MenuBulkRow>();
        var lastRow = sheet.LastRowUsed()?.RowNumber() ?? 1;
        var legacyPriceColumn = string.Equals(
            sheet.Cell(1, 5).GetString().Trim(),
            "Price",
            StringComparison.OrdinalIgnoreCase);
        for (var rowIndex = 2; rowIndex <= lastRow; rowIndex++)
        {
            var categoryName = sheet.Cell(rowIndex, 2).GetString().Trim();
            var itemName = sheet.Cell(rowIndex, 3).GetString().Trim();
            if (string.IsNullOrWhiteSpace(categoryName) && string.IsNullOrWhiteSpace(itemName))
            {
                continue;
            }

            Guid? itemId = null;
            var itemIdText = sheet.Cell(rowIndex, 1).GetString().Trim();
            if (Guid.TryParse(itemIdText, out var parsedId))
            {
                itemId = parsedId;
            }

            var sku = sheet.Cell(rowIndex, 4).GetString().Trim();
            decimal price;
            decimal? dinePrice = null;
            decimal? takeawayPrice = null;
            if (legacyPriceColumn)
            {
                var priceText = sheet.Cell(rowIndex, 5).GetString().Trim();
                if (!TryParsePrice(sheet.Cell(rowIndex, 5), priceText, out price))
                {
                    errors.Add($"Row {rowIndex}: invalid price.");
                    continue;
                }
            }
            else
            {
                if (!TryParsePrice(sheet.Cell(rowIndex, 5), sheet.Cell(rowIndex, 5).GetString().Trim(), out var dine))
                {
                    errors.Add($"Row {rowIndex}: invalid dine-in price.");
                    continue;
                }

                if (!TryParsePrice(sheet.Cell(rowIndex, 6), sheet.Cell(rowIndex, 6).GetString().Trim(), out var takeaway))
                {
                    errors.Add($"Row {rowIndex}: invalid takeaway price.");
                    continue;
                }

                dinePrice = dine;
                takeawayPrice = takeaway;
                price = takeaway;
            }

            var showOnMenu = legacyPriceColumn
                ? ParseBool(sheet.Cell(rowIndex, 6).GetString(), defaultValue: true)
                : ParseBool(sheet.Cell(rowIndex, 7).GetString(), defaultValue: true);

            rows.Add(new MenuBulkRow
            {
                SourceRow = rowIndex,
                ItemId = itemId,
                CategoryName = categoryName,
                ItemName = itemName,
                Sku = string.IsNullOrWhiteSpace(sku) ? null : sku,
                Price = price,
                DineInPrice = dinePrice,
                TakeawayPrice = takeawayPrice,
                ShowOnMenu = showOnMenu,
            });
        }

        return rows;
    }

    private static bool TryParsePrice(IXLCell cell, string text, out decimal price)
    {
        if (cell.DataType == XLDataType.Number)
        {
            price = Convert.ToDecimal(cell.GetDouble(), CultureInfo.InvariantCulture);
            return true;
        }

        if (decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out price)
            || decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out price))
        {
            return true;
        }

        return false;
    }

    private static bool ParseBool(string text, bool defaultValue)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return defaultValue;
        }

        if (bool.TryParse(text, out var value))
        {
            return value;
        }

        return text.Trim() switch
        {
            "1" or "Y" or "YES" => true,
            "0" or "N" or "NO" => false,
            _ => defaultValue,
        };
    }
}