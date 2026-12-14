using Microsoft.EntityFrameworkCore;
using RestaurantPOS.Contracts.Printing;
using RestaurantPOS.Domain.Entities.Catalog;
using RestaurantPOS.Domain.Entities.Printing;
using RestaurantPOS.Infrastructure.Persistence;

namespace RestaurantPOS.Infrastructure.Services.Printing;

public sealed class KotRoutingService(BranchDbContext dbContext)
{
    public async Task<Dictionary<Guid, List<KotSendLineDto>>> RouteAsync(
        IReadOnlyList<KotSendLineDto> lines,
        Guid organizationId,
        Guid branchId,
        CancellationToken cancellationToken)
    {
        var categoryIds = lines.Select(line => line.CategoryId).Distinct().ToList();
        var categories = await dbContext.Categories.AsNoTracking()
            .Where(category => category.OrganizationId == organizationId
                && category.BranchId == branchId
                && categoryIds.Contains(category.Id))
            .ToDictionaryAsync(category => category.Id, cancellationToken)
            .ConfigureAwait(false);

        var stations = await dbContext.KitchenStations.AsNoTracking()
            .Where(station => station.OrganizationId == organizationId && station.BranchId == branchId && station.IsActive)
            .ToDictionaryAsync(station => station.Id, cancellationToken)
            .ConfigureAwait(false);

        var printers = await dbContext.Printers.AsNoTracking()
            .Where(printer => printer.OrganizationId == organizationId && printer.BranchId == branchId && printer.IsActive)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        var defaultKitchenPrinter = printers.FirstOrDefault(printer => printer.IsKitchenPrinter)
            ?? throw new InvalidOperationException("No active kitchen printer configured for this branch.");

        var buckets = new Dictionary<Guid, List<KotSendLineDto>>();

        foreach (var line in lines)
        {
            var printerId = ResolvePrinterId(line.CategoryId, categories, stations, defaultKitchenPrinter.Id);
            if (!buckets.TryGetValue(printerId, out var bucket))
            {
                bucket = [];
                buckets[printerId] = bucket;
            }

            bucket.Add(line);
        }

        return buckets;
    }

    private static Guid ResolvePrinterId(
        Guid categoryId,
        IReadOnlyDictionary<Guid, Category> categories,
        IReadOnlyDictionary<Guid, Domain.Entities.Kitchen.KitchenStation> stations,
        Guid defaultPrinterId)
    {
        if (!categories.TryGetValue(categoryId, out var category))
        {
            return defaultPrinterId;
        }

        if (category.PrinterId is not null)
        {
            return category.PrinterId.Value;
        }

        if (category.KitchenStationId is not null
            && stations.TryGetValue(category.KitchenStationId.Value, out var station)
            && station.DefaultPrinterId is not null)
        {
            return station.DefaultPrinterId.Value;
        }

        return defaultPrinterId;
    }
}