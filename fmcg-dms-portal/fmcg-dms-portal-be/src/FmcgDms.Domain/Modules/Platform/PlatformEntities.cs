using FmcgDms.Domain.Common;
using FmcgDms.Domain.Exceptions;

namespace FmcgDms.Domain.Entities;

public sealed class FeatureFlag : Entity
{
    public Guid TenantId { get; private set; }
    public string FlagKey { get; private set; } = null!;
    public bool Enabled { get; private set; }
    public string? Description { get; private set; }
    private FeatureFlag() { }
    public static FeatureFlag Create(Guid tenantId, string key, bool enabled, string? description = null, Guid? actorId = null)
    {
        if (string.IsNullOrWhiteSpace(key)) throw new DomainException("invalid_flag", "Flag key required.");
        var f = new FeatureFlag
        {
            TenantId = tenantId,
            FlagKey = key.Trim().ToUpperInvariant(),
            Enabled = enabled,
            Description = description?.Trim()
        };
        f.SetCreated(actorId);
        return f;
    }
    public void SetEnabled(bool enabled, Guid? actorId = null)
    {
        Enabled = enabled;
        SetUpdated(actorId);
    }
}

public sealed class AppNotification : Entity
{
    public Guid TenantId { get; private set; }
    public Guid UserId { get; private set; }
    public string Type { get; private set; } = "INFO";
    public string Title { get; private set; } = null!;
    public string? Body { get; private set; }
    public string? Link { get; private set; }
    public bool IsRead { get; private set; }
    private AppNotification() { }
    public static AppNotification Create(Guid tenantId, Guid userId, string type, string title, string? body = null, string? link = null, Guid? actorId = null)
    {
        var n = new AppNotification
        {
            TenantId = tenantId,
            UserId = userId,
            Type = type.Trim().ToUpperInvariant(),
            Title = title.Trim(),
            Body = body?.Trim(),
            Link = link?.Trim(),
            IsRead = false
        };
        n.SetCreated(actorId);
        return n;
    }
    public void MarkRead(Guid? actorId = null)
    {
        IsRead = true;
        SetUpdated(actorId);
    }
}

public sealed class CycleCount : Entity
{
    public Guid TenantId { get; private set; }
    public Guid WarehouseId { get; private set; }
    public string DocumentNo { get; private set; } = null!;
    public string Sku { get; private set; } = null!;
    public decimal SystemQty { get; private set; }
    public decimal? CountedQty { get; private set; }
    public string Status { get; private set; } = "Draft"; // Draft | Posted
    private CycleCount() { }
    public static CycleCount Create(Guid tenantId, Guid warehouseId, string docNo, string sku, decimal systemQty, Guid? actorId = null)
    {
        var c = new CycleCount
        {
            TenantId = tenantId,
            WarehouseId = warehouseId,
            DocumentNo = docNo.Trim().ToUpperInvariant(),
            Sku = sku.Trim().ToUpperInvariant(),
            SystemQty = systemQty,
            Status = "Draft"
        };
        c.SetCreated(actorId);
        return c;
    }
    public void EnterCount(decimal counted, Guid actorId)
    {
        if (Status != "Draft") throw new DomainException("invalid_status", "Already posted.");
        CountedQty = counted;
        SetUpdated(actorId);
    }
    public decimal Post(Guid actorId)
    {
        if (Status != "Draft") throw new DomainException("invalid_status", "Already posted.");
        if (CountedQty is null) throw new DomainException("invalid_count", "Counted qty required.");
        Status = "Posted";
        SetUpdated(actorId);
        return CountedQty.Value - SystemQty;
    }
}

public sealed class StockMovement : Entity
{
    public Guid TenantId { get; private set; }
    public Guid WarehouseId { get; private set; }
    public string Sku { get; private set; } = null!;
    public string MovementType { get; private set; } = null!; // GR | TRANSFER_OUT | TRANSFER_IN | ADJUST | CYCLE
    public decimal Quantity { get; private set; }
    public string? Reference { get; private set; }
    public string? Reason { get; private set; }
    private StockMovement() { }
    public static StockMovement Create(Guid tenantId, Guid warehouseId, string sku, string type, decimal qty, string? reference = null, string? reason = null, Guid? actorId = null)
    {
        var m = new StockMovement
        {
            TenantId = tenantId,
            WarehouseId = warehouseId,
            Sku = sku.Trim().ToUpperInvariant(),
            MovementType = type.Trim().ToUpperInvariant(),
            Quantity = qty,
            Reference = reference?.Trim(),
            Reason = reason?.Trim()
        };
        m.SetCreated(actorId);
        return m;
    }
}

public sealed class WarehouseLink : Entity
{
    public Guid TenantId { get; private set; }
    public Guid OmsWarehouseId { get; private set; }
    public Guid WmsWarehouseId { get; private set; }
    private WarehouseLink() { }
    public static WarehouseLink Create(Guid tenantId, Guid omsWh, Guid wmsWh, Guid? actorId = null)
    {
        var l = new WarehouseLink { TenantId = tenantId, OmsWarehouseId = omsWh, WmsWarehouseId = wmsWh };
        l.SetCreated(actorId);
        return l;
    }
}
