using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using RestaurantPOS.Application.Abstractions;
using RestaurantPOS.Contracts.Dining;
using RestaurantPOS.Domain.Entities.Catalog;
using RestaurantPOS.Infrastructure.Persistence;

namespace RestaurantPOS.Infrastructure.Services.Dining;

public sealed class BranchTableOrderService(
    BranchDbContext dbContext,
    ITenantContext tenantContext) : IBranchTableOrderService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<IReadOnlyList<DiningTableSummaryDto>> ListSummariesAsync(CancellationToken cancellationToken = default)
    {
        var orders = await dbContext.TableOpenOrders.AsNoTracking()
            .Where(row => row.OrganizationId == tenantContext.OrganizationId && row.BranchId == tenantContext.BranchId)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        var byTable = orders.ToDictionary(row => row.TableNumber, row => row);
        var summaries = new List<DiningTableSummaryDto>(DiningTableConstants.TableCount);
        for (var table = 1; table <= DiningTableConstants.TableCount; table++)
        {
            if (!byTable.TryGetValue(table, out var record))
            {
                summaries.Add(new DiningTableSummaryDto(table, false, 0, 0m, [], null));
                continue;
            }

            var payload = DeserializePayload(record.PayloadJson);
            var itemCount = (int)payload.Lines.Sum(line => line.Quantity);
            var subtotal = payload.Lines.Sum(line => line.UnitPrice * line.Quantity);
            var grandTotal = Math.Max(0m, subtotal - payload.DiscountAmount);
            var names = payload.Lines.Select(line => $"{line.ProductName} ×{line.Quantity:G0}").ToList();
            summaries.Add(new DiningTableSummaryDto(
                table,
                payload.Lines.Count > 0,
                itemCount,
                grandTotal,
                names,
                record.UpdatedAtUtc));
        }

        return summaries;
    }

    public async Task<DiningTableOrderDto?> GetOrderAsync(int tableNumber, CancellationToken cancellationToken = default)
    {
        ValidateTableNumber(tableNumber);
        var record = await FindOrderAsync(tableNumber, cancellationToken).ConfigureAwait(false);
        return record is null ? null : ToDto(tableNumber, record.PayloadJson, record.UpdatedAtUtc);
    }

    public async Task<DiningTableOrderDto> UpsertOrderAsync(
        int tableNumber,
        UpsertDiningTableOrderRequest request,
        CancellationToken cancellationToken = default)
    {
        ValidateTableNumber(tableNumber);
        var existing = await FindOrderAsync(tableNumber, cancellationToken).ConfigureAwait(false);
        var payload = existing is null
            ? CreateEmptyPayload()
            : DeserializePayload(existing.PayloadJson);

        if (!string.IsNullOrWhiteSpace(request.BillNumber))
        {
            payload.BillNumber = request.BillNumber.Trim();
        }

        if (!string.IsNullOrWhiteSpace(request.TokenNumber))
        {
            payload.TokenNumber = request.TokenNumber.Trim();
        }

        if (request.DiscountAmount is decimal discount)
        {
            payload.DiscountAmount = discount;
        }

        if (request.IsGstEnabled is bool gst)
        {
            payload.IsGstEnabled = gst;
        }

        var incoming = request.Lines?.ToList() ?? [];
        var mergedLines = request.Merge && payload.Lines.Count > 0
            ? MergeLines(payload.Lines, incoming)
            : incoming.ToList();
        payload.Lines = await EnrichLinesAsync(mergedLines, cancellationToken).ConfigureAwait(false);

        var updatedAt = DateTimeOffset.UtcNow;
        await SavePayloadAsync(tableNumber, existing, payload, updatedAt, cancellationToken).ConfigureAwait(false);
        return ToDto(tableNumber, SerializePayload(payload), updatedAt);
    }

    public async Task<DiningTableOrderDto> AddLineAsync(
        int tableNumber,
        AddDiningTableLineRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.Quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(request), "Quantity must be positive.");
        }

        var product = await dbContext.Products.AsNoTracking()
            .FirstOrDefaultAsync(
                row => row.Id == request.ProductId
                    && row.OrganizationId == tenantContext.OrganizationId
                    && row.BranchId == tenantContext.BranchId
                    && row.IsActive,
                cancellationToken)
            .ConfigureAwait(false)
            ?? throw new InvalidOperationException("Product not found or inactive.");

        var line = new DiningTableLineDto(
            product.Id,
            product.Name,
            product.DineInBasePrice > 0 ? product.DineInBasePrice : product.BasePrice,
            request.Quantity,
            string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim());

        return await UpsertOrderAsync(
            tableNumber,
            new UpsertDiningTableOrderRequest([line], Merge: true),
            cancellationToken).ConfigureAwait(false);
    }

    public async Task ClearOrderAsync(int tableNumber, CancellationToken cancellationToken = default)
    {
        ValidateTableNumber(tableNumber);
        var existing = await dbContext.TableOpenOrders
            .FirstOrDefaultAsync(
                row => row.TableNumber == tableNumber
                    && row.OrganizationId == tenantContext.OrganizationId
                    && row.BranchId == tenantContext.BranchId,
                cancellationToken)
            .ConfigureAwait(false);

        if (existing is not null)
        {
            dbContext.TableOpenOrders.Remove(existing);
            await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task SavePayloadAsync(
        int tableNumber,
        Domain.Entities.Operations.TableOpenOrder? existing,
        TableOrderPayload payload,
        DateTimeOffset updatedAt,
        CancellationToken cancellationToken)
    {
        var json = SerializePayload(payload);
        if (existing is null)
        {
            var (organizationId, branchId) = RequireTenant();
            dbContext.TableOpenOrders.Add(new Domain.Entities.Operations.TableOpenOrder
            {
                TableNumber = tableNumber,
                PayloadJson = json,
                UpdatedAtUtc = updatedAt,
                OrganizationId = organizationId,
                BranchId = branchId,
            });
        }
        else
        {
            existing.PayloadJson = json;
            existing.UpdatedAtUtc = updatedAt;
        }

        await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task<Domain.Entities.Operations.TableOpenOrder?> FindOrderAsync(
        int tableNumber,
        CancellationToken cancellationToken) =>
        await dbContext.TableOpenOrders
            .FirstOrDefaultAsync(
                row => row.TableNumber == tableNumber
                    && row.OrganizationId == tenantContext.OrganizationId
                    && row.BranchId == tenantContext.BranchId,
                cancellationToken)
            .ConfigureAwait(false);

    private async Task<List<DiningTableLineDto>> EnrichLinesAsync(
        IReadOnlyList<DiningTableLineDto> lines,
        CancellationToken cancellationToken)
    {
        if (lines.Count == 0)
        {
            return [];
        }

        var productIds = lines.Select(line => line.ProductId).Distinct().ToList();
        var products = await dbContext.Products.AsNoTracking()
            .Where(row => productIds.Contains(row.Id)
                && row.OrganizationId == tenantContext.OrganizationId
                && row.BranchId == tenantContext.BranchId)
            .ToDictionaryAsync(row => row.Id, cancellationToken)
            .ConfigureAwait(false);

        var enriched = new List<DiningTableLineDto>(lines.Count);
        foreach (var line in lines)
        {
            if (!products.TryGetValue(line.ProductId, out var product))
            {
                enriched.Add(line);
                continue;
            }

            var price = product.DineInBasePrice > 0 ? product.DineInBasePrice : product.BasePrice;
            enriched.Add(line with
            {
                UnitPrice = price,
                ProductName = string.IsNullOrWhiteSpace(line.ProductName) ? product.Name : line.ProductName,
            });
        }

        return enriched;
    }

    private static List<DiningTableLineDto> MergeLines(
        IReadOnlyList<DiningTableLineDto> existing,
        IReadOnlyList<DiningTableLineDto> incoming)
    {
        var merged = existing.ToList();
        foreach (var line in incoming)
        {
            var index = merged.FindIndex(
                row => row.ProductId == line.ProductId
                    && string.Equals(row.Notes ?? string.Empty, line.Notes ?? string.Empty, StringComparison.Ordinal));
            if (index < 0)
            {
                merged.Add(line);
                continue;
            }

            var current = merged[index];
            merged[index] = current with { Quantity = current.Quantity + line.Quantity };
        }

        return merged;
    }

    private static DiningTableOrderDto ToDto(int tableNumber, string json, DateTimeOffset updatedAt)
    {
        var payload = DeserializePayload(json);
        return new DiningTableOrderDto(
            tableNumber,
            "DineIn",
            string.IsNullOrWhiteSpace(payload.BillNumber) ? null : payload.BillNumber,
            string.IsNullOrWhiteSpace(payload.TokenNumber) ? null : payload.TokenNumber,
            payload.DiscountAmount,
            payload.IsGstEnabled,
            payload.Lines,
            updatedAt);
    }

    private static TableOrderPayload CreateEmptyPayload() => new();

    private static TableOrderPayload DeserializePayload(string json)
    {
        try
        {
            return JsonSerializer.Deserialize<TableOrderPayload>(json, JsonOptions) ?? new TableOrderPayload();
        }
        catch
        {
            return new TableOrderPayload();
        }
    }

    private static string SerializePayload(TableOrderPayload payload) =>
        JsonSerializer.Serialize(payload, JsonOptions);

    private (Guid OrganizationId, Guid BranchId) RequireTenant()
    {
        if (tenantContext.OrganizationId is null || tenantContext.BranchId is null)
        {
            throw new InvalidOperationException("Branch tenant context is not available.");
        }

        return (tenantContext.OrganizationId.Value, tenantContext.BranchId.Value);
    }

    private static void ValidateTableNumber(int tableNumber)
    {
        if (tableNumber is < 1 or > DiningTableConstants.TableCount)
        {
            throw new ArgumentOutOfRangeException(
                nameof(tableNumber),
                $"Table number must be between 1 and {DiningTableConstants.TableCount}.");
        }
    }

    private sealed class TableOrderPayload
    {
        public string BillNumber { get; set; } = string.Empty;

        public string TokenNumber { get; set; } = string.Empty;

        public decimal DiscountAmount { get; set; }

        public bool IsGstEnabled { get; set; } = true;

        public List<DiningTableLineDto> Lines { get; set; } = [];
    }
}