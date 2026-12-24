using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantPOS.Application.Abstractions;
using RestaurantPOS.Application.Authorization;
using RestaurantPOS.Contracts.Expenses;
using RestaurantPOS.Domain.Entities.Billing;
using RestaurantPOS.Infrastructure.Persistence;

namespace RestaurantPOS.BranchApi.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/expenses")]
public sealed class ExpensesController(BranchDbContext dbContext, ITenantContext tenantContext) : ControllerBase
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
            return Ok(ToDto(existing));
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
        return Ok(ToDto(entity));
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
            .FirstOrDefaultAsync(expense => expense.Id == id && expense.BranchId == tenantContext.BranchId, cancellationToken)
            .ConfigureAwait(false);
        if (entity is null)
        {
            return NotFound();
        }

        dbContext.Expenses.Remove(entity);
        await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    private static ExpenseDto ToDto(Expense entity) =>
        new(entity.Id, entity.Category, entity.Description, entity.Amount, entity.ExpenseDateUtc, null);
}