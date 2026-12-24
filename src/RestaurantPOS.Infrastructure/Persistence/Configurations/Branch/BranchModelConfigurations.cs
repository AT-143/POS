using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RestaurantPOS.Domain.Entities.Audit;
using RestaurantPOS.Domain.Entities.Billing;
using RestaurantPOS.Domain.Entities.Catalog;
using RestaurantPOS.Domain.Entities.Devices;
using RestaurantPOS.Domain.Entities.Kitchen;
using RestaurantPOS.Domain.Entities.Operations;
using RestaurantPOS.Domain.Entities.Printing;
using RestaurantPOS.Domain.Entities.Sync;

namespace RestaurantPOS.Infrastructure.Persistence.Configurations.Branch;

internal sealed class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ConfigureBranchScopedEntity();
        builder.Property(entity => entity.Name).HasMaxLength(200).IsRequired();
        builder.HasIndex(entity => new { entity.BranchId, entity.Name });
    }
}

internal sealed class TaxClassificationConfiguration : IEntityTypeConfiguration<TaxClassification>
{
    public void Configure(EntityTypeBuilder<TaxClassification> builder)
    {
        builder.ConfigureBranchScopedEntity();
        builder.Property(entity => entity.Code).HasMaxLength(50).IsRequired();
        builder.Property(entity => entity.DefaultHsnSac).HasMaxLength(20);
        builder.Property(entity => entity.CgstRate).AsRate();
        builder.Property(entity => entity.SgstRate).AsRate();
        builder.Property(entity => entity.IgstRate).AsRate();
        builder.Property(entity => entity.CessRate).AsRate();
        builder.HasIndex(entity => new { entity.BranchId, entity.Code }).IsUnique();
    }
}

internal sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ConfigureBranchScopedEntity();
        builder.Property(entity => entity.Name).HasMaxLength(200).IsRequired();
        builder.Property(entity => entity.BasePrice).AsMoney();
        builder.Property(entity => entity.DineInBasePrice).AsMoney();
        builder.Property(entity => entity.TakeawayBasePrice).AsMoney();
        builder.Property(entity => entity.UnitCost).AsMoney();
        builder.HasOne(entity => entity.Category).WithMany(entity => entity.Products).HasForeignKey(entity => entity.CategoryId);
        builder.HasOne(entity => entity.TaxClassification).WithMany(entity => entity.Products).HasForeignKey(entity => entity.TaxClassificationId);
        builder.HasIndex(entity => new { entity.BranchId, entity.Sku });
    }
}

internal sealed class ProductVariantConfiguration : IEntityTypeConfiguration<ProductVariant>
{
    public void Configure(EntityTypeBuilder<ProductVariant> builder)
    {
        builder.ConfigureBranchScopedEntity();
        builder.Property(entity => entity.Name).HasMaxLength(200).IsRequired();
        builder.Property(entity => entity.PriceDelta).AsMoney();
        builder.HasOne(entity => entity.Product).WithMany(entity => entity.Variants).HasForeignKey(entity => entity.ProductId);
    }
}

internal sealed class DiningTableConfiguration : IEntityTypeConfiguration<DiningTable>
{
    public void Configure(EntityTypeBuilder<DiningTable> builder)
    {
        builder.ConfigureBranchScopedEntity();
        builder.Property(entity => entity.Name).HasMaxLength(100).IsRequired();
        builder.HasIndex(entity => new { entity.BranchId, entity.Name }).IsUnique();
    }
}

internal sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ConfigureBranchScopedEntity();
        builder.Property(entity => entity.OrderNumber).HasMaxLength(50).IsRequired();
        builder.HasIndex(entity => new { entity.BranchId, entity.OrderNumber }).IsUnique();
        builder.HasOne(entity => entity.DiningTable).WithMany().HasForeignKey(entity => entity.DiningTableId);
    }
}

internal sealed class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.ConfigureBranchScopedEntity();
        builder.Property(entity => entity.ProductName).HasMaxLength(200).IsRequired();
        builder.Property(entity => entity.Quantity).AsMoney();
        builder.Property(entity => entity.UnitPrice).AsMoney();
        builder.Property(entity => entity.LineTotal).AsMoney();
        builder.HasOne(entity => entity.Order).WithMany(entity => entity.Items).HasForeignKey(entity => entity.OrderId);
    }
}

internal sealed class BillConfiguration : IEntityTypeConfiguration<Bill>
{
    public void Configure(EntityTypeBuilder<Bill> builder)
    {
        builder.ConfigureBranchScopedEntity();
        builder.Property(entity => entity.BillNumber).HasMaxLength(50).IsRequired();
        builder.Property(entity => entity.TokenNumber).HasMaxLength(20);
        builder.Property(entity => entity.Subtotal).AsMoney();
        builder.Property(entity => entity.DiscountTotal).AsMoney();
        builder.Property(entity => entity.TaxTotal).AsMoney();
        builder.Property(entity => entity.GrandTotal).AsMoney();
        builder.Property(entity => entity.RefundTotal).AsMoney();
        builder.HasIndex(entity => new { entity.BranchId, entity.BillNumber }).IsUnique();
    }
}

internal sealed class BranchReportingSettingsConfiguration : IEntityTypeConfiguration<BranchReportingSettings>
{
    public void Configure(EntityTypeBuilder<BranchReportingSettings> builder)
    {
        builder.ConfigureBranchScopedEntity();
        builder.Property(entity => entity.TimeZoneId).HasMaxLength(100).IsRequired();
        builder.HasIndex(entity => entity.BranchId).IsUnique();
    }
}

internal sealed class ExpenseConfiguration : IEntityTypeConfiguration<Expense>
{
    public void Configure(EntityTypeBuilder<Expense> builder)
    {
        builder.ConfigureBranchScopedEntity();
        builder.Property(entity => entity.Category).HasMaxLength(100).IsRequired();
        builder.Property(entity => entity.Description).HasMaxLength(500).IsRequired();
        builder.Property(entity => entity.Amount).AsMoney();
    }
}

internal sealed class BillItemConfiguration : IEntityTypeConfiguration<BillItem>
{
    public void Configure(EntityTypeBuilder<BillItem> builder)
    {
        builder.ConfigureBranchScopedEntity();
        builder.Property(entity => entity.Description).HasMaxLength(300).IsRequired();
        builder.Property(entity => entity.Quantity).AsMoney();
        builder.Property(entity => entity.UnitPrice).AsMoney();
        builder.Property(entity => entity.DiscountAmount).AsMoney();
        builder.Property(entity => entity.TaxAmount).AsMoney();
        builder.Property(entity => entity.LineTotal).AsMoney();
        builder.HasOne(entity => entity.Bill).WithMany(entity => entity.Items).HasForeignKey(entity => entity.BillId);
    }
}

internal sealed class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.ConfigureBranchScopedEntity();
        builder.Property(entity => entity.Amount).AsMoney();
        builder.HasOne(entity => entity.Bill).WithMany(entity => entity.Payments).HasForeignKey(entity => entity.BillId);
    }
}

internal sealed class KotTicketConfiguration : IEntityTypeConfiguration<KotTicket>
{
    public void Configure(EntityTypeBuilder<KotTicket> builder)
    {
        builder.ConfigureBranchScopedEntity();
        builder.Property(entity => entity.TicketNumber).HasMaxLength(50).IsRequired();
        builder.HasIndex(entity => new { entity.BranchId, entity.TicketNumber }).IsUnique();
    }
}

internal sealed class KotTicketItemConfiguration : IEntityTypeConfiguration<KotTicketItem>
{
    public void Configure(EntityTypeBuilder<KotTicketItem> builder)
    {
        builder.ConfigureBranchScopedEntity();
        builder.Property(entity => entity.ItemName).HasMaxLength(200).IsRequired();
        builder.Property(entity => entity.Quantity).AsMoney();
        builder.HasOne(entity => entity.KotTicket).WithMany(entity => entity.Items).HasForeignKey(entity => entity.KotTicketId);
    }
}

internal sealed class PrinterConfiguration : IEntityTypeConfiguration<Printer>
{
    public void Configure(EntityTypeBuilder<Printer> builder)
    {
        builder.ConfigureBranchScopedEntity();
        builder.Property(entity => entity.Name).HasMaxLength(100).IsRequired();
        builder.Property(entity => entity.Address).HasMaxLength(300).IsRequired();
    }
}

internal sealed class PrintJobConfiguration : IEntityTypeConfiguration<PrintJob>
{
    public void Configure(EntityTypeBuilder<PrintJob> builder)
    {
        builder.ConfigureBranchScopedEntity();
        builder.Property(entity => entity.IdempotencyKey).HasMaxLength(120).IsRequired();
        builder.HasIndex(entity => new { entity.BranchId, entity.IdempotencyKey }).IsUnique();
        builder.HasIndex(entity => new { entity.BranchId, entity.Status, entity.CreatedAtUtc });
        builder.HasOne(entity => entity.Printer).WithMany().HasForeignKey(entity => entity.PrinterId);
    }
}

internal sealed class KitchenStationConfiguration : IEntityTypeConfiguration<KitchenStation>
{
    public void Configure(EntityTypeBuilder<KitchenStation> builder)
    {
        builder.ConfigureBranchScopedEntity();
        builder.Property(entity => entity.Name).HasMaxLength(100).IsRequired();
        builder.Property(entity => entity.Code).HasMaxLength(30).IsRequired();
        builder.HasIndex(entity => new { entity.BranchId, entity.Code }).IsUnique();
    }
}

internal sealed class InvoiceTemplateConfiguration : IEntityTypeConfiguration<InvoiceTemplate>
{
    public void Configure(EntityTypeBuilder<InvoiceTemplate> builder)
    {
        builder.ConfigureBranchScopedEntity();
        builder.Property(entity => entity.Name).HasMaxLength(200).IsRequired();
        builder.HasIndex(entity => new { entity.BranchId, entity.Name, entity.TemplateVersion }).IsUnique();
    }
}

internal sealed class BranchGstSettingsConfiguration : IEntityTypeConfiguration<BranchGstSettings>
{
    public void Configure(EntityTypeBuilder<BranchGstSettings> builder)
    {
        builder.ConfigureBranchScopedEntity();
        builder.Property(entity => entity.Gstin).HasMaxLength(15);
        builder.Property(entity => entity.BranchStateCode).HasMaxLength(2).IsRequired();
        builder.Property(entity => entity.LegalBusinessName).HasMaxLength(300).IsRequired();
        builder.HasIndex(entity => entity.BranchId).IsUnique();
    }
}

internal sealed class InvoiceTemplateAssignmentConfiguration : IEntityTypeConfiguration<InvoiceTemplateAssignment>
{
    public void Configure(EntityTypeBuilder<InvoiceTemplateAssignment> builder)
    {
        builder.ConfigureBranchScopedEntity();
        builder.HasOne(entity => entity.InvoiceTemplate).WithMany().HasForeignKey(entity => entity.InvoiceTemplateId);
        builder.HasIndex(entity => new { entity.BranchId, entity.OrderType, entity.IsActive });
    }
}

internal sealed class BranchDeviceConfiguration : IEntityTypeConfiguration<Device>
{
    public void Configure(EntityTypeBuilder<Device> builder)
    {
        builder.ConfigureBranchScopedEntity();
        builder.Property(entity => entity.Name).HasMaxLength(200).IsRequired();
        builder.Property(entity => entity.DeviceKey).HasMaxLength(100).IsRequired();
        builder.Property(entity => entity.Platform).HasMaxLength(50).IsRequired();
        builder.HasIndex(entity => new { entity.BranchId, entity.DeviceKey }).IsUnique();
    }
}

internal sealed class TerminalConfiguration : IEntityTypeConfiguration<Terminal>
{
    public void Configure(EntityTypeBuilder<Terminal> builder)
    {
        builder.ConfigureBranchScopedEntity();
        builder.Property(entity => entity.Name).HasMaxLength(100).IsRequired();
        builder.Property(entity => entity.TerminalNumber).HasMaxLength(50).IsRequired();
        builder.HasIndex(entity => new { entity.BranchId, entity.TerminalNumber }).IsUnique();
        builder.HasOne(entity => entity.Device).WithMany(entity => entity.Terminals).HasForeignKey(entity => entity.DeviceId);
    }
}

internal sealed class SyncOutboxConfiguration : IEntityTypeConfiguration<SyncOutboxMessage>
{
    public void Configure(EntityTypeBuilder<SyncOutboxMessage> builder)
    {
        builder.ConfigureBranchScopedEntity();
        builder.Property(entity => entity.AggregateType).HasMaxLength(100).IsRequired();
        builder.Property(entity => entity.EventType).HasMaxLength(100).IsRequired();
        builder.Property(entity => entity.IdempotencyKey).HasMaxLength(100).IsRequired();
        builder.HasIndex(entity => new { entity.BranchId, entity.IdempotencyKey }).IsUnique();
        builder.HasIndex(entity => new { entity.BranchId, entity.ProcessedAtUtc });
    }
}

internal sealed class SyncInboxConfiguration : IEntityTypeConfiguration<SyncInboxMessage>
{
    public void Configure(EntityTypeBuilder<SyncInboxMessage> builder)
    {
        builder.ConfigureBranchScopedEntity();
        builder.Property(entity => entity.MessageId).HasMaxLength(100).IsRequired();
        builder.Property(entity => entity.Source).HasMaxLength(100).IsRequired();
        builder.HasIndex(entity => new { entity.BranchId, entity.MessageId }).IsUnique();
    }
}

internal sealed class BranchAuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.ConfigureTenantEntity();
        builder.Property(entity => entity.Action).HasMaxLength(100).IsRequired();
        builder.Property(entity => entity.EntityType).HasMaxLength(100).IsRequired();
        builder.HasIndex(entity => new { entity.OrganizationId, entity.BranchId, entity.CreatedAtUtc });
    }
}

internal sealed class TableOpenOrderConfiguration : IEntityTypeConfiguration<TableOpenOrder>
{
    public void Configure(EntityTypeBuilder<TableOpenOrder> builder)
    {
        builder.ConfigureBranchScopedEntity();
        builder.Property(entity => entity.PayloadJson).IsRequired();
        builder.HasIndex(entity => new { entity.BranchId, entity.TableNumber }).IsUnique();
    }
}