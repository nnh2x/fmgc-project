using FmcgDms.Domain.Common;
using FmcgDms.Domain.Exceptions;

namespace FmcgDms.Domain.Entities;

public enum OrderStatus
{
    Draft = 0, Submitted = 1, Confirmed = 2, OnHold = 3, Allocated = 4,
    Processing = 5, PartiallyFulfilled = 6, Fulfilled = 7, Shipped = 8,
    Delivered = 9, Cancelled = 10, Returned = 11, Closed = 12
}

public enum FulfillmentStatus { Pending = 0, Picking = 1, Picked = 2, Packing = 3, Packed = 4, Shipped = 5, Cancelled = 6 }
public enum ShipmentStatus { Created = 0, PickedUp = 1, InTransit = 2, OutForDelivery = 3, Delivered = 4, Failed = 5, Returned = 6 }
public enum OmsReturnStatus { Requested = 0, Approved = 1, Rejected = 2, Received = 3, Refunded = 4, Closed = 5 }
public enum ExceptionStatus { Open = 0, InProgress = 1, Resolved = 2, Closed = 3 }

public sealed class Order : Entity
{
    public Guid TenantId { get; private set; }
    public string OrderNumber { get; private set; } = null!;
    public string Channel { get; private set; } = "DMS";
    public string? ExternalOrderId { get; private set; }
    public string? IdempotencyKey { get; private set; }
    public Guid? CustomerId { get; private set; }
    public string CustomerName { get; private set; } = null!;
    public string? ShippingAddress { get; private set; }
    public OrderStatus Status { get; private set; } = OrderStatus.Draft;
    public decimal Subtotal { get; private set; }
    public decimal Discount { get; private set; }
    public decimal Tax { get; private set; }
    public decimal ShippingFee { get; private set; }
    public decimal Total { get; private set; }
    public string Currency { get; private set; } = "VND";
    public string? HoldReason { get; private set; }
    public Guid? WarehouseId { get; private set; }

    private readonly List<OrderLine> _lines = [];
    public IReadOnlyCollection<OrderLine> Lines => _lines;
    private readonly List<OrderStatusHistory> _history = [];
    public IReadOnlyCollection<OrderStatusHistory> History => _history;

    private Order() { }

    public static Order Create(Guid tenantId, string orderNumber, string customerName, string channel = "DMS",
        string? externalOrderId = null, string? idempotencyKey = null, string? address = null, Guid? actorId = null)
    {
        if (string.IsNullOrWhiteSpace(orderNumber)) throw new DomainException("invalid_order", "Order number required.");
        if (string.IsNullOrWhiteSpace(customerName)) throw new DomainException("invalid_customer", "Customer required.");
        var o = new Order
        {
            TenantId = tenantId, OrderNumber = orderNumber.Trim().ToUpperInvariant(),
            CustomerName = customerName.Trim(), Channel = channel.Trim().ToUpperInvariant(),
            ExternalOrderId = externalOrderId?.Trim(), IdempotencyKey = idempotencyKey?.Trim(),
            ShippingAddress = address?.Trim(), Status = OrderStatus.Draft
        };
        o.SetCreated(actorId);
        o._history.Add(OrderStatusHistory.Create(o.Id, OrderStatus.Draft, actorId, "created"));
        return o;
    }

    public void AddLine(string sku, string name, decimal qty, decimal unitPrice, Guid? actorId = null)
    {
        EnsureEditable();
        if (qty <= 0) throw new DomainException("invalid_qty", "Qty must be positive.");
        _lines.Add(OrderLine.Create(Id, sku, name, qty, unitPrice));
        Recalc();
        SetUpdated(actorId);
    }

    public OrderStatusHistory Submit(Guid actorId) => Transition(OrderStatus.Submitted, actorId, "submit");
    public OrderStatusHistory Confirm(Guid actorId) => Transition(OrderStatus.Confirmed, actorId, "confirm");
    public OrderStatusHistory Hold(Guid actorId, string reason)
    {
        if (string.IsNullOrWhiteSpace(reason)) throw new DomainException("invalid_reason", "Hold reason required.");
        if (Status is OrderStatus.Delivered or OrderStatus.Cancelled or OrderStatus.Closed)
            throw new DomainException("invalid_status", "Cannot hold in current status.");
        HoldReason = reason.Trim();
        return Transition(OrderStatus.OnHold, actorId, reason);
    }
    public OrderStatusHistory Unhold(Guid actorId)
    {
        if (Status != OrderStatus.OnHold) throw new DomainException("invalid_status", "Order is not on hold.");
        HoldReason = null;
        return Transition(OrderStatus.Confirmed, actorId, "unhold");
    }
    public void ApplyDiscount(decimal discount, Guid? actorId = null)
    {
        if (discount < 0) throw new DomainException("invalid_discount", "Discount cannot be negative.");
        Discount = discount;
        Recalc();
        SetUpdated(actorId);
    }
    public void SetCustomer(Guid? customerId, string? customerName = null, Guid? actorId = null)
    {
        CustomerId = customerId;
        if (!string.IsNullOrWhiteSpace(customerName)) CustomerName = customerName.Trim();
        SetUpdated(actorId);
    }
    public OrderStatusHistory Allocate(Guid warehouseId, Guid actorId)
    {
        WarehouseId = warehouseId;
        return Transition(OrderStatus.Allocated, actorId, "allocated");
    }
    public OrderStatusHistory MarkProcessing(Guid actorId) => Transition(OrderStatus.Processing, actorId, "processing");
    public OrderStatusHistory MarkFulfilled(Guid actorId) => Transition(OrderStatus.Fulfilled, actorId, "fulfilled");
    public OrderStatusHistory MarkShipped(Guid actorId) => Transition(OrderStatus.Shipped, actorId, "shipped");
    public OrderStatusHistory MarkDelivered(Guid actorId) => Transition(OrderStatus.Delivered, actorId, "delivered");
    public OrderStatusHistory Cancel(Guid actorId, string? reason = null)
    {
        if (Status is OrderStatus.Shipped or OrderStatus.Delivered or OrderStatus.Closed)
            throw new DomainException("invalid_status", "Cannot cancel in current status.");
        return Transition(OrderStatus.Cancelled, actorId, reason ?? "cancelled");
    }
    public OrderStatusHistory Close(Guid actorId) => Transition(OrderStatus.Closed, actorId, "closed");

    private void EnsureEditable()
    {
        if (Status is not (OrderStatus.Draft or OrderStatus.Submitted or OrderStatus.OnHold))
            throw new DomainException("invalid_status", "Order not editable.");
    }

    /// <summary>
    /// Changes status and returns a history row to be persisted by the caller (avoids EF empty-collection deletes).
    /// </summary>
    private OrderStatusHistory Transition(OrderStatus next, Guid actorId, string note)
    {
        Status = next;
        SetUpdated(actorId);
        return OrderStatusHistory.Create(Id, next, actorId, note);
    }

    private void Recalc()
    {
        Subtotal = _lines.Sum(l => l.LineAmount);
        Total = Subtotal - Discount + Tax + ShippingFee;
    }
}

public sealed class OrderLine : Entity
{
    public Guid OrderId { get; private set; }
    public string Sku { get; private set; } = null!;
    public string ProductName { get; private set; } = null!;
    public decimal Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }
    public decimal LineAmount { get; private set; }
    public decimal AllocatedQty { get; private set; }
    private OrderLine() { }
    internal static OrderLine Create(Guid orderId, string sku, string name, decimal qty, decimal price) => new()
    {
        OrderId = orderId, Sku = sku.Trim().ToUpperInvariant(), ProductName = name.Trim(),
        Quantity = qty, UnitPrice = price, LineAmount = qty * price
    };
    public void Allocate(decimal qty)
    {
        if (qty < 0 || AllocatedQty + qty > Quantity) throw new DomainException("invalid_alloc", "Invalid allocation qty.");
        AllocatedQty += qty;
    }
}

public sealed class OrderStatusHistory : Entity
{
    public Guid OrderId { get; private set; }
    public OrderStatus Status { get; private set; }
    public string? Note { get; private set; }
    public Guid? ActorUserId { get; private set; }
    private OrderStatusHistory() { }
    public static OrderStatusHistory Create(Guid orderId, OrderStatus status, Guid? actor, string? note) => new()
    {
        OrderId = orderId, Status = status, ActorUserId = actor, Note = note
    };
}

public sealed class FulfillmentOrder : Entity
{
    public Guid TenantId { get; private set; }
    public Guid OrderId { get; private set; }
    public Guid WarehouseId { get; private set; }
    public string FulfillmentNumber { get; private set; } = null!;
    public FulfillmentStatus Status { get; private set; } = FulfillmentStatus.Pending;
    public Guid? PickerUserId { get; private set; }
    public Guid? PackerUserId { get; private set; }
    private FulfillmentOrder() { }
    public static FulfillmentOrder Create(Guid tenantId, Guid orderId, Guid warehouseId, string number, Guid? actorId = null)
    {
        var f = new FulfillmentOrder
        {
            TenantId = tenantId, OrderId = orderId, WarehouseId = warehouseId,
            FulfillmentNumber = number.Trim().ToUpperInvariant()
        };
        f.SetCreated(actorId);
        return f;
    }
    public void StartPicking(Guid pickerId) { Status = FulfillmentStatus.Picking; PickerUserId = pickerId; SetUpdated(pickerId); }
    public void CompletePicking(Guid actorId) { Status = FulfillmentStatus.Picked; SetUpdated(actorId); }
    public void StartPacking(Guid packerId) { Status = FulfillmentStatus.Packing; PackerUserId = packerId; SetUpdated(packerId); }
    public void CompletePacking(Guid actorId) { Status = FulfillmentStatus.Packed; SetUpdated(actorId); }
    public void MarkShipped(Guid actorId) { Status = FulfillmentStatus.Shipped; SetUpdated(actorId); }
}

public sealed class Shipment : Entity
{
    public Guid TenantId { get; private set; }
    public Guid OrderId { get; private set; }
    public Guid? FulfillmentId { get; private set; }
    public string ShipmentNumber { get; private set; } = null!;
    public string Carrier { get; private set; } = null!;
    public string? TrackingNumber { get; private set; }
    public ShipmentStatus Status { get; private set; } = ShipmentStatus.Created;
    public DateTime? DeliveredAtUtc { get; private set; }
    public string? PodNote { get; private set; }
    private Shipment() { }
    public static Shipment Create(Guid tenantId, Guid orderId, string shipmentNumber, string carrier,
        Guid? fulfillmentId = null, string? tracking = null, Guid? actorId = null)
    {
        var s = new Shipment
        {
            TenantId = tenantId, OrderId = orderId, FulfillmentId = fulfillmentId,
            ShipmentNumber = shipmentNumber.Trim().ToUpperInvariant(), Carrier = carrier.Trim(),
            TrackingNumber = tracking?.Trim()
        };
        s.SetCreated(actorId);
        return s;
    }
    public void UpdateStatus(ShipmentStatus status, Guid actorId, string? pod = null)
    {
        Status = status;
        if (status == ShipmentStatus.Delivered) { DeliveredAtUtc = DateTime.UtcNow; PodNote = pod; }
        SetUpdated(actorId);
    }
}

public sealed class OmsReturn : Entity
{
    public Guid TenantId { get; private set; }
    public Guid OrderId { get; private set; }
    public string ReturnNumber { get; private set; } = null!;
    public string Reason { get; private set; } = null!;
    public OmsReturnStatus Status { get; private set; } = OmsReturnStatus.Requested;
    public string Sku { get; private set; } = null!;
    public decimal Quantity { get; private set; }
    public decimal? RefundAmount { get; private set; }
    private OmsReturn() { }
    public static OmsReturn Create(Guid tenantId, Guid orderId, string number, string reason, string sku, decimal qty, Guid? actorId = null)
    {
        if (qty <= 0) throw new DomainException("invalid_qty", "Qty must be positive.");
        var r = new OmsReturn
        {
            TenantId = tenantId, OrderId = orderId, ReturnNumber = number.Trim().ToUpperInvariant(),
            Reason = reason.Trim(), Sku = sku.Trim().ToUpperInvariant(), Quantity = qty
        };
        r.SetCreated(actorId);
        return r;
    }
    public void Approve(Guid actorId) { Status = OmsReturnStatus.Approved; SetUpdated(actorId); }
    public void Reject(Guid actorId) { Status = OmsReturnStatus.Rejected; SetUpdated(actorId); }
    public void Refund(decimal amount, Guid actorId)
    {
        if (Status != OmsReturnStatus.Approved && Status != OmsReturnStatus.Received)
            throw new DomainException("invalid_status", "Return must be approved/received.");
        RefundAmount = amount; Status = OmsReturnStatus.Refunded; SetUpdated(actorId);
    }
}

public sealed class OrderExceptionCase : Entity
{
    public Guid TenantId { get; private set; }
    public Guid OrderId { get; private set; }
    public string Type { get; private set; } = null!;
    public string Title { get; private set; } = null!;
    public string? Description { get; private set; }
    public ExceptionStatus Status { get; private set; } = ExceptionStatus.Open;
    public Guid? AssigneeUserId { get; private set; }
    public int Priority { get; private set; } = 3;
    private OrderExceptionCase() { }
    public static OrderExceptionCase Create(Guid tenantId, Guid orderId, string type, string title, string? desc = null, int priority = 3, Guid? actorId = null)
    {
        var e = new OrderExceptionCase
        {
            TenantId = tenantId, OrderId = orderId, Type = type.Trim().ToUpperInvariant(),
            Title = title.Trim(), Description = desc?.Trim(), Priority = priority
        };
        e.SetCreated(actorId);
        return e;
    }
    public void Assign(Guid userId, Guid actorId) { AssigneeUserId = userId; Status = ExceptionStatus.InProgress; SetUpdated(actorId); }
    public void Resolve(Guid actorId) { Status = ExceptionStatus.Resolved; SetUpdated(actorId); }
}

public sealed class WarehouseRef : Entity
{
    public Guid TenantId { get; private set; }
    public string Code { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public string? Address { get; private set; }
    public bool IsActive { get; private set; } = true;
    private WarehouseRef() { }
    public static WarehouseRef Create(Guid tenantId, string code, string name, string? address = null, Guid? actorId = null)
    {
        var w = new WarehouseRef { TenantId = tenantId, Code = code.Trim().ToUpperInvariant(), Name = name.Trim(), Address = address?.Trim() };
        w.SetCreated(actorId);
        return w;
    }
}

public sealed class InventoryReservation : Entity
{
    public Guid TenantId { get; private set; }
    public Guid WarehouseId { get; private set; }
    public Guid OrderId { get; private set; }
    public string Sku { get; private set; } = null!;
    public decimal Quantity { get; private set; }
    public DateTime ExpiresAtUtc { get; private set; }
    public bool IsReleased { get; private set; }
    private InventoryReservation() { }
    public static InventoryReservation Create(Guid tenantId, Guid warehouseId, Guid orderId, string sku, decimal qty, TimeSpan ttl, Guid? actorId = null)
    {
        var r = new InventoryReservation
        {
            TenantId = tenantId, WarehouseId = warehouseId, OrderId = orderId,
            Sku = sku.Trim().ToUpperInvariant(), Quantity = qty, ExpiresAtUtc = DateTime.UtcNow.Add(ttl)
        };
        r.SetCreated(actorId);
        return r;
    }
    public void Release(Guid actorId) { IsReleased = true; SetUpdated(actorId); }
}
