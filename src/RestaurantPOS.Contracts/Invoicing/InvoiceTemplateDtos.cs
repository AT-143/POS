namespace RestaurantPOS.Contracts.Invoicing;

public sealed record InvoiceTemplateSummaryDto(
    Guid Id,
    string Name,
    int TemplateVersion,
    int PaperWidthMm,
    bool IsDefault);

public sealed record InvoiceTemplateDto(
    Guid Id,
    string Name,
    int TemplateVersion,
    int PaperWidthMm,
    string TemplateJson,
    bool IsDefault);

public sealed record SaveInvoiceTemplateRequest(
    string Name,
    int PaperWidthMm,
    string TemplateJson,
    bool IsDefault);

public sealed record InvoiceTemplateAssignmentDto(
    Guid Id,
    Guid InvoiceTemplateId,
    string? OrderType,
    bool IsActive);