using FmcgDms.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FmcgDms.Infrastructure.Persistence;

public sealed partial class DmsDbContext(DbContextOptions<DmsDbContext> options) : DbContext(options)
{
    public DbSet<Distributor> Distributors => Set<Distributor>();
    public DbSet<Outlet> Outlets => Set<Outlet>();
    public DbSet<SalesOrder> SalesOrders => Set<SalesOrder>();
    public DbSet<SalesOrderLine> SalesOrderLines => Set<SalesOrderLine>();
    public DbSet<SalesRoute> SalesRoutes => Set<SalesRoute>();
    public DbSet<SalesRouteOutlet> SalesRouteOutlets => Set<SalesRouteOutlet>();
    public DbSet<Visit> Visits => Set<Visit>();
    public DbSet<InventoryBalance> InventoryBalances => Set<InventoryBalance>();
    public DbSet<UserDataScope> UserDataScopes => Set<UserDataScope>();
    public DbSet<AuditEntry> AuditEntries => Set<AuditEntry>();
    public DbSet<SellTransaction> SellTransactions => Set<SellTransaction>();
    public DbSet<SalesTarget> SalesTargets => Set<SalesTarget>();
    public DbSet<CreditLimit> CreditLimits => Set<CreditLimit>();
    public DbSet<ReturnRequest> ReturnRequests => Set<ReturnRequest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("dms");

        modelBuilder.Entity<Distributor>(b =>
        {
            b.ToTable("distributors");
            b.HasKey(x => x.Id);
            b.Property(x => x.Code).HasMaxLength(64).IsRequired();
            b.Property(x => x.Name).HasMaxLength(256).IsRequired();
            b.Property(x => x.TaxCode).HasMaxLength(64);
            b.Property(x => x.Phone).HasMaxLength(32);
            b.Property(x => x.Email).HasMaxLength(256);
            b.Property(x => x.Address).HasMaxLength(512);
            b.Property(x => x.RegionCode).HasMaxLength(32);
            b.HasIndex(x => new { x.TenantId, x.Code }).IsUnique();
            b.HasQueryFilter(x => !x.IsDeleted);
        });

        modelBuilder.Entity<Outlet>(b =>
        {
            b.ToTable("outlets");
            b.HasKey(x => x.Id);
            b.Property(x => x.Code).HasMaxLength(64).IsRequired();
            b.Property(x => x.Name).HasMaxLength(256).IsRequired();
            b.Property(x => x.Phone).HasMaxLength(32);
            b.Property(x => x.Address).HasMaxLength(512);
            b.Property(x => x.RegionCode).HasMaxLength(32);
            b.Property(x => x.AreaCode).HasMaxLength(32);
            b.HasIndex(x => new { x.TenantId, x.Code }).IsUnique();
            b.HasIndex(x => new { x.TenantId, x.DistributorId });
            b.HasQueryFilter(x => !x.IsDeleted);
        });

        modelBuilder.Entity<SalesOrder>(b =>
        {
            b.ToTable("sales_orders");
            b.HasKey(x => x.Id);
            b.Property(x => x.OrderNumber).HasMaxLength(64).IsRequired();
            b.Property(x => x.Currency).HasMaxLength(8);
            b.Property(x => x.TotalAmount).HasPrecision(18, 2);
            b.Property(x => x.Notes).HasMaxLength(1024);
            b.HasIndex(x => new { x.TenantId, x.OrderNumber }).IsUnique();
            b.HasMany(x => x.Lines).WithOne().HasForeignKey(x => x.SalesOrderId).OnDelete(DeleteBehavior.Cascade);
            b.Navigation(x => x.Lines).HasField("_lines").UsePropertyAccessMode(PropertyAccessMode.Field);
        });

        modelBuilder.Entity<SalesOrderLine>(b =>
        {
            b.ToTable("sales_order_lines");
            b.HasKey(x => x.Id);
            b.Property(x => x.Sku).HasMaxLength(64).IsRequired();
            b.Property(x => x.ProductName).HasMaxLength(256).IsRequired();
            b.Property(x => x.Quantity).HasPrecision(18, 4);
            b.Property(x => x.UnitPrice).HasPrecision(18, 2);
            b.Property(x => x.LineAmount).HasPrecision(18, 2);
        });

        modelBuilder.Entity<SalesRoute>(b =>
        {
            b.ToTable("sales_routes");
            b.HasKey(x => x.Id);
            b.Property(x => x.Code).HasMaxLength(64).IsRequired();
            b.Property(x => x.Name).HasMaxLength(256).IsRequired();
            b.Property(x => x.RegionCode).HasMaxLength(32);
            b.HasIndex(x => new { x.TenantId, x.Code }).IsUnique();
            b.HasMany(x => x.Outlets).WithOne().HasForeignKey(x => x.SalesRouteId).OnDelete(DeleteBehavior.Cascade);
            b.Navigation(x => x.Outlets).HasField("_outlets").UsePropertyAccessMode(PropertyAccessMode.Field);
            b.HasQueryFilter(x => !x.IsDeleted);
        });

        modelBuilder.Entity<SalesRouteOutlet>(b =>
        {
            b.ToTable("sales_route_outlets");
            b.HasKey(x => x.Id);
            b.HasIndex(x => new { x.SalesRouteId, x.OutletId }).IsUnique();
        });

        modelBuilder.Entity<Visit>(b =>
        {
            b.ToTable("visits");
            b.HasKey(x => x.Id);
            b.Property(x => x.Notes).HasMaxLength(1024);
            b.HasIndex(x => new { x.TenantId, x.PlannedAtUtc });
            b.HasIndex(x => new { x.TenantId, x.SalesRepUserId, x.PlannedAtUtc });
        });

        modelBuilder.Entity<InventoryBalance>(b =>
        {
            b.ToTable("inventory_balances");
            b.HasKey(x => x.Id);
            b.Property(x => x.Sku).HasMaxLength(64).IsRequired();
            b.Property(x => x.ProductName).HasMaxLength(256).IsRequired();
            b.Property(x => x.Uom).HasMaxLength(16);
            b.Property(x => x.OnHandQty).HasPrecision(18, 4);
            b.Property(x => x.ReservedQty).HasPrecision(18, 4);
            b.HasIndex(x => new { x.TenantId, x.DistributorId, x.Sku }).IsUnique();
        });

        modelBuilder.Entity<UserDataScope>(b =>
        {
            b.ToTable("user_data_scopes");
            b.HasKey(x => x.Id);
            b.Property(x => x.ScopeKey).HasMaxLength(64);
            b.HasIndex(x => new { x.TenantId, x.UserId, x.IsActive });
        });


        modelBuilder.Entity<SellTransaction>(b =>
        {
            b.ToTable("sell_transactions");
            b.HasKey(x => x.Id);
            b.Property(x => x.DocumentNo).HasMaxLength(64).IsRequired();
            b.Property(x => x.Sku).HasMaxLength(64).IsRequired();
            b.Property(x => x.ProductName).HasMaxLength(256).IsRequired();
            b.Property(x => x.Quantity).HasPrecision(18, 4);
            b.Property(x => x.UnitPrice).HasPrecision(18, 2);
            b.Property(x => x.Uom).HasMaxLength(16);
            b.Property(x => x.Source).HasMaxLength(64);
            b.Property(x => x.ExternalRef).HasMaxLength(128);
            b.HasIndex(x => new { x.TenantId, x.Direction, x.DocumentDateUtc });
            b.HasIndex(x => new { x.TenantId, x.ExternalRef });
        });

        modelBuilder.Entity<SalesTarget>(b =>
        {
            b.ToTable("sales_targets");
            b.HasKey(x => x.Id);
            b.Property(x => x.Period).HasMaxLength(32).IsRequired();
            b.Property(x => x.Metric).HasMaxLength(32);
            b.Property(x => x.TargetValue).HasPrecision(18, 2);
            b.Property(x => x.ActualValue).HasPrecision(18, 2);
            b.Property(x => x.SkuOrCategory).HasMaxLength(128);
            b.HasIndex(x => new { x.TenantId, x.Period, x.DistributorId, x.SalesRepUserId });
        });

        modelBuilder.Entity<CreditLimit>(b =>
        {
            b.ToTable("credit_limits");
            b.HasKey(x => x.Id);
            b.Property(x => x.LimitAmount).HasPrecision(18, 2);
            b.Property(x => x.OutstandingAmount).HasPrecision(18, 2);
            b.Property(x => x.Currency).HasMaxLength(8);
            b.HasIndex(x => new { x.TenantId, x.DistributorId }).IsUnique();
        });

        modelBuilder.Entity<ReturnRequest>(b =>
        {
            b.ToTable("return_requests");
            b.HasKey(x => x.Id);
            b.Property(x => x.ReturnNumber).HasMaxLength(64).IsRequired();
            b.Property(x => x.Reason).HasMaxLength(512).IsRequired();
            b.Property(x => x.Sku).HasMaxLength(64).IsRequired();
            b.Property(x => x.Quantity).HasPrecision(18, 4);
            b.Property(x => x.Notes).HasMaxLength(1024);
            b.HasIndex(x => new { x.TenantId, x.ReturnNumber }).IsUnique();
        });

        ConfigureOmsTws(modelBuilder);

        modelBuilder.Entity<AuditEntry>(b =>
        {
            b.ToTable("audit_entries");
            b.HasKey(x => x.Id);
            b.Property(x => x.Action).HasMaxLength(128).IsRequired();
            b.Property(x => x.ResourceType).HasMaxLength(128).IsRequired();
            b.Property(x => x.ResourceId).HasMaxLength(64);
            b.Property(x => x.IpAddress).HasMaxLength(64);
            b.HasIndex(x => new { x.TenantId, x.CreatedAtUtc });
        });
    }
}
