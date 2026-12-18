using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using RestaurantPOS.Application.Abstractions;
using RestaurantPOS.Contracts.Gst;
using RestaurantPOS.Domain.Entities.Billing;
using RestaurantPOS.Domain.Enums;
using RestaurantPOS.Gst;
using RestaurantPOS.Gst.Models;
using RestaurantPOS.Infrastructure.Persistence;
using RestaurantPOS.Invoicing.Templates;

namespace RestaurantPOS.Infrastructure.Services.Gst;

public sealed class BillFinalizationService(
    BranchDbContext dbContext,
    ITenantContext tenantContext,
    IInvoiceTemplateService invoiceTemplateService) : IBillFinalizationService
{
    public async Task<FinalizeBillResponse> FinalizeAsync(FinalizeBillRequest request, CancellationToken cancellationToken = default)
    {
        if (tenantContext.OrganizationId is null || tenantContext.BranchId is null)
        {
            throw new InvalidOperationException("Tenant context is required.");
        }

        var settings = await dbContext.BranchGstSettings
            .AsNoTracking()
            .FirstOrDefaultAsync(
                entry => entry.OrganizationId == tenantContext.OrganizationId
                    && entry.BranchId == tenantContext.BranchId,
                cancellationToken)
            .ConfigureAwait(false)
            ?? throw new InvalidOperationException("Branch GST settings are not configured.");

        var lines = request.Lines.Select(GstMapping.ToLine).ToList();
        var snapshot = IndianGstCalculator.Calculate(new GstBillCalculationRequest
        {
            Lines = lines,
            InvoiceDiscountAmount = request.InvoiceDiscountAmount,
            Business = GstMapping.ToBusinessSettings(settings),
            PlaceOfSupplyStateCode = request.PlaceOfSupplyStateCode,
        });

        var templateDto = request.InvoiceTemplateId.HasValue
            ? await invoiceTemplateService.GetAsync(request.InvoiceTemplateId.Value, cancellationToken).ConfigureAwait(false)
            : await invoiceTemplateService.ResolveForOrderTypeAsync(null, cancellationToken).ConfigureAwait(false);

        var templateDefinition = templateDto is null
            ? InvoiceTemplateDefinition.CreateDefault(InvoiceLayoutKind.Thermal80)
            : InvoiceTemplateSerializer.Deserialize(templateDto.TemplateJson);

        var templateSnapshotJson = InvoiceTemplateSerializer.Serialize(templateDefinition);
        var taxSnapshotJson = GstTaxSnapshotSerializer.Serialize(snapshot);

        var existing = await dbContext.Bills
            .FirstOrDefaultAsync(
                bill => bill.BranchId == tenantContext.BranchId && bill.BillNumber == request.BillNumber,
                cancellationToken)
            .ConfigureAwait(false);

        if (existing is { IsFinalized: true })
        {
            throw new InvalidOperationException($"Bill {request.BillNumber} is already finalized.");
        }

        var bill = existing ?? new Bill
        {
            Id = Guid.NewGuid(),
            OrganizationId = tenantContext.OrganizationId.Value,
            BranchId = tenantContext.BranchId.Value,
            BillNumber = request.BillNumber,
        };

        bill.TokenNumber = string.IsNullOrWhiteSpace(request.TokenNumber) ? null : request.TokenNumber.Trim();
        bill.Subtotal = snapshot.SubtotalBeforeDiscount;
        bill.DiscountTotal = snapshot.DiscountTotal;
        bill.TaxTotal = snapshot.TaxTotal;
        bill.GrandTotal = snapshot.GrandTotal;
        bill.TaxSnapshotJson = taxSnapshotJson;
        bill.InvoiceTemplateId = templateDto?.Id;
        bill.InvoiceTemplateVersion = templateDto?.TemplateVersion;
        bill.InvoiceTemplateSnapshotJson = templateSnapshotJson;
        bill.IsFinalized = true;
        bill.Status = BillStatus.Finalized;
        bill.FinalizedAtUtc = DateTimeOffset.UtcNow;
        bill.CashierUserId = tenantContext.UserId;

        if (existing is null)
        {
            dbContext.Bills.Add(bill);
        }

        dbContext.BillItems.RemoveRange(dbContext.BillItems.Where(item => item.BillId == bill.Id));
        foreach (var line in snapshot.Lines)
        {
            dbContext.BillItems.Add(new BillItem
            {
                OrganizationId = bill.OrganizationId,
                BranchId = bill.BranchId,
                BillId = bill.Id,
                ProductId = line.ProductId,
                Description = line.ProductName,
                Quantity = line.Quantity,
                UnitPrice = line.UnitPrice,
                DiscountAmount = line.DiscountShare,
                TaxAmount = line.LineTaxTotal,
                LineTotal = line.LineTotal,
            });
        }

        if (Enum.TryParse<PaymentMethod>(request.PaymentMethod, true, out var method))
        {
            dbContext.Payments.Add(new Payment
            {
                Id = Guid.NewGuid(),
                OrganizationId = bill.OrganizationId,
                BranchId = bill.BranchId,
                BillId = bill.Id,
                Method = method,
                EntryType = PaymentEntryType.Sale,
                Amount = bill.GrandTotal,
                RecordedAtUtc = DateTimeOffset.UtcNow,
            });
        }

        await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return new FinalizeBillResponse(
            bill.Id,
            bill.BillNumber,
            bill.GrandTotal,
            bill.TaxTotal,
            snapshot.DocumentType.ToString(),
            taxSnapshotJson,
            bill.InvoiceTemplateId,
            bill.InvoiceTemplateVersion,
            templateSnapshotJson);
    }
}