using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantPOS.Application.Abstractions;
using RestaurantPOS.Application.Authorization;
using RestaurantPOS.Contracts.Catalog;
using RestaurantPOS.Domain.Entities.Catalog;
using RestaurantPOS.Domain.Entities.Devices;
using RestaurantPOS.Domain.Entities.Kitchen;
using RestaurantPOS.Domain.Entities.Operations;
using RestaurantPOS.Domain.Entities.Billing;
using RestaurantPOS.Domain.Entities.Printing;
using RestaurantPOS.Domain.Entities.Sync;
using RestaurantPOS.Infrastructure.Persistence;
using RestaurantPOS.Infrastructure.Services.Catalog;
using RestaurantPOS.Infrastructure.Services.Gst;

namespace RestaurantPOS.BranchApi.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/categories")]
public sealed class CategoriesController(
    IBranchCrudService<Category> service,
    BranchDbContext dbContext,
    ITenantContext tenantContext) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = PermissionPolicies.CatalogWrite)]
    public async Task<ActionResult<IEnumerable<CategoryDto>>> List(CancellationToken cancellationToken)
    {
        var items = await service.ListAsync(cancellationToken).ConfigureAwait(false);
        return Ok(items.Select(entity => new CategoryDto(entity.Id, entity.Name, entity.SortOrder, entity.IsActive)));
    }

    [HttpPost]
    [Authorize(Policy = PermissionPolicies.CatalogWrite)]
    public async Task<ActionResult<CategoryDto>> Create([FromBody] CreateCategoryRequest request, CancellationToken cancellationToken)
    {
        var trimmedName = request.Name.Trim();
        if (await CategoryCatalogRules.HasActiveDuplicateNameAsync(
                dbContext,
                tenantContext,
                trimmedName,
                excludeCategoryId: null,
                cancellationToken)
            .ConfigureAwait(false))
        {
            return Conflict($"A category named “{trimmedName}” already exists.");
        }

        var entity = await service.CreateAsync(new Category
        {
            Name = trimmedName,
            SortOrder = request.SortOrder,
            IsActive = true,
        }, cancellationToken).ConfigureAwait(false);

        return Ok(new CategoryDto(entity.Id, entity.Name, entity.SortOrder, entity.IsActive));
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = PermissionPolicies.CatalogWrite)]
    public async Task<ActionResult<CategoryDto>> Update(Guid id, [FromBody] UpdateCategoryRequest request, CancellationToken cancellationToken)
    {
        var trimmedName = request.Name.Trim();
        if (request.IsActive
            && await CategoryCatalogRules.HasActiveDuplicateNameAsync(
                dbContext,
                tenantContext,
                trimmedName,
                excludeCategoryId: id,
                cancellationToken)
            .ConfigureAwait(false))
        {
            return Conflict($"A category named “{trimmedName}” already exists.");
        }

        var entity = await service.UpdateAsync(id, category =>
        {
            category.Name = trimmedName;
            category.SortOrder = request.SortOrder;
            category.IsActive = request.IsActive;
        }, cancellationToken).ConfigureAwait(false);

        return entity is null ? NotFound() : Ok(new CategoryDto(entity.Id, entity.Name, entity.SortOrder, entity.IsActive));
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = PermissionPolicies.CatalogWrite)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        if (await CategoryCatalogRules.CategoryHasMenuItemsAsync(dbContext, tenantContext, id, cancellationToken)
            .ConfigureAwait(false))
        {
            return Conflict(
                "This category cannot be removed because it still has menu items. Move or remove those items first.");
        }

        var entity = await service.UpdateAsync(
                id,
                category => category.IsActive = false,
                cancellationToken)
            .ConfigureAwait(false);
        return entity is null ? NotFound() : NoContent();
    }
}

[ApiController]
[Authorize]
[Route("api/v1/products")]
public sealed class ProductsController(IBranchCrudService<Product> service, BranchDbContext dbContext, ITenantContext tenantContext) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = PermissionPolicies.CatalogWrite)]
    public async Task<ActionResult<IEnumerable<ProductDto>>> List(CancellationToken cancellationToken)
    {
        var items = await dbContext.Products.AsNoTracking()
            .Include(product => product.TaxClassification)
            .Where(product => product.OrganizationId == tenantContext.OrganizationId && product.BranchId == tenantContext.BranchId)
            .OrderBy(product => product.Name)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        return Ok(items.Select(GstMapping.ToProductDto));
    }

    [HttpPost]
    [Authorize(Policy = PermissionPolicies.CatalogWrite)]
    public async Task<ActionResult<ProductDto>> Create([FromBody] CreateProductRequest request, CancellationToken cancellationToken)
    {
        var takeaway = request.TakeawayBasePrice ?? request.BasePrice;
        var dineIn = request.DineInBasePrice ?? request.BasePrice;
        var productId = request.Id is Guid requestedId && requestedId != Guid.Empty
            ? requestedId
            : Guid.NewGuid();
        var entity = await service.CreateAsync(new Product
        {
            Id = productId,
            CategoryId = request.CategoryId,
            TaxClassificationId = request.TaxClassificationId,
            Name = request.Name,
            Sku = ProductSkuRules.Resolve(request.Sku, productId),
            HsnSac = request.HsnSac,
            BasePrice = takeaway,
            DineInBasePrice = dineIn,
            TakeawayBasePrice = takeaway,
            IsActive = true,
        }, cancellationToken).ConfigureAwait(false);

        var loaded = await dbContext.Products.AsNoTracking().Include(product => product.TaxClassification)
            .FirstAsync(product => product.Id == entity.Id, cancellationToken).ConfigureAwait(false);
        return Ok(GstMapping.ToProductDto(loaded));
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = PermissionPolicies.CatalogWrite)]
    public async Task<ActionResult<ProductDto>> Update(Guid id, [FromBody] UpdateProductRequest request, CancellationToken cancellationToken)
    {
        var entity = await service.UpdateAsync(id, product =>
        {
            var takeaway = request.TakeawayBasePrice ?? request.BasePrice;
            var dineIn = request.DineInBasePrice ?? request.BasePrice;
            product.CategoryId = request.CategoryId;
            product.TaxClassificationId = request.TaxClassificationId;
            product.Name = request.Name;
            product.Sku = ProductSkuRules.Resolve(request.Sku, id);
            product.BasePrice = takeaway;
            product.DineInBasePrice = dineIn;
            product.TakeawayBasePrice = takeaway;
            product.IsActive = request.IsActive;
        }, cancellationToken).ConfigureAwait(false);

        if (entity is null)
        {
            return NotFound();
        }

        var loaded = await dbContext.Products.AsNoTracking().Include(product => product.TaxClassification)
            .FirstAsync(product => product.Id == entity.Id, cancellationToken).ConfigureAwait(false);
        return Ok(GstMapping.ToProductDto(loaded));
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = PermissionPolicies.CatalogWrite)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken) =>
        await service.DeleteAsync(id, cancellationToken).ConfigureAwait(false) ? NoContent() : NotFound();
}

[ApiController]
[Authorize]
[Route("api/v1/resources")]
public sealed class BranchGenericResourceController(
    IServiceProvider serviceProvider,
    ITenantContext tenantContext) : ControllerBase
{
    [HttpGet("{resource}")]
    [Authorize(Policy = PermissionPolicies.ReportsRead)]
    public async Task<IActionResult> List(string resource, CancellationToken cancellationToken)
    {
        return resource.ToLowerInvariant() switch
        {
            "tax-classifications" => Ok(await ListOf<TaxClassification>(cancellationToken)),
            "product-variants" => Ok(await ListOf<ProductVariant>(cancellationToken)),
            "tables" => Ok(await ListOf<DiningTable>(cancellationToken)),
            "orders" => Ok(await ListOf<Order>(cancellationToken)),
            "order-items" => Ok(await ListOf<OrderItem>(cancellationToken)),
            "bills" => Ok(await ListOf<Bill>(cancellationToken)),
            "bill-items" => Ok(await ListOf<BillItem>(cancellationToken)),
            "payments" => Ok(await ListOf<Payment>(cancellationToken)),
            "kot-tickets" => Ok(await ListOf<KotTicket>(cancellationToken)),
            "kot-ticket-items" => Ok(await ListOf<KotTicketItem>(cancellationToken)),
            "printers" => Ok(await ListOf<Printer>(cancellationToken)),
            "invoice-templates" => Ok(await ListOf<InvoiceTemplate>(cancellationToken)),
            "devices" => Ok(await ListOf<Device>(cancellationToken)),
            "terminals" => Ok(await ListOf<Terminal>(cancellationToken)),
            "sync-outbox" => Ok(await ListOf<SyncOutboxMessage>(cancellationToken)),
            "sync-inbox" => Ok(await ListOf<SyncInboxMessage>(cancellationToken)),
            _ => NotFound(),
        };
    }

    private async Task<IReadOnlyList<object>> ListOf<TEntity>(CancellationToken cancellationToken)
        where TEntity : Domain.Common.BranchScopedEntity
    {
        _ = tenantContext.OrganizationId;
        var service = (IBranchCrudService<TEntity>)serviceProvider.GetRequiredService(typeof(IBranchCrudService<TEntity>));
        var list = await service.ListAsync(cancellationToken).ConfigureAwait(false);
        return list.Cast<object>().ToList();
    }
}