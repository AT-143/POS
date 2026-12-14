using Microsoft.EntityFrameworkCore;
using RestaurantPOS.Application.Abstractions;
using RestaurantPOS.Contracts.Invoicing;
using RestaurantPOS.Domain.Entities.Billing;
using RestaurantPOS.Domain.Enums;
using RestaurantPOS.Infrastructure.Persistence;
using RestaurantPOS.Invoicing.Templates;

namespace RestaurantPOS.Infrastructure.Services.Gst;

public sealed class InvoiceTemplateService(BranchDbContext dbContext, ITenantContext tenantContext) : IInvoiceTemplateService
{
    public async Task<IReadOnlyList<InvoiceTemplateSummaryDto>> ListAsync(CancellationToken cancellationToken = default)
    {
        EnsureTenant();
        var items = await dbContext.InvoiceTemplates.AsNoTracking()
            .Where(template => template.OrganizationId == tenantContext.OrganizationId && template.BranchId == tenantContext.BranchId)
            .OrderBy(template => template.Name)
            .ThenByDescending(template => template.TemplateVersion)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        return items.Select(template => new InvoiceTemplateSummaryDto(
            template.Id,
            template.Name,
            template.TemplateVersion,
            template.PaperWidthMm,
            template.IsDefault)).ToList();
    }

    public async Task<InvoiceTemplateDto?> GetAsync(Guid templateId, CancellationToken cancellationToken = default)
    {
        EnsureTenant();
        var template = await dbContext.InvoiceTemplates.AsNoTracking()
            .FirstOrDefaultAsync(
                entry => entry.Id == templateId
                    && entry.OrganizationId == tenantContext.OrganizationId
                    && entry.BranchId == tenantContext.BranchId,
                cancellationToken)
            .ConfigureAwait(false);

        return template is null ? null : ToDto(template);
    }

    public async Task<InvoiceTemplateDto> SaveAsync(SaveInvoiceTemplateRequest request, CancellationToken cancellationToken = default)
    {
        EnsureTenant();

        var latest = await dbContext.InvoiceTemplates
            .Where(template => template.OrganizationId == tenantContext.OrganizationId
                && template.BranchId == tenantContext.BranchId
                && template.Name == request.Name)
            .OrderByDescending(template => template.TemplateVersion)
            .FirstOrDefaultAsync(cancellationToken)
            .ConfigureAwait(false);

        var nextVersion = (latest?.TemplateVersion ?? 0) + 1;
        var definition = InvoiceTemplateSerializer.Deserialize(request.TemplateJson);
        definition.Name = request.Name;
        definition.TemplateVersion = nextVersion;
        definition.PaperWidthMm = request.PaperWidthMm;
        definition.LayoutKind = request.PaperWidthMm switch
        {
            <= 58 => InvoiceLayoutKind.Thermal58,
            >= 200 => InvoiceLayoutKind.A4,
            _ => InvoiceLayoutKind.Thermal80,
        };

        if (request.IsDefault)
        {
            var defaults = await dbContext.InvoiceTemplates
                .Where(template => template.OrganizationId == tenantContext.OrganizationId
                    && template.BranchId == tenantContext.BranchId
                    && template.IsDefault)
                .ToListAsync(cancellationToken)
                .ConfigureAwait(false);

            foreach (var template in defaults)
            {
                template.IsDefault = false;
            }
        }

        var entity = new InvoiceTemplate
        {
            OrganizationId = tenantContext.OrganizationId!.Value,
            BranchId = tenantContext.BranchId!.Value,
            Name = request.Name,
            TemplateVersion = nextVersion,
            PaperWidthMm = request.PaperWidthMm,
            TemplateJson = InvoiceTemplateSerializer.Serialize(definition),
            IsDefault = request.IsDefault,
        };

        dbContext.InvoiceTemplates.Add(entity);
        await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ToDto(entity);
    }

    public async Task<InvoiceTemplateDto?> ResolveForOrderTypeAsync(string? orderType, CancellationToken cancellationToken = default)
    {
        EnsureTenant();
        OrderType? parsed = null;
        if (!string.IsNullOrWhiteSpace(orderType) && Enum.TryParse<OrderType>(orderType, out var orderTypeValue))
        {
            parsed = orderTypeValue;
        }

        if (parsed is not null)
        {
            var assignment = await dbContext.InvoiceTemplateAssignments.AsNoTracking()
                .Where(entry => entry.OrganizationId == tenantContext.OrganizationId
                    && entry.BranchId == tenantContext.BranchId
                    && entry.IsActive
                    && entry.OrderType == parsed)
                .OrderByDescending(entry => entry.CreatedAtUtc)
                .FirstOrDefaultAsync(cancellationToken)
                .ConfigureAwait(false);

            if (assignment is not null)
            {
                return await GetAsync(assignment.InvoiceTemplateId, cancellationToken).ConfigureAwait(false);
            }
        }

        var defaultTemplate = await dbContext.InvoiceTemplates.AsNoTracking()
            .Where(template => template.OrganizationId == tenantContext.OrganizationId
                && template.BranchId == tenantContext.BranchId
                && template.IsDefault)
            .OrderByDescending(template => template.TemplateVersion)
            .FirstOrDefaultAsync(cancellationToken)
            .ConfigureAwait(false);

        return defaultTemplate is null ? null : ToDto(defaultTemplate);
    }

    private static InvoiceTemplateDto ToDto(InvoiceTemplate template) =>
        new(template.Id, template.Name, template.TemplateVersion, template.PaperWidthMm, template.TemplateJson, template.IsDefault);

    private void EnsureTenant()
    {
        if (tenantContext.OrganizationId is null || tenantContext.BranchId is null)
        {
            throw new InvalidOperationException("Tenant context is required.");
        }
    }
}