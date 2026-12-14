using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using RestaurantPOS.Desktop.Models;
using RestaurantPOS.Desktop.Persistence;
using RestaurantPOS.Gst;
using RestaurantPOS.Gst.Models;

namespace RestaurantPOS.Desktop.Services;

public sealed class TableOrderStore(
    IDbContextFactory<LocalPosDbContext> dbFactory,
    IGstBillComposer gstBillComposer) : ITableOrderStore
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<TableOrderState?> GetAsync(int tableNumber, CancellationToken cancellationToken = default)
    {
        ValidateTable(tableNumber);
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var record = await db.TableOrders.AsNoTracking()
            .FirstOrDefaultAsync(row => row.TableNumber == tableNumber, cancellationToken)
            .ConfigureAwait(false);

        return record is null ? null : Deserialize(record.PayloadJson);
    }

    public async Task SaveAsync(TableOrderState state, CancellationToken cancellationToken = default)
    {
        ValidateTable(state.TableNumber);
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var json = JsonSerializer.Serialize(state, JsonOptions);
        var existing = await db.TableOrders.FirstOrDefaultAsync(row => row.TableNumber == state.TableNumber, cancellationToken)
            .ConfigureAwait(false);

        if (existing is null)
        {
            db.TableOrders.Add(new TableOrderRecord
            {
                TableNumber = state.TableNumber,
                PayloadJson = json,
                UpdatedAtUtc = DateTimeOffset.UtcNow,
            });
        }
        else
        {
            existing.PayloadJson = json;
            existing.UpdatedAtUtc = DateTimeOffset.UtcNow;
        }

        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task ClearAsync(int tableNumber, CancellationToken cancellationToken = default)
    {
        ValidateTable(tableNumber);
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var rows = await db.TableOrders.Where(row => row.TableNumber == tableNumber).ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        if (rows.Count > 0)
        {
            db.TableOrders.RemoveRange(rows);
            await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
    }

    public async Task<IReadOnlyList<TableOrderSummary>> ListSummariesAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var records = await db.TableOrders.AsNoTracking().ToListAsync(cancellationToken).ConfigureAwait(false);
        var byTable = records.ToDictionary(row => row.TableNumber, row => Deserialize(row.PayloadJson));

        var summaries = new List<TableOrderSummary>(ITableOrderStore.TableCount);
        for (var table = 1; table <= ITableOrderStore.TableCount; table++)
        {
            if (!byTable.TryGetValue(table, out var state) || state is null || state.Lines.Count == 0)
            {
                summaries.Add(new TableOrderSummary { TableNumber = table });
                continue;
            }

            var cartLines = ToCartLines(state.Lines);
            var snapshot = gstBillComposer.Calculate(cartLines, state.DiscountAmount);
            var itemCount = (int)state.Lines.Sum(line => line.Quantity);
            summaries.Add(new TableOrderSummary
            {
                TableNumber = table,
                IsOccupied = true,
                ItemCount = itemCount,
                GrandTotal = snapshot.GrandTotal,
                ItemNames = state.Lines.Select(line => $"{line.ProductName} ×{line.Quantity:G0}").ToList(),
            });
        }

        return summaries;
    }

    private static TableOrderState? Deserialize(string json)
    {
        try
        {
            return JsonSerializer.Deserialize<TableOrderState>(json, JsonOptions);
        }
        catch
        {
            return null;
        }
    }

    public static IReadOnlyList<CartLineItem> ToCartLines(IReadOnlyList<TableOrderLine> lines) =>
        lines.Select(line => new CartLineItem
        {
            ProductId = line.ProductId,
            ProductName = line.ProductName,
            UnitPrice = line.UnitPrice,
            Quantity = line.Quantity,
            Notes = line.Notes,
        }).ToList();

    public static IReadOnlyList<TableOrderLine> FromCartLines(IEnumerable<CartLineItem> lines) =>
        lines.Select(line => new TableOrderLine
        {
            ProductId = line.ProductId,
            ProductName = line.ProductName,
            UnitPrice = line.UnitPrice,
            Quantity = line.Quantity,
            Notes = line.Notes,
        }).ToList();

    private static void ValidateTable(int tableNumber)
    {
        if (tableNumber is < 1 or > ITableOrderStore.TableCount)
        {
            throw new ArgumentOutOfRangeException(nameof(tableNumber), "Table number must be between 1 and 8.");
        }
    }
}