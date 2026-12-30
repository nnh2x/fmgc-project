using FmcgDms.Domain.Common;
using FmcgDms.Domain.Exceptions;

namespace FmcgDms.Domain.Entities;

public sealed class InventoryBalance : Entity
{
    public Guid TenantId { get; private set; }
    public Guid DistributorId { get; private set; }
    public string Sku { get; private set; } = null!;
    public string ProductName { get; private set; } = null!;
    public decimal OnHandQty { get; private set; }
    public decimal ReservedQty { get; private set; }
    public string Uom { get; private set; } = "EA";
    public decimal AvailableQty => OnHandQty - ReservedQty;

    private InventoryBalance() { }

    public static InventoryBalance Create(
        Guid tenantId, Guid distributorId, string sku, string productName,
        decimal onHand = 0, string uom = "EA", Guid? actorId = null)
    {
        if (string.IsNullOrWhiteSpace(sku)) throw new DomainException("invalid_sku", "SKU is required.");
        var i = new InventoryBalance
        {
            TenantId = tenantId,
            DistributorId = distributorId,
            Sku = sku.Trim().ToUpperInvariant(),
            ProductName = productName.Trim(),
            OnHandQty = onHand,
            Uom = string.IsNullOrWhiteSpace(uom) ? "EA" : uom.Trim().ToUpperInvariant()
        };
        i.SetCreated(actorId);
        return i;
    }

    public void Adjust(decimal delta, Guid? actorId = null)
    {
        var next = OnHandQty + delta;
        if (next < 0) throw new DomainException("insufficient_stock", "On-hand quantity cannot be negative.");
        OnHandQty = next;
        SetUpdated(actorId);
    }

    public void SetOnHand(decimal qty, Guid? actorId = null)
    {
        if (qty < 0) throw new DomainException("invalid_qty", "Quantity cannot be negative.");
        OnHandQty = qty;
        SetUpdated(actorId);
    }
}
