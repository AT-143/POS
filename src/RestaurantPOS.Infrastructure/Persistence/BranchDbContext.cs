using Microsoft.EntityFrameworkCore;
using RestaurantPOS.Domain.Entities.Audit;
using RestaurantPOS.Domain.Entities.Billing;
using RestaurantPOS.Domain.Entities.Catalog;
using RestaurantPOS.Domain.Entities.Devices;
using RestaurantPOS.Domain.Entities.Kitchen;
using RestaurantPOS.Domain.Entities.Operations;
using RestaurantPOS.Domain.Entities.Printing;
using RestaurantPOS.Domain.Entities.Sync;

namespace RestaurantPOS.Infrastructure.Persistence;

public sealed class BranchDbContext(DbContextOptions<BranchDbContext> options)
    : RestaurantPosDbContextBase(options)
{
    public DbSet<Category> Categories => Set<Category>();

    public DbSet<TaxClassification> TaxClassifications => Set<TaxClassification>();

    public DbSet<Product> Products => Set<Product>();

    public DbSet<ProductVariant> ProductVariants => Set<ProductVariant>();

    public DbSet<DiningTable> DiningTables => Set<DiningTable>();

    public DbSet<TableOpenOrder> TableOpenOrders => Set<TableOpenOrder>();

    public DbSet<Order> Orders => Set<Order>();

    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    public DbSet<Bill> Bills => Set<Bill>();

    public DbSet<BillItem> BillItems => Set<BillItem>();

    public DbSet<Payment> Payments => Set<Payment>();

    public DbSet<BranchReportingSettings> BranchReportingSettings => Set<BranchReportingSettings>();

    public DbSet<Expense> Expenses => Set<Expense>();

    public DbSet<KotTicket> KotTickets => Set<KotTicket>();

    public DbSet<KotTicketItem> KotTicketItems => Set<KotTicketItem>();

    public DbSet<Printer> Printers => Set<Printer>();

    public DbSet<PrintJob> PrintJobs => Set<PrintJob>();

    public DbSet<KitchenStation> KitchenStations => Set<KitchenStation>();

    public DbSet<InvoiceTemplate> InvoiceTemplates => Set<InvoiceTemplate>();

    public DbSet<BranchGstSettings> BranchGstSettings => Set<BranchGstSettings>();

    public DbSet<InvoiceTemplateAssignment> InvoiceTemplateAssignments => Set<InvoiceTemplateAssignment>();

    public DbSet<Device> Devices => Set<Device>();

    public DbSet<Terminal> Terminals => Set<Terminal>();

    public DbSet<SyncOutboxMessage> SyncOutbox => Set<SyncOutboxMessage>();

    public DbSet<SyncInboxMessage> SyncInbox => Set<SyncInboxMessage>();

    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(BranchDbContext).Assembly,
            type => type.Namespace == typeof(BranchDbContext).Namespace + ".Configurations.Branch");

        base.OnModelCreating(modelBuilder);
    }
}