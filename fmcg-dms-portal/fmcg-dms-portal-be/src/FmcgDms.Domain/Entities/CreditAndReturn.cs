using FmcgDms.Domain.Common;
using FmcgDms.Domain.Enums;
using FmcgDms.Domain.Exceptions;

namespace FmcgDms.Domain.Entities;

public sealed class CreditLimit : Entity
{
    public Guid TenantId { get; private set; }
    public Guid DistributorId { get; private set; }
    public decimal LimitAmount { get; private set; }
    public decimal OutstandingAmount { get; private set; }
    public string Currency { get; private set; } = "VND";

    private CreditLimit() { }

    public static CreditLimit Create(Guid tenantId, Guid distributorId, decimal limit, string currency = "VND", Guid? actorId = null)
    {
        if (limit < 0) throw new DomainException("invalid_limit", "Limit cannot be negative.");
        var c = new CreditLimit
        {
            TenantId = tenantId, DistributorId = distributorId, LimitAmount = limit,
            Currency = currency.Trim().ToUpperInvariant()
        };
        c.SetCreated(actorId);
        return c;
    }

    public decimal Available => LimitAmount - OutstandingAmount;

    public void SetOutstanding(decimal amount, Guid? actorId = null)
    {
        if (amount < 0) throw new DomainException("invalid_amount", "Outstanding cannot be negative.");
        OutstandingAmount = amount;
        SetUpdated(actorId);
    }

    public void EnsureWithinLimit(decimal additionalOrderAmount)
    {
        if (OutstandingAmount + additionalOrderAmount > LimitAmount)
            throw new DomainException("credit_exceeded", "Order would exceed credit limit.");
    }
}

public enum ReturnStatus { Draft = 0, Submitted = 1, Approved = 2, Rejected = 3, Received = 4, Closed = 5 }

public sealed class ReturnRequest : Entity
{
    public Guid TenantId { get; private set; }
    public Guid DistributorId { get; private set; }
    public Guid? OutletId { get; private set; }
    public Guid? SalesOrderId { get; private set; }
    public string ReturnNumber { get; private set; } = null!;
    public string Reason { get; private set; } = null!;
    public ReturnStatus Status { get; private set; } = ReturnStatus.Draft;
    public string Sku { get; private set; } = null!;
    public decimal Quantity { get; private set; }
    public string? Notes { get; private set; }

    private ReturnRequest() { }

    public static ReturnRequest Create(
        Guid tenantId, Guid distributorId, string returnNumber, string reason, string sku, decimal qty,
        Guid? outletId = null, Guid? salesOrderId = null, string? notes = null, Guid? actorId = null)
    {
        if (qty <= 0) throw new DomainException("invalid_qty", "Quantity must be positive.");
        var r = new ReturnRequest
        {
            TenantId = tenantId, DistributorId = distributorId, OutletId = outletId, SalesOrderId = salesOrderId,
            ReturnNumber = returnNumber.Trim().ToUpperInvariant(), Reason = reason.Trim(),
            Sku = sku.Trim().ToUpperInvariant(), Quantity = qty, Notes = notes?.Trim()
        };
        r.SetCreated(actorId);
        return r;
    }

    public void Submit(Guid actorId)
    {
        if (Status != ReturnStatus.Draft) throw new DomainException("invalid_status", "Only draft can submit.");
        Status = ReturnStatus.Submitted;
        SetUpdated(actorId);
    }

    public void Approve(Guid actorId)
    {
        if (Status != ReturnStatus.Submitted) throw new DomainException("invalid_status", "Only submitted can approve.");
        Status = ReturnStatus.Approved;
        SetUpdated(actorId);
    }

    public void Reject(Guid actorId, string? notes = null)
    {
        if (Status != ReturnStatus.Submitted) throw new DomainException("invalid_status", "Only submitted can reject.");
        Status = ReturnStatus.Rejected;
        if (!string.IsNullOrWhiteSpace(notes)) Notes = notes.Trim();
        SetUpdated(actorId);
    }
}
