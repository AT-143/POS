using RestaurantPOS.Contracts.Invoicing;

namespace RestaurantPOS.Application.Abstractions;

public interface IInvoiceTemplateService
{
    Task<IReadOnlyList<InvoiceTemplateSummaryDto>> ListAsync(CancellationToken cancellationToken = default);

    Task<InvoiceTemplateDto?> GetAsync(Guid templateId, CancellationToken cancellationToken = default);

    Task<InvoiceTemplateDto> SaveAsync(SaveInvoiceTemplateRequest request, CancellationToken cancellationToken = default);

    Task<InvoiceTemplateDto?> ResolveForOrderTypeAsync(string? orderType, CancellationToken cancellationToken = default);
}