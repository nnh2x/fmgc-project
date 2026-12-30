using FmcgDms.Domain.Common;
using FmcgDms.Domain.Exceptions;

namespace FmcgDms.Domain.Entities;

public enum StockDocStatus { Draft = 0, Confirmed = 1, Cancelled = 2 }

public sealed class WhSite : Entity
{
    public Guid TenantId { get; private set; }
    public string Code { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public string? Address { get; private set; }
    public bool IsActive { get; private set; } = true;
    private WhSite() { }
    public static WhSite Create(Guid tenantId, string code, string name, string? address = null, Guid? actorId = null)
    {
        var w = new WhSite { TenantId = tenantId, Code = code.Trim().ToUpperInvariant(), Name = name.Trim(), Address = address?.Trim() };
        w.SetCreated(actorId);
        return w;
    }
}

public sealed class WhLocation : Entity
{
    public Guid TenantId { get; private set; }
    public Guid WarehouseId { get; private set; }
    public string Code { get; private set; } = null!;
    public string Type { get; private set; } = "STORAGE"; // RECEIVING, STORAGE, PICKING, ...
    private WhLocation() { }
    public static WhLocation Create(Guid tenantId, Guid warehouseId, string code, string type = "STORAGE", Guid? actorId = null)
    {
        var l = new WhLocation { TenantId = tenantId, WarehouseId = warehouseId, Code = code.Trim().ToUpperInvariant(), Type = type.Trim().ToUpperInvariant() };
        l.SetCreated(actorId);
        return l;
    }
}

public sealed class WhStock : Entity
{
    public Guid TenantId { get; private set; }
    public Guid WarehouseId { get; private set; }
    public Guid? LocationId { get; private set; }
    public string Sku { get; private set; } = null!;
    public string ProductName { get; private set; } = null!;
    public decimal OnHand { get; private set; }
    public decimal Reserved { get; private set; }
    public decimal Available => OnHand - Reserved;
    public string? Lot { get; private set; }
    private WhStock() { }
    public static WhStock Create(Guid tenantId, Guid warehouseId, string sku, string name, decimal onHand = 0, Guid? locationId = null, string? lot = null, Guid? actorId = null)
    {
        var s = new WhStock
        {
            TenantId = tenantId, WarehouseId = warehouseId, LocationId = locationId,
            Sku = sku.Trim().ToUpperInvariant(), ProductName = name.Trim(), OnHand = onHand, Lot = lot?.Trim()
        };
        s.SetCreated(actorId);
        return s;
    }
    public void Adjust(decimal delta, Guid a)
    {
        if (OnHand + delta < 0) throw new DomainException("insufficient_stock", "Stock negative.");
        OnHand += delta; SetUpdated(a);
    }
    public void Reserve(decimal qty, Guid a)
    {
        if (qty < 0 || Available < qty) throw new DomainException("insufficient_available", "Not enough available.");
        Reserved += qty; SetUpdated(a);
    }
}

public sealed class GoodsReceipt : Entity
{
    public Guid TenantId { get; private set; }
    public Guid WarehouseId { get; private set; }
    public string DocumentNo { get; private set; } = null!;
    public StockDocStatus Status { get; private set; } = StockDocStatus.Draft;
    public string Sku { get; private set; } = null!;
    public decimal Quantity { get; private set; }
    public string? Lot { get; private set; }
    private GoodsReceipt() { }
    public static GoodsReceipt Create(Guid tenantId, Guid warehouseId, string docNo, string sku, decimal qty, string? lot = null, Guid? actorId = null)
    {
        if (qty <= 0) throw new DomainException("invalid_qty", "Qty positive required.");
        var g = new GoodsReceipt
        {
            TenantId = tenantId, WarehouseId = warehouseId, DocumentNo = docNo.Trim().ToUpperInvariant(),
            Sku = sku.Trim().ToUpperInvariant(), Quantity = qty, Lot = lot?.Trim()
        };
        g.SetCreated(actorId);
        return g;
    }
    public void Confirm(Guid a) { Status = StockDocStatus.Confirmed; SetUpdated(a); }
}

public sealed class StockTransfer : Entity
{
    public Guid TenantId { get; private set; }
    public Guid FromWarehouseId { get; private set; }
    public Guid ToWarehouseId { get; private set; }
    public string DocumentNo { get; private set; } = null!;
    public string Sku { get; private set; } = null!;
    public decimal Quantity { get; private set; }
    public StockDocStatus Status { get; private set; } = StockDocStatus.Draft;
    private StockTransfer() { }
    public static StockTransfer Create(Guid tenantId, Guid fromWh, Guid toWh, string docNo, string sku, decimal qty, Guid? actorId = null)
    {
        if (fromWh == toWh) throw new DomainException("invalid_wh", "Same warehouse.");
        if (qty <= 0) throw new DomainException("invalid_qty", "Qty positive required.");
        var t = new StockTransfer
        {
            TenantId = tenantId, FromWarehouseId = fromWh, ToWarehouseId = toWh,
            DocumentNo = docNo.Trim().ToUpperInvariant(), Sku = sku.Trim().ToUpperInvariant(), Quantity = qty
        };
        t.SetCreated(actorId);
        return t;
    }
    public void Approve(Guid a) { Status = StockDocStatus.Confirmed; SetUpdated(a); }
}
