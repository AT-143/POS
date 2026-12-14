using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantPOS.Application.Abstractions;
using RestaurantPOS.Application.Authorization;
using RestaurantPOS.Contracts.Gst;
using RestaurantPOS.Contracts.Invoicing;
using RestaurantPOS.Domain.Entities.Billing;
using RestaurantPOS.Domain.Entities.Catalog;
using RestaurantPOS.Domain.Enums;
using RestaurantPOS.Infrastructure.Persistence;
using RestaurantPOS.Infrastructure.Services.Gst;
using RestaurantPOS.Invoicing.Templates;

namespace RestaurantPOS.BranchApi.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/gst/settings")]
public sealed class BranchGstSettingsController(BranchDbContext dbContext, ITenantContext tenantContext) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = PermissionPolicies.BillsWrite)]
    public async Task<ActionResult<BranchGstSettingsDto>> Get(CancellationToken cancellationToken)
    {
        EnsureTenant();
        var settings = await dbContext.BranchGstSettings.AsNoTracking()
            .FirstOrDefaultAsync(
                entry => entry.OrganizationId == tenantContext.OrganizationId && entry.BranchId == tenantContext.BranchId,
                cancellationToken)
            .ConfigureAwait(false);

        return settings is null ? NotFound() : Ok(GstMapping.ToDto(settings));
    }

    [HttpPut]
    [Authorize(Policy = PermissionPolicies.BillsWrite)]
    public async Task<ActionResult<BranchGstSettingsDto>> Upsert(
        [FromBody] UpsertBranchGstSettingsRequest request,
        CancellationToken cancellationToken)
    {
        EnsureTenant();
        var settings = await dbContext.BranchGstSettings
            .FirstOrDefaultAsync(
                entry => entry.OrganizationId == tenantContext.OrganizationId && entry.BranchId == tenantContext.BranchId,
                cancellationToken)
            .ConfigureAwait(false);

        settings ??= new BranchGstSettings
        {
            OrganizationId = tenantContext.OrganizationId!.Value,
            BranchId = tenantContext.BranchId!.Value,
        };

        settings.RegistrationStatus = Enum.Parse<GstRegistrationStatus>(request.RegistrationStatus, true);
        settings.Gstin = request.Gstin;
        settings.TaxRegime = Enum.Parse<GstTaxRegime>(request.TaxRegime, true);
        settings.BranchStateCode = request.BranchStateCode;
        settings.DiscountAllocatesBeforeTax = request.DiscountAllocatesBeforeTax;
        settings.DefaultDocumentType = Enum.Parse<GstInvoiceDocumentType>(request.DefaultDocumentType, true);
        settings.LegalBusinessName = request.LegalBusinessName;
        settings.TradeName = request.TradeName;
        settings.RegisteredAddress = request.RegisteredAddress;

        if (settings.Id == Guid.Empty)
        {
            settings.Id = Guid.NewGuid();
            dbContext.BranchGstSettings.Add(settings);
        }

        await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Ok(GstMapping.ToDto(settings));
    }

    private void EnsureTenant()
    {
        if (tenantContext.OrganizationId is null || tenantContext.BranchId is null)
        {
            throw new InvalidOperationException("Tenant context required.");
        }
    }
}

[ApiController]
[Authorize]
[Route("api/v1/gst/classifications")]
public sealed class TaxClassificationsController(BranchDbContext dbContext, ITenantContext tenantContext) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = PermissionPolicies.CatalogWrite)]
    public async Task<ActionResult<IEnumerable<TaxClassificationDto>>> List(CancellationToken cancellationToken)
    {
        var items = await dbContext.TaxClassifications.AsNoTracking()
            .Where(entry => entry.OrganizationId == tenantContext.OrganizationId && entry.BranchId == tenantContext.BranchId)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        return Ok(items.Select(entry => new TaxClassificationDto(
            entry.Id,
            entry.Code,
            entry.Name,
            entry.SupplyCategory.ToString(),
            entry.DefaultHsnSac,
            entry.CgstRate,
            entry.SgstRate,
            entry.IgstRate,
            entry.CessRate,
            entry.IsInclusive,
            entry.IsLegalClassificationLocked)));
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = PermissionPolicies.CatalogWrite)]
    public async Task<ActionResult<TaxClassificationDto>> Update(
        Guid id,
        [FromBody] UpdateTaxClassificationRequest request,
        CancellationToken cancellationToken)
    {
        var entity = await dbContext.TaxClassifications
            .FirstOrDefaultAsync(
                entry => entry.Id == id
                    && entry.OrganizationId == tenantContext.OrganizationId
                    && entry.BranchId == tenantContext.BranchId,
                cancellationToken)
            .ConfigureAwait(false);

        if (entity is null)
        {
            return NotFound();
        }

        if (entity.IsLegalClassificationLocked)
        {
            entity.Name = request.Name;
            entity.DefaultHsnSac = request.DefaultHsnSac;
            entity.CgstRate = request.CgstRate;
            entity.SgstRate = request.SgstRate;
            entity.IgstRate = request.IgstRate;
            entity.CessRate = request.CessRate;
            entity.IsInclusive = request.IsInclusive;
        }
        else
        {
            entity.Name = request.Name;
            entity.DefaultHsnSac = request.DefaultHsnSac;
            entity.CgstRate = request.CgstRate;
            entity.SgstRate = request.SgstRate;
            entity.IgstRate = request.IgstRate;
            entity.CessRate = request.CessRate;
            entity.IsInclusive = request.IsInclusive;
        }

        await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Ok(new TaxClassificationDto(
            entity.Id,
            entity.Code,
            entity.Name,
            entity.SupplyCategory.ToString(),
            entity.DefaultHsnSac,
            entity.CgstRate,
            entity.SgstRate,
            entity.IgstRate,
            entity.CessRate,
            entity.IsInclusive,
            entity.IsLegalClassificationLocked));
    }
}

[ApiController]
[Authorize]
[Route("api/v1/bills")]
public sealed class BillsController(IBillFinalizationService finalizationService) : ControllerBase
{
    [HttpPost("finalize")]
    [Authorize(Policy = PermissionPolicies.BillsWrite)]
    public async Task<ActionResult<FinalizeBillResponse>> Finalize(
        [FromBody] FinalizeBillRequest request,
        CancellationToken cancellationToken) =>
        Ok(await finalizationService.FinalizeAsync(request, cancellationToken).ConfigureAwait(false));
}

[ApiController]
[Authorize]
[Route("api/v1/invoice-templates")]
public sealed class InvoiceTemplatesController(IInvoiceTemplateService service) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = PermissionPolicies.BillsWrite)]
    public async Task<ActionResult<IEnumerable<InvoiceTemplateSummaryDto>>> List(CancellationToken cancellationToken) =>
        Ok(await service.ListAsync(cancellationToken).ConfigureAwait(false));

    [HttpGet("{id:guid}")]
    [Authorize(Policy = PermissionPolicies.BillsWrite)]
    public async Task<ActionResult<InvoiceTemplateDto>> Get(Guid id, CancellationToken cancellationToken)
    {
        var template = await service.GetAsync(id, cancellationToken).ConfigureAwait(false);
        return template is null ? NotFound() : Ok(template);
    }

    [HttpPost]
    [Authorize(Policy = PermissionPolicies.BillsWrite)]
    public async Task<ActionResult<InvoiceTemplateDto>> Save(
        [FromBody] SaveInvoiceTemplateRequest request,
        CancellationToken cancellationToken) =>
        Ok(await service.SaveAsync(request, cancellationToken).ConfigureAwait(false));

    [HttpGet("defaults/preview")]
    [Authorize(Policy = PermissionPolicies.BillsWrite)]
    public ActionResult<string> DefaultJson([FromQuery] int paperWidthMm = 80)
    {
        var layout = paperWidthMm switch
        {
            <= 58 => InvoiceLayoutKind.Thermal58,
            >= 200 => InvoiceLayoutKind.A4,
            _ => InvoiceLayoutKind.Thermal80,
        };

        return Ok(InvoiceTemplateSerializer.Serialize(InvoiceTemplateDefinition.CreateDefault(layout)));
    }
}