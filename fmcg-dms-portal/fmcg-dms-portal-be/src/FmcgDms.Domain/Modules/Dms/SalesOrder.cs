using FmcgDms.Domain.Common;
using FmcgDms.Domain.Enums;
using FmcgDms.Domain.Exceptions;

namespace FmcgDms.Domain.Entities;

public sealed class SalesOrder : Entity
{
    public Guid TenantId { get; private set; }
    public Guid DistributorId { get; private set; }
    public Guid OutletId { get; private set; }
    public string OrderNumber { get; private set; } = null!;
    public SalesOrderStatus Status { get; private set; } = SalesOrderStatus.Draft;
    public DateTime OrderDateUtc { get; private set; }
    public decimal TotalAmount { get; private set; }
    public string Currency { get; private set; } = "VND";
    public string? Notes { get; private set; }
    public Guid? SubmittedBy { get; private set; }
    public Guid? ApprovedBy { get; private set; }
    public DateTime? ApprovedAtUtc { get; private set; }

    private readonly List<SalesOrderLine> _lines = [];
    public IReadOnlyCollection<SalesOrderLine> Lines => _lines;

    private SalesOrder() { }

    public static SalesOrder Create(
        Guid tenantId,
        Guid distributorId,
        Guid outletId,
        string orderNumber,
        string? notes = null,
        Guid? actorId = null)
    {
        if (tenantId == Guid.Empty) throw new DomainException("invalid_tenant", "Tenant is required.");
        if (string.IsNullOrWhiteSpace(orderNumber)) throw new DomainException("invalid_order", "Order number is required.");

        var order = new SalesOrder
        {
            TenantId = tenantId,
            DistributorId = distributorId,
            OutletId = outletId,
            OrderNumber = orderNumber.Trim().ToUpperInvariant(),
            OrderDateUtc = DateTime.UtcNow,
            Notes = notes?.Trim(),
            Status = SalesOrderStatus.Draft
        };
        order.SetCreated(actorId);
        return order;
    }

    public void AddLine(string sku, string productName, decimal quantity, decimal unitPrice, Guid? actorId = null)
    {
        EnsureDraft();
        if (string.IsNullOrWhiteSpace(sku)) throw new DomainException("invalid_sku", "SKU is required.");
        if (quantity <= 0) throw new DomainException("invalid_qty", "Quantity must be positive.");
        if (unitPrice < 0) throw new DomainException("invalid_price", "Unit price cannot be negative.");

        _lines.Add(SalesOrderLine.Create(Id, sku, productName, quantity, unitPrice));
        RecalculateTotal();
        SetUpdated(actorId);
    }

    public void Submit(Guid actorId)
    {
        EnsureDraft();
        if (_lines.Count == 0) throw new DomainException("empty_order", "Order must have at least one line.");
        Status = SalesOrderStatus.Submitted;
        SubmittedBy = actorId;
        SetUpdated(actorId);
    }

    public void Approve(Guid actorId)
    {
        if (Status != SalesOrderStatus.Submitted)
            throw new DomainException("invalid_status", "Only submitted orders can be approved.");
        Status = SalesOrderStatus.Approved;
        ApprovedBy = actorId;
        ApprovedAtUtc = DateTime.UtcNow;
        SetUpdated(actorId);
    }

    public void Reject(Guid actorId, string? reason = null)
    {
        if (Status != SalesOrderStatus.Submitted)
            throw new DomainException("invalid_status", "Only submitted orders can be rejected.");
        Status = SalesOrderStatus.Rejected;
        Notes = string.IsNullOrWhiteSpace(reason) ? Notes : reason.Trim();
        SetUpdated(actorId);
    }

    public void Cancel(Guid actorId)
    {
        if (Status is SalesOrderStatus.Fulfilled or SalesOrderStatus.Cancelled)
            throw new DomainException("invalid_status", "Order cannot be cancelled in current status.");
        Status = SalesOrderStatus.Cancelled;
        SetUpdated(actorId);
    }

    private void EnsureDraft()
    {
        if (Status != SalesOrderStatus.Draft)
            throw new DomainException("invalid_status", "Order is not editable.");
    }

    private void RecalculateTotal() => TotalAmount = _lines.Sum(l => l.LineAmount);
}

public sealed class SalesOrderLine : Entity
{
    public Guid SalesOrderId { get; private set; }
    public string Sku { get; private set; } = null!;
    public string ProductName { get; private set; } = null!;
    public decimal Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }
    public decimal LineAmount { get; private set; }

    private SalesOrderLine() { }

    internal static SalesOrderLine Create(Guid orderId, string sku, string productName, decimal qty, decimal unitPrice)
    {
        return new SalesOrderLine
        {
            SalesOrderId = orderId,
            Sku = sku.Trim().ToUpperInvariant(),
            ProductName = productName.Trim(),
            Quantity = qty,
            UnitPrice = unitPrice,
            LineAmount = qty * unitPrice
        };
    }
}
