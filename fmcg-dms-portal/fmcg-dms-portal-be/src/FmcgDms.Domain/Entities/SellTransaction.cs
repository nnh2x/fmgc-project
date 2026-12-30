using FmcgDms.Domain.Common;
using FmcgDms.Domain.Exceptions;

namespace FmcgDms.Domain.Entities;

public enum SellDirection { SellIn = 0, SellOut = 1 }

public sealed class SellTransaction : Entity
{
    public Guid TenantId { get; private set; }
    public Guid DistributorId { get; private set; }
    public Guid? OutletId { get; private set; }
    public SellDirection Direction { get; private set; }
    public string DocumentNo { get; private set; } = null!;
    public DateTime DocumentDateUtc { get; private set; }
    public string Sku { get; private set; } = null!;
    public string ProductName { get; private set; } = null!;
    public decimal Quantity { get; private set; }
    public string Uom { get; private set; } = "EA";
    public decimal? UnitPrice { get; private set; }
    public string? Source { get; private set; }
    public string? ExternalRef { get; private set; }

    private SellTransaction() { }

    public static SellTransaction Create(
        Guid tenantId, Guid distributorId, SellDirection direction, string documentNo,
        DateTime documentDateUtc, string sku, string productName, decimal qty,
        Guid? outletId = null, string uom = "EA", decimal? unitPrice = null,
        string? source = null, string? externalRef = null, Guid? actorId = null)
    {
        if (qty <= 0) throw new DomainException("invalid_qty", "Quantity must be positive.");
        if (direction == SellDirection.SellOut && outletId is null)
            throw new DomainException("invalid_outlet", "Sell-out requires outlet.");
        var t = new SellTransaction
        {
            TenantId = tenantId, DistributorId = distributorId, OutletId = outletId,
            Direction = direction, DocumentNo = documentNo.Trim().ToUpperInvariant(),
            DocumentDateUtc = documentDateUtc, Sku = sku.Trim().ToUpperInvariant(),
            ProductName = productName.Trim(), Quantity = qty,
            Uom = string.IsNullOrWhiteSpace(uom) ? "EA" : uom.Trim().ToUpperInvariant(),
            UnitPrice = unitPrice, Source = source?.Trim(), ExternalRef = externalRef?.Trim()
        };
        t.SetCreated(actorId);
        return t;
    }
}
