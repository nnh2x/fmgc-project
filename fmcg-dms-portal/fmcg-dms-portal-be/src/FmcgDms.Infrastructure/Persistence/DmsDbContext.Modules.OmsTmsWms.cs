using FmcgDms.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FmcgDms.Infrastructure.Persistence;

public partial class DmsDbContext
{
    // ── OMS ──
    public DbSet<Order> OmsOrders => Set<Order>();
    public DbSet<OrderLine> OmsOrderLines => Set<OrderLine>();
    public DbSet<OrderStatusHistory> OmsOrderStatusHistories => Set<OrderStatusHistory>();
    public DbSet<FulfillmentOrder> OmsFulfillments => Set<FulfillmentOrder>();
    public DbSet<Shipment> OmsShipments => Set<Shipment>();
    public DbSet<OmsReturn> OmsReturns => Set<OmsReturn>();
    public DbSet<OrderExceptionCase> OmsExceptions => Set<OrderExceptionCase>();
    public DbSet<WarehouseRef> OmsWarehouses => Set<WarehouseRef>();
    public DbSet<InventoryReservation> OmsReservations => Set<InventoryReservation>();

    // ── TWS ──
    public DbSet<Campaign> TwsCampaigns => Set<Campaign>();
    public DbSet<Promotion> TwsPromotions => Set<Promotion>();
    public DbSet<TradeBudget> TwsBudgets => Set<TradeBudget>();
    public DbSet<PosmItem> TwsPosmItems => Set<PosmItem>();
    public DbSet<Planogram> TwsPlanograms => Set<Planogram>();
    public DbSet<RetailExecutionTask> TwsExecutionTasks => Set<RetailExecutionTask>();
    public DbSet<TradeClaim> TwsClaims => Set<TradeClaim>();
    public DbSet<WhSite> TwsWarehouses => Set<WhSite>();
    public DbSet<WhLocation> TwsLocations => Set<WhLocation>();
    public DbSet<WhStock> TwsStocks => Set<WhStock>();
    public DbSet<GoodsReceipt> TwsGoodsReceipts => Set<GoodsReceipt>();
    public DbSet<StockTransfer> TwsTransfers => Set<StockTransfer>();

    // Platform / advanced
    public DbSet<FeatureFlag> FeatureFlags => Set<FeatureFlag>();
    public DbSet<AppNotification> AppNotifications => Set<AppNotification>();
    public DbSet<CycleCount> CycleCounts => Set<CycleCount>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();
    public DbSet<WarehouseLink> WarehouseLinks => Set<WarehouseLink>();

    private void ConfigureOmsTws(ModelBuilder b)
    {
        // OMS schema
        b.Entity<Order>(e =>
        {
            e.ToTable("orders", "oms");
            e.HasKey(x => x.Id);
            e.Property(x => x.OrderNumber).HasMaxLength(64).IsRequired();
            e.Property(x => x.Channel).HasMaxLength(32);
            e.Property(x => x.ExternalOrderId).HasMaxLength(128);
            e.Property(x => x.IdempotencyKey).HasMaxLength(128);
            e.Property(x => x.CustomerName).HasMaxLength(256).IsRequired();
            e.Property(x => x.ShippingAddress).HasMaxLength(512);
            e.Property(x => x.Currency).HasMaxLength(8);
            e.Property(x => x.Subtotal).HasPrecision(18, 2);
            e.Property(x => x.Discount).HasPrecision(18, 2);
            e.Property(x => x.Tax).HasPrecision(18, 2);
            e.Property(x => x.ShippingFee).HasPrecision(18, 2);
            e.Property(x => x.Total).HasPrecision(18, 2);
            e.HasIndex(x => new { x.TenantId, x.OrderNumber }).IsUnique();
            e.HasIndex(x => new { x.TenantId, x.IdempotencyKey });
            e.HasMany(x => x.Lines).WithOne().HasForeignKey(x => x.OrderId).OnDelete(DeleteBehavior.Cascade);
            e.HasMany(x => x.History).WithOne().HasForeignKey(x => x.OrderId).OnDelete(DeleteBehavior.Cascade);
            e.Navigation(x => x.Lines).HasField("_lines").UsePropertyAccessMode(PropertyAccessMode.Field);
            e.Navigation(x => x.History).HasField("_history").UsePropertyAccessMode(PropertyAccessMode.Field);
        });
        b.Entity<OrderLine>(e =>
        {
            e.ToTable("order_lines", "oms");
            e.HasKey(x => x.Id);
            e.Property(x => x.Sku).HasMaxLength(64).IsRequired();
            e.Property(x => x.ProductName).HasMaxLength(256).IsRequired();
            e.Property(x => x.Quantity).HasPrecision(18, 4);
            e.Property(x => x.UnitPrice).HasPrecision(18, 2);
            e.Property(x => x.LineAmount).HasPrecision(18, 2);
            e.Property(x => x.AllocatedQty).HasPrecision(18, 4);
        });
        b.Entity<OrderStatusHistory>(e =>
        {
            e.ToTable("order_status_history", "oms");
            e.HasKey(x => x.Id);
            e.Property(x => x.Note).HasMaxLength(512);
        });
        b.Entity<FulfillmentOrder>(e =>
        {
            e.ToTable("fulfillments", "oms");
            e.HasKey(x => x.Id);
            e.Property(x => x.FulfillmentNumber).HasMaxLength(64).IsRequired();
            e.HasIndex(x => new { x.TenantId, x.FulfillmentNumber }).IsUnique();
        });
        b.Entity<Shipment>(e =>
        {
            e.ToTable("shipments", "oms");
            e.HasKey(x => x.Id);
            e.Property(x => x.ShipmentNumber).HasMaxLength(64).IsRequired();
            e.Property(x => x.Carrier).HasMaxLength(64).IsRequired();
            e.Property(x => x.TrackingNumber).HasMaxLength(128);
            e.Property(x => x.PodNote).HasMaxLength(512);
            e.HasIndex(x => new { x.TenantId, x.ShipmentNumber }).IsUnique();
        });
        b.Entity<OmsReturn>(e =>
        {
            e.ToTable("returns", "oms");
            e.HasKey(x => x.Id);
            e.Property(x => x.ReturnNumber).HasMaxLength(64).IsRequired();
            e.Property(x => x.Reason).HasMaxLength(512);
            e.Property(x => x.Sku).HasMaxLength(64);
            e.Property(x => x.Quantity).HasPrecision(18, 4);
            e.Property(x => x.RefundAmount).HasPrecision(18, 2);
            e.HasIndex(x => new { x.TenantId, x.ReturnNumber }).IsUnique();
        });
        b.Entity<OrderExceptionCase>(e =>
        {
            e.ToTable("order_exceptions", "oms");
            e.HasKey(x => x.Id);
            e.Property(x => x.Type).HasMaxLength(64).IsRequired();
            e.Property(x => x.Title).HasMaxLength(256).IsRequired();
            e.Property(x => x.Description).HasMaxLength(1024);
        });
        b.Entity<WarehouseRef>(e =>
        {
            e.ToTable("warehouses", "oms");
            e.HasKey(x => x.Id);
            e.Property(x => x.Code).HasMaxLength(32).IsRequired();
            e.Property(x => x.Name).HasMaxLength(256).IsRequired();
            e.Property(x => x.Address).HasMaxLength(512);
            e.HasIndex(x => new { x.TenantId, x.Code }).IsUnique();
        });
        b.Entity<InventoryReservation>(e =>
        {
            e.ToTable("inventory_reservations", "oms");
            e.HasKey(x => x.Id);
            e.Property(x => x.Sku).HasMaxLength(64).IsRequired();
            e.Property(x => x.Quantity).HasPrecision(18, 4);
        });

        // TWS schema
        b.Entity<Campaign>(e =>
        {
            e.ToTable("campaigns", "tws");
            e.HasKey(x => x.Id);
            e.Property(x => x.Code).HasMaxLength(64);
            e.Property(x => x.Name).HasMaxLength(256);
            e.Property(x => x.Budget).HasPrecision(18, 2);
            e.Property(x => x.Spent).HasPrecision(18, 2);
            e.HasIndex(x => new { x.TenantId, x.Code }).IsUnique();
        });
        b.Entity<Promotion>(e =>
        {
            e.ToTable("promotions", "tws");
            e.HasKey(x => x.Id);
            e.Property(x => x.Code).HasMaxLength(64);
            e.Property(x => x.Name).HasMaxLength(256);
            e.Property(x => x.Mechanism).HasMaxLength(32);
            e.Property(x => x.Value).HasPrecision(18, 2);
            e.HasIndex(x => new { x.TenantId, x.Code }).IsUnique();
        });
        b.Entity<TradeBudget>(e =>
        {
            e.ToTable("budgets", "tws");
            e.HasKey(x => x.Id);
            e.Property(x => x.Period).HasMaxLength(32);
            e.Property(x => x.Category).HasMaxLength(64);
            e.Property(x => x.ApprovedBudget).HasPrecision(18, 2);
            e.Property(x => x.Committed).HasPrecision(18, 2);
            e.Property(x => x.Actual).HasPrecision(18, 2);
            e.HasIndex(x => new { x.TenantId, x.Period, x.Category }).IsUnique();
            e.Ignore(x => x.Available);
        });
        b.Entity<PosmItem>(e =>
        {
            e.ToTable("posm_items", "tws");
            e.HasKey(x => x.Id);
            e.Property(x => x.Code).HasMaxLength(64);
            e.Property(x => x.Name).HasMaxLength(256);
            e.Property(x => x.UnitCost).HasPrecision(18, 2);
            e.HasIndex(x => new { x.TenantId, x.Code }).IsUnique();
        });
        b.Entity<Planogram>(e =>
        {
            e.ToTable("planograms", "tws");
            e.HasKey(x => x.Id);
            e.Property(x => x.Code).HasMaxLength(64);
            e.Property(x => x.Name).HasMaxLength(256);
            e.HasIndex(x => new { x.TenantId, x.Code }).IsUnique();
        });
        b.Entity<RetailExecutionTask>(e =>
        {
            e.ToTable("execution_tasks", "tws");
            e.HasKey(x => x.Id);
            e.Property(x => x.Title).HasMaxLength(256);
            e.Property(x => x.Notes).HasMaxLength(1024);
        });
        b.Entity<TradeClaim>(e =>
        {
            e.ToTable("claims", "tws");
            e.HasKey(x => x.Id);
            e.Property(x => x.ClaimNumber).HasMaxLength(64);
            e.Property(x => x.CostType).HasMaxLength(64);
            e.Property(x => x.Amount).HasPrecision(18, 2);
            e.HasIndex(x => new { x.TenantId, x.ClaimNumber }).IsUnique();
        });
        b.Entity<WhSite>(e =>
        {
            e.ToTable("warehouses", "tws");
            e.HasKey(x => x.Id);
            e.Property(x => x.Code).HasMaxLength(32);
            e.Property(x => x.Name).HasMaxLength(256);
            e.HasIndex(x => new { x.TenantId, x.Code }).IsUnique();
        });
        b.Entity<WhLocation>(e =>
        {
            e.ToTable("locations", "tws");
            e.HasKey(x => x.Id);
            e.Property(x => x.Code).HasMaxLength(64);
            e.Property(x => x.Type).HasMaxLength(32);
            e.HasIndex(x => new { x.TenantId, x.WarehouseId, x.Code }).IsUnique();
        });
        b.Entity<WhStock>(e =>
        {
            e.ToTable("stocks", "tws");
            e.HasKey(x => x.Id);
            e.Property(x => x.Sku).HasMaxLength(64);
            e.Property(x => x.ProductName).HasMaxLength(256);
            e.Property(x => x.OnHand).HasPrecision(18, 4);
            e.Property(x => x.Reserved).HasPrecision(18, 4);
            e.Property(x => x.Lot).HasMaxLength(64);
            e.Ignore(x => x.Available);
        });
        b.Entity<GoodsReceipt>(e =>
        {
            e.ToTable("goods_receipts", "tws");
            e.HasKey(x => x.Id);
            e.Property(x => x.DocumentNo).HasMaxLength(64);
            e.Property(x => x.Sku).HasMaxLength(64);
            e.Property(x => x.Quantity).HasPrecision(18, 4);
            e.HasIndex(x => new { x.TenantId, x.DocumentNo }).IsUnique();
        });
        b.Entity<StockTransfer>(e =>
        {
            e.ToTable("stock_transfers", "tws");
            e.HasKey(x => x.Id);
            e.Property(x => x.DocumentNo).HasMaxLength(64);
            e.Property(x => x.Sku).HasMaxLength(64);
            e.Property(x => x.Quantity).HasPrecision(18, 4);
            e.HasIndex(x => new { x.TenantId, x.DocumentNo }).IsUnique();
        });

        b.Entity<FeatureFlag>(e =>
        {
            e.ToTable("feature_flags", "platform");
            e.HasKey(x => x.Id);
            e.Property(x => x.FlagKey).HasMaxLength(64).IsRequired();
            e.HasIndex(x => new { x.TenantId, x.FlagKey }).IsUnique();
        });
        b.Entity<AppNotification>(e =>
        {
            e.ToTable("notifications", "platform");
            e.HasKey(x => x.Id);
            e.Property(x => x.Type).HasMaxLength(32);
            e.Property(x => x.Title).HasMaxLength(256).IsRequired();
            e.Property(x => x.Body).HasMaxLength(1024);
            e.Property(x => x.Link).HasMaxLength(512);
            e.HasIndex(x => new { x.TenantId, x.UserId, x.IsRead });
        });
        b.Entity<CycleCount>(e =>
        {
            e.ToTable("cycle_counts", "tws");
            e.HasKey(x => x.Id);
            e.Property(x => x.DocumentNo).HasMaxLength(64).IsRequired();
            e.Property(x => x.Sku).HasMaxLength(64).IsRequired();
            e.Property(x => x.SystemQty).HasPrecision(18, 4);
            e.Property(x => x.CountedQty).HasPrecision(18, 4);
            e.Property(x => x.Status).HasMaxLength(16);
        });
        b.Entity<StockMovement>(e =>
        {
            e.ToTable("stock_movements", "tws");
            e.HasKey(x => x.Id);
            e.Property(x => x.Sku).HasMaxLength(64).IsRequired();
            e.Property(x => x.MovementType).HasMaxLength(32).IsRequired();
            e.Property(x => x.Quantity).HasPrecision(18, 4);
            e.Property(x => x.Reference).HasMaxLength(128);
            e.Property(x => x.Reason).HasMaxLength(256);
        });
        b.Entity<WarehouseLink>(e =>
        {
            e.ToTable("warehouse_links", "platform");
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.TenantId, x.OmsWarehouseId }).IsUnique();
        });
    }
}