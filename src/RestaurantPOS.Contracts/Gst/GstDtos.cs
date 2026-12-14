namespace RestaurantPOS.Contracts.Gst;

public sealed record TaxClassificationDto(
    Guid Id,
    string Code,
    string Name,
    string SupplyCategory,
    string? DefaultHsnSac,
    decimal CgstRate,
    decimal SgstRate,
    decimal IgstRate,
    decimal CessRate,
    bool IsInclusive,
    bool IsLegalClassificationLocked);

public sealed record UpdateTaxClassificationRequest(
    string Name,
    string? DefaultHsnSac,
    decimal CgstRate,
    decimal SgstRate,
    decimal IgstRate,
    decimal CessRate,
    bool IsInclusive);

public sealed record BranchGstSettingsDto(
    Guid Id,
    string RegistrationStatus,
    string? Gstin,
    string TaxRegime,
    string BranchStateCode,
    bool DiscountAllocatesBeforeTax,
    string DefaultDocumentType,
    string LegalBusinessName,
    string? TradeName,
    string? RegisteredAddress);

public sealed record UpsertBranchGstSettingsRequest(
    string RegistrationStatus,
    string? Gstin,
    string TaxRegime,
    string BranchStateCode,
    bool DiscountAllocatesBeforeTax,
    string DefaultDocumentType,
    string LegalBusinessName,
    string? TradeName,
    string? RegisteredAddress);

public sealed record GstBillLineRequestDto(
    Guid? LineId,
    Guid ProductId,
    string ProductName,
    decimal Quantity,
    decimal UnitPrice,
    Guid TaxClassificationId,
    string ClassificationCode,
    string SupplyCategory,
    string? HsnSac,
    decimal CgstRate,
    decimal SgstRate,
    decimal IgstRate,
    decimal CessRate,
    bool IsInclusive);

public sealed record FinalizeBillRequest(
    string BillNumber,
    string? TokenNumber,
    string? CustomerName,
    string? CustomerPhone,
    decimal InvoiceDiscountAmount,
    string PlaceOfSupplyStateCode,
    string PaymentMethod,
    Guid? InvoiceTemplateId,
    IReadOnlyList<GstBillLineRequestDto> Lines);

public sealed record FinalizeBillResponse(
    Guid BillId,
    string BillNumber,
    decimal GrandTotal,
    decimal TaxTotal,
    string DocumentType,
    string TaxSnapshotJson,
    Guid? InvoiceTemplateId,
    int? InvoiceTemplateVersion,
    string InvoiceTemplateSnapshotJson);