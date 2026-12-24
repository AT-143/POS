using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantPOS.Application.Abstractions;
using RestaurantPOS.Application.Authorization;
using RestaurantPOS.Contracts.Catalog;
using RestaurantPOS.Contracts.Expenses;
using RestaurantPOS.Contracts.Gst;
using RestaurantPOS.Domain.Entities.Billing;
using RestaurantPOS.Domain.Entities.Catalog;
using RestaurantPOS.Domain.Enums;
using RestaurantPOS.Infrastructure.Persistence;
using RestaurantPOS.Infrastructure.Services.Catalog;
using RestaurantPOS.Infrastructure.Services.Gst;

namespace RestaurantPOS.CloudApi.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/categories")]
public sealed class CloudCategoriesController(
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

        var category = new Category
        {
            Name = trimmedName,
            SortOrder = request.SortOrder,
            IsActive = true,
        };
        if (request.Id is Guid categoryId && categoryId != Guid.Empty)
        {
            category.Id = categoryId;
        }

        var entity = await service.CreateAsync(category, cancellationToken).ConfigureAwait(false);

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
public sealed class CloudProductsController(IBranchCrudService<Product> service, BranchDbContext dbContext, ITenantContext tenantContext) : ControllerBase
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
        var taxClassificationId = request.TaxClassificationId;
        if (taxClassificationId is null || taxClassificationId == Guid.Empty)
        {
            taxClassificationId = await dbContext.TaxClassifications.AsNoTracking()
                .Where(entry => entry.OrganizationId == tenantContext.OrganizationId
                    && entry.BranchId == tenantContext.BranchId)
                .OrderBy(entry => entry.Code)
                .Select(entry => entry.Id)
                .FirstOrDefaultAsync(cancellationToken)
                .ConfigureAwait(false);
            if (taxClassificationId == Guid.Empty)
            {
                return BadRequest("No tax classification configured for this branch.");
            }
        }

        var productId = request.Id is Guid requestedId && requestedId != Guid.Empty
            ? requestedId
            : Guid.NewGuid();
        var product = new Product
        {
            Id = productId,
            CategoryId = request.CategoryId,
            TaxClassificationId = taxClassificationId,
            Name = request.Name,
            Sku = ProductSkuRules.Resolve(request.Sku, productId),
            HsnSac = request.HsnSac,
            BasePrice = takeaway,
            DineInBasePrice = dineIn,
            TakeawayBasePrice = takeaway,
            IsActive = true,
        };

        var entity = await service.CreateAsync(product, cancellationToken).ConfigureAwait(false);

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
[Route("api/v1/bills")]
public sealed class CloudBillsController(
    IBillFinalizationService finalizationService,
    BranchDbContext dbContext,
    ITenantContext tenantContext) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = PermissionPolicies.BillsWrite)]
    public async Task<ActionResult<IEnumerable<BillSummaryDto>>> List(
        [FromQuery] int take = 100,
        CancellationToken cancellationToken = default)
    {
        if (tenantContext.OrganizationId is null || tenantContext.BranchId is null)
        {
            return Unauthorized();
        }

        take = Math.Clamp(take, 1, 500);
        var bills = await dbContext.Bills.AsNoTracking()
            .Include(bill => bill.Payments)
            .Where(bill => bill.OrganizationId == tenantContext.OrganizationId
                && bill.BranchId == tenantContext.BranchId
                && bill.IsFinalized)
            .OrderByDescending(bill => bill.FinalizedAtUtc)
            .Take(take)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        return Ok(bills.Select(bill =>
        {
            var payment = bill.Payments.OrderByDescending(p => p.RecordedAtUtc).FirstOrDefault();
            return new BillSummaryDto(
                bill.Id,
                bill.BillNumber,
                bill.TokenNumber,
                bill.GrandTotal,
                payment?.Method.ToString() ?? "Unknown",
                bill.FinalizedAtUtc);
        }));
    }

    [HttpGet("{billNumber}")]
    [Authorize(Policy = PermissionPolicies.BillsWrite)]
    public async Task<ActionResult<BillDetailDto>> GetByBillNumber(
        string billNumber,
        CancellationToken cancellationToken = default)
    {
        if (tenantContext.OrganizationId is null || tenantContext.BranchId is null)
        {
            return Unauthorized();
        }

        if (string.IsNullOrWhiteSpace(billNumber))
        {
            return BadRequest();
        }

        var normalized = billNumber.Trim();
        var bill = await dbContext.Bills.AsNoTracking()
            .Include(entry => entry.Payments)
            .FirstOrDefaultAsync(
                entry => entry.OrganizationId == tenantContext.OrganizationId
                    && entry.BranchId == tenantContext.BranchId
                    && entry.BillNumber == normalized
                    && entry.IsFinalized,
                cancellationToken)
            .ConfigureAwait(false);

        if (bill is null)
        {
            return NotFound();
        }

        var payment = bill.Payments.OrderByDescending(p => p.RecordedAtUtc).FirstOrDefault();
        return Ok(new BillDetailDto(
            bill.Id,
            bill.BillNumber,
            bill.TokenNumber,
            bill.GrandTotal,
            payment?.Method.ToString() ?? "Unknown",
            bill.FinalizedAtUtc,
            bill.TaxSnapshotJson,
            bill.InvoiceTemplateSnapshotJson));
    }

    [HttpPost("finalize")]
    [Authorize(Policy = PermissionPolicies.BillsWrite)]
    public async Task<ActionResult<FinalizeBillResponse>> Finalize(
        [FromBody] FinalizeBillRequest request,
        CancellationToken cancellationToken) =>
        Ok(await finalizationService.FinalizeAsync(request, cancellationToken).ConfigureAwait(false));
}

[ApiController]
[Authorize]
[Route("api/v1/expenses")]
public sealed class CloudExpensesController(BranchDbContext dbContext, ITenantContext tenantContext) : ControllerBase
{
    [HttpPost]
    [Authorize(Policy = PermissionPolicies.BillsWrite)]
    public async Task<ActionResult<ExpenseDto>> Create(
        [FromBody] CreateExpenseRequest request,
        CancellationToken cancellationToken)
    {
        if (tenantContext.OrganizationId is null || tenantContext.BranchId is null)
        {
            return BadRequest("Branch context is required.");
        }

        if (request.Amount <= 0)
        {
            return BadRequest("Amount must be greater than zero.");
        }

        var exists = await dbContext.Expenses
            .AnyAsync(expense => expense.Id == request.Id, cancellationToken)
            .ConfigureAwait(false);
        if (exists)
        {
            var existing = await dbContext.Expenses
                .AsNoTracking()
                .FirstAsync(expense => expense.Id == request.Id, cancellationToken)
                .ConfigureAwait(false);
            return Ok(new ExpenseDto(
                existing.Id,
                existing.Category,
                existing.Description,
                existing.Amount,
                existing.ExpenseDateUtc,
                request.Vendor));
        }

        var entity = new Expense
        {
            Id = request.Id,
            OrganizationId = tenantContext.OrganizationId.Value,
            BranchId = tenantContext.BranchId.Value,
            Category = request.Category.Trim(),
            Description = request.Description.Trim(),
            Amount = request.Amount,
            ExpenseDateUtc = request.ExpenseDateUtc,
        };

        dbContext.Expenses.Add(entity);
        await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Ok(new ExpenseDto(
            entity.Id,
            entity.Category,
            entity.Description,
            entity.Amount,
            entity.ExpenseDateUtc,
            request.Vendor));
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = PermissionPolicies.BillsWrite)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        if (tenantContext.BranchId is null)
        {
            return BadRequest();
        }

        var entity = await dbContext.Expenses
            .FirstOrDefaultAsync(
                expense => expense.Id == id && expense.BranchId == tenantContext.BranchId,
                cancellationToken)
            .ConfigureAwait(false);
        if (entity is null)
        {
            return NotFound();
        }

        dbContext.Expenses.Remove(entity);
        await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return NoContent();
    }
}