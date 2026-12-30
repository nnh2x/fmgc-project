using FmcgDms.Application.Authorization;
using FmcgDms.Application.Common.Models;
using FmcgDms.Application.Modules.Oms;
using FmcgDms.Application.Interfaces;
using FmcgDms.Domain.Entities;
using FmcgDms.Domain.Exceptions;
using FmcgDms.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FmcgDms.Infrastructure.Modules.Oms;

public sealed class OmsService(DmsDbContext db, IAuthorizationGuard guard, ICurrentUser user) : IOmsService
{
    public async Task<PagedResult<OrderDto>> ListOrdersAsync(string? status, int page, int pageSize, CancellationToken ct = default)
    {
        guard.RequirePermission("OMS.ORDER.VIEW");
        var tid = guard.RequireTenantId();
        page = Math.Max(1, page); pageSize = Math.Clamp(pageSize, 1, 100);
        var q = db.OmsOrders.AsNoTracking().Include(x => x.Lines).Where(x => x.TenantId == tid);
        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<OrderStatus>(status, true, out var st))
            q = q.Where(x => x.Status == st);
        var total = await q.LongCountAsync(ct);
        var items = await q.OrderByDescending(x => x.CreatedAtUtc).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        return new PagedResult<OrderDto> { Items = items.Select(x => MapOrder(x)).ToList(), Page = page, PageSize = pageSize, TotalCount = total };
    }

    public async Task<OrderDto> GetOrderAsync(Guid id, CancellationToken ct = default)
    {
        guard.RequirePermission("OMS.ORDER.VIEW");
        return MapOrder(await LoadOrder(id, ct));
    }

    public async Task<OrderDto> CreateOrderAsync(CreateOrderRequest request, CancellationToken ct = default)
    {
        guard.RequirePermission("OMS.ORDER.CREATE");
        var tid = guard.RequireTenantId();
        if (!string.IsNullOrWhiteSpace(request.IdempotencyKey))
        {
            var existing = await db.OmsOrders.Include(x => x.Lines)
                .FirstOrDefaultAsync(x => x.TenantId == tid && x.IdempotencyKey == request.IdempotencyKey, ct);
            if (existing is not null) return MapOrder(existing);
        }
        var order = Order.Create(tid, request.OrderNumber, request.CustomerName, request.Channel ?? "DMS",
            request.ExternalOrderId, request.IdempotencyKey, request.ShippingAddress, user.UserId);
        foreach (var l in request.Lines ?? [])
            order.AddLine(l.Sku, l.ProductName, l.Quantity, l.UnitPrice, user.UserId);
        db.OmsOrders.Add(order);
        await db.SaveChangesAsync(ct);
        return MapOrder(order);
    }

    public async Task<OrderDto> SubmitOrderAsync(Guid id, CancellationToken ct = default)
    {
        guard.RequirePermission("OMS.ORDER.UPDATE", "OMS.ORDER.CREATE");
        var o = await LoadOrder(id, ct, track: true);
        db.OmsOrderStatusHistories.Add(o.Submit(guard.RequireUserId()));
        await db.SaveChangesAsync(ct);
        return MapOrder(o);
    }

    public async Task<OrderDto> ConfirmOrderAsync(Guid id, CancellationToken ct = default)
    {
        guard.RequirePermission("OMS.ORDER.APPROVE", "OMS.ORDER.UPDATE");
        var o = await LoadOrder(id, ct, track: true);
        db.OmsOrderStatusHistories.Add(o.Confirm(guard.RequireUserId()));
        await db.SaveChangesAsync(ct);
        return MapOrder(o);
    }

    public async Task<OrderDto> AllocateOrderAsync(Guid id, AllocateRequest request, CancellationToken ct = default)
    {
        guard.RequirePermission("OMS.ORDER.ALLOCATE");
        var tid = guard.RequireTenantId();
        var o = await LoadOrder(id, ct, track: true);
        _ = await db.OmsWarehouses.FirstOrDefaultAsync(w => w.TenantId == tid && w.Id == request.WarehouseId, ct)
            ?? throw new NotFoundException("Warehouse", request.WarehouseId);

        // X-T-002: OMS WH → WMS availability when linked
        var link = await db.WarehouseLinks.AsNoTracking()
            .FirstOrDefaultAsync(x => x.TenantId == tid && x.OmsWarehouseId == request.WarehouseId, ct);
        if (link is not null)
        {
            foreach (var line in o.Lines)
            {
                var need = line.Quantity - line.AllocatedQty;
                var stock = await db.TwsStocks.AsNoTracking()
                    .FirstOrDefaultAsync(s => s.TenantId == tid && s.WarehouseId == link.WmsWarehouseId && s.Sku == line.Sku, ct);
                var avail = stock?.Available ?? 0m;
                if (avail < need)
                    throw new DomainException("insufficient_wms_stock", $"SKU {line.Sku}: need {need}, WMS available {avail}.");
            }
        }

        db.OmsOrderStatusHistories.Add(o.Allocate(request.WarehouseId, guard.RequireUserId()));
        foreach (var line in o.Lines)
        {
            var need = line.Quantity - line.AllocatedQty;
            line.Allocate(need);
            db.OmsReservations.Add(InventoryReservation.Create(tid, request.WarehouseId, o.Id, line.Sku, line.Quantity, TimeSpan.FromHours(24), user.UserId));
            if (link is not null)
            {
                var stock = await db.TwsStocks.FirstOrDefaultAsync(s => s.TenantId == tid && s.WarehouseId == link.WmsWarehouseId && s.Sku == line.Sku, ct);
                stock?.Reserve(need, guard.RequireUserId());
            }
        }
        db.OmsOrderStatusHistories.Add(o.MarkProcessing(guard.RequireUserId()));
        await db.SaveChangesAsync(ct);
        return MapOrder(o);
    }

    public async Task<OrderDto> HoldOrderAsync(Guid id, HoldRequest request, CancellationToken ct = default)
    {
        guard.RequirePermission("OMS.ORDER.UPDATE", "OMS.ORDER.APPROVE");
        var o = await LoadOrder(id, ct, track: true);
        db.OmsOrderStatusHistories.Add(o.Hold(guard.RequireUserId(), request.Reason));
        await db.SaveChangesAsync(ct);
        return MapOrder(o);
    }

    public async Task<OrderDto> UnholdOrderAsync(Guid id, CancellationToken ct = default)
    {
        guard.RequirePermission("OMS.ORDER.UPDATE", "OMS.ORDER.APPROVE");
        var o = await LoadOrder(id, ct, track: true);
        db.OmsOrderStatusHistories.Add(o.Unhold(guard.RequireUserId()));
        await db.SaveChangesAsync(ct);
        return MapOrder(o);
    }

    public async Task<OrderDetailDto> GetOrderDetailAsync(Guid id, CancellationToken ct = default)
    {
        guard.RequirePermission("OMS.ORDER.VIEW");
        var tid = guard.RequireTenantId();
        var o = await LoadOrder(id, ct);
        var hist = await db.OmsOrderStatusHistories.AsNoTracking()
            .Where(h => h.OrderId == id)
            .OrderBy(h => h.CreatedAtUtc)
            .ToListAsync(ct);
        return new OrderDetailDto(
            MapOrder(o),
            hist.Select(h => new OrderHistoryDto(h.Status.ToString(), h.Note, h.ActorUserId, h.CreatedAtUtc)).ToList());
    }

    public async Task<OrderDto> ApplyPromoAsync(Guid id, ApplyPromoRequest request, CancellationToken ct = default)
    {
        guard.RequirePermission("OMS.ORDER.UPDATE", "OMS.ORDER.CREATE");
        var tid = guard.RequireTenantId();
        var o = await LoadOrder(id, ct, track: true);
        var code = request.PromotionCode.Trim().ToUpperInvariant();
        var promo = await db.TwsPromotions.FirstOrDefaultAsync(p => p.TenantId == tid && p.Code == code, ct)
            ?? throw new NotFoundException("Promotion", code);
        if (promo.Status.ToString() != "Active")
            throw new DomainException("promo_inactive", "Promotion is not active.");
        decimal discount = 0;
        if (promo.Mechanism.Contains("PERCENT", StringComparison.OrdinalIgnoreCase) && promo.Value is decimal pct)
            discount = Math.Round(o.Subtotal * (pct / 100m), 2);
        else if (promo.Value is decimal flat)
            discount = flat;
        o.ApplyDiscount(discount, guard.RequireUserId());
        promo.RecordUsage(guard.RequireUserId());
        await db.SaveChangesAsync(ct);
        return MapOrder(o);
    }

    public async Task<OrderDto> PushFromDmsAsync(PushDmsOrderRequest request, CancellationToken ct = default)
    {
        guard.RequirePermission("OMS.ORDER.CREATE", "DMS.ORDER.APPROVE");
        var tid = guard.RequireTenantId();
        var dms = await db.SalesOrders.Include(x => x.Lines)
            .FirstOrDefaultAsync(x => x.TenantId == tid && x.Id == request.DmsSalesOrderId, ct)
            ?? throw new NotFoundException("SalesOrder", request.DmsSalesOrderId);
        var external = dms.Id.ToString();
        var existing = await db.OmsOrders.Include(x => x.Lines)
            .FirstOrDefaultAsync(x => x.TenantId == tid && x.ExternalOrderId == external && x.Channel == "DMS", ct);
        if (existing is not null) return MapOrder(existing);

        var outlet = await db.Outlets.AsNoTracking().FirstOrDefaultAsync(x => x.Id == dms.OutletId, ct);
        var order = Order.Create(tid, $"OMS-{dms.OrderNumber}", outlet?.Name ?? dms.OrderNumber, "DMS",
            external, $"dms:{dms.Id}", outlet?.Address, user.UserId);
        if (outlet is not null) order.SetCustomer(outlet.Id, outlet.Name, user.UserId);
        foreach (var l in dms.Lines)
            order.AddLine(l.Sku, l.ProductName, l.Quantity, l.UnitPrice, user.UserId);
        db.OmsOrders.Add(order);
        await db.SaveChangesAsync(ct);
        return MapOrder(order);
    }

    public async Task<OrderDto> CancelOrderAsync(Guid id, CancellationToken ct = default)
    {
        guard.RequirePermission("OMS.ORDER.CANCEL");
        var o = await LoadOrder(id, ct, track: true);
        db.OmsOrderStatusHistories.Add(o.Cancel(guard.RequireUserId()));
        var reserves = await db.OmsReservations.Where(r => r.OrderId == id && !r.IsReleased).ToListAsync(ct);
        foreach (var r in reserves) r.Release(guard.RequireUserId());
        await db.SaveChangesAsync(ct);
        return MapOrder(o);
    }


    public async Task<PagedResult<FulfillmentDto>> ListFulfillmentsAsync(int page, int pageSize, CancellationToken ct = default)
    {
        guard.RequirePermission("OMS.FULFILLMENT.MANAGE", "OMS.FULFILLMENT.VIEW", "OMS.ORDER.VIEW", "OMS.PICKING.EXECUTE", "OMS.PACKING.EXECUTE");
        var tid = guard.RequireTenantId();
        page = Math.Max(1, page); pageSize = Math.Clamp(pageSize, 1, 100);
        var q = db.OmsFulfillments.AsNoTracking().Where(x => x.TenantId == tid);
        var total = await q.LongCountAsync(ct);
        var items = await q.OrderByDescending(x => x.CreatedAtUtc).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        var orderNos = await OrderLabels(tid, items.Select(x => x.OrderId), ct);
        var whNames = await OmsWhLabels(tid, items.Select(x => x.WarehouseId), ct);
        return new PagedResult<FulfillmentDto> {
            Items = items.Select(x => MapF(x, orderNos, whNames)).ToList(),
            Page = page, PageSize = pageSize, TotalCount = total };
    }

    public async Task<PagedResult<ReturnDto>> ListReturnsAsync(int page, int pageSize, CancellationToken ct = default)
    {
        guard.RequirePermission("OMS.RETURN.CREATE", "OMS.RETURN.APPROVE", "OMS.ORDER.VIEW", "OMS.REFUND.APPROVE");
        var tid = guard.RequireTenantId();
        page = Math.Max(1, page); pageSize = Math.Clamp(pageSize, 1, 100);
        var q = db.OmsReturns.AsNoTracking().Where(x => x.TenantId == tid);
        var total = await q.LongCountAsync(ct);
        var items = await q.OrderByDescending(x => x.CreatedAtUtc).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        var orderNos = await OrderLabels(tid, items.Select(x => x.OrderId), ct);
        return new PagedResult<ReturnDto> {
            Items = items.Select(x => MapR(x, orderNos)).ToList(),
            Page = page, PageSize = pageSize, TotalCount = total };
    }

    public async Task<FulfillmentDto> CreateFulfillmentAsync(CreateFulfillmentRequest request, CancellationToken ct = default)
    {
        guard.RequirePermission("OMS.FULFILLMENT.MANAGE", "OMS.FULFILLMENT.EXECUTE");
        var tid = guard.RequireTenantId();
        _ = await LoadOrder(request.OrderId, ct);
        var f = FulfillmentOrder.Create(tid, request.OrderId, request.WarehouseId, request.FulfillmentNumber, user.UserId);
        db.OmsFulfillments.Add(f);
        await db.SaveChangesAsync(ct);
        return MapF(f);
    }

    public async Task<FulfillmentDto> StartPickingAsync(Guid id, CancellationToken ct = default)
    {
        guard.RequirePermission("OMS.PICKING.EXECUTE", "OMS.FULFILLMENT.EXECUTE");
        var f = await LoadF(id, ct);
        f.StartPicking(guard.RequireUserId());
        await db.SaveChangesAsync(ct);
        return MapF(f);
    }

    public async Task<FulfillmentDto> CompletePickingAsync(Guid id, CancellationToken ct = default)
    {
        guard.RequirePermission("OMS.PICKING.EXECUTE");
        var f = await LoadF(id, ct);
        f.CompletePicking(guard.RequireUserId());
        await db.SaveChangesAsync(ct);
        return MapF(f);
    }

    public async Task<FulfillmentDto> StartPackingAsync(Guid id, CancellationToken ct = default)
    {
        guard.RequirePermission("OMS.PACKING.EXECUTE");
        var f = await LoadF(id, ct);
        f.StartPacking(guard.RequireUserId());
        await db.SaveChangesAsync(ct);
        return MapF(f);
    }

    public async Task<FulfillmentDto> CompletePackingAsync(Guid id, CancellationToken ct = default)
    {
        guard.RequirePermission("OMS.PACKING.EXECUTE");
        var f = await LoadF(id, ct);
        f.CompletePacking(guard.RequireUserId());
        var order = await LoadOrder(f.OrderId, ct, track: true);
        db.OmsOrderStatusHistories.Add(order.MarkFulfilled(guard.RequireUserId()));
        await db.SaveChangesAsync(ct);
        return MapF(f);
    }

    public async Task<ShipmentDto> CreateShipmentAsync(CreateShipmentRequest request, CancellationToken ct = default)
    {
        guard.RequirePermission("OMS.SHIPPING.MANAGE");
        var tid = guard.RequireTenantId();
        _ = await LoadOrder(request.OrderId, ct);
        var s = Shipment.Create(tid, request.OrderId, request.ShipmentNumber, request.Carrier, request.FulfillmentId, request.TrackingNumber, user.UserId);
        db.OmsShipments.Add(s);
        if (request.FulfillmentId is Guid fid)
        {
            var f = await LoadF(fid, ct);
            f.MarkShipped(guard.RequireUserId());
        }
        var order = await LoadOrder(request.OrderId, ct, track: true);
        db.OmsOrderStatusHistories.Add(order.MarkShipped(guard.RequireUserId()));
        await db.SaveChangesAsync(ct);
        return MapS(s);
    }

    public async Task<ShipmentDto> UpdateShipmentAsync(Guid id, UpdateShipmentStatusRequest request, CancellationToken ct = default)
    {
        guard.RequirePermission("OMS.SHIPPING.MANAGE", "OMS.DELIVERY.UPDATE_STATUS");
        var tid = guard.RequireTenantId();
        var s = await db.OmsShipments.FirstOrDefaultAsync(x => x.TenantId == tid && x.Id == id, ct)
            ?? throw new NotFoundException("Shipment", id);
        if (!Enum.TryParse<ShipmentStatus>(request.Status, true, out var st))
            throw new DomainException("invalid_status", "Invalid shipment status.");
        s.UpdateStatus(st, guard.RequireUserId(), request.PodNote);
        if (st == ShipmentStatus.Delivered)
        {
            var order = await LoadOrder(s.OrderId, ct, track: true);
            db.OmsOrderStatusHistories.Add(order.MarkDelivered(guard.RequireUserId()));
        }
        await db.SaveChangesAsync(ct);
        return MapS(s);
    }

    public async Task<PagedResult<ShipmentDto>> ListShipmentsAsync(int page, int pageSize, CancellationToken ct = default)
    {
        guard.RequirePermission("OMS.SHIPPING.MANAGE", "OMS.ORDER.VIEW");
        var tid = guard.RequireTenantId();
        page = Math.Max(1, page); pageSize = Math.Clamp(pageSize, 1, 100);
        var q = db.OmsShipments.AsNoTracking().Where(x => x.TenantId == tid);
        var total = await q.LongCountAsync(ct);
        var items = await q.OrderByDescending(x => x.CreatedAtUtc).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        var orderNos = await OrderLabels(tid, items.Select(x => x.OrderId), ct);
        return new PagedResult<ShipmentDto> {
            Items = items.Select(x => MapS(x, orderNos)).ToList(),
            Page = page, PageSize = pageSize, TotalCount = total };
    }

    public async Task<ReturnDto> CreateReturnAsync(CreateReturnRequest request, CancellationToken ct = default)
    {
        guard.RequirePermission("OMS.RETURN.CREATE");
        var tid = guard.RequireTenantId();
        _ = await LoadOrder(request.OrderId, ct);
        var r = OmsReturn.Create(tid, request.OrderId, request.ReturnNumber, request.Reason, request.Sku, request.Quantity, user.UserId);
        db.OmsReturns.Add(r);
        await db.SaveChangesAsync(ct);
        return MapR(r);
    }

    public async Task<ReturnDto> ApproveReturnAsync(Guid id, CancellationToken ct = default)
    {
        guard.RequirePermission("OMS.RETURN.APPROVE");
        var tid = guard.RequireTenantId();
        var r = await db.OmsReturns.FirstOrDefaultAsync(x => x.TenantId == tid && x.Id == id, ct)
            ?? throw new NotFoundException("Return", id);
        r.Approve(guard.RequireUserId());

        // X-T-003: restock into first active WMS site as GR draft (or linked WH from order)
        var order = await db.OmsOrders.AsNoTracking().FirstOrDefaultAsync(x => x.Id == r.OrderId, ct);
        Guid? wmsWh = null;
        if (order?.WarehouseId is Guid omsWh)
        {
            var link = await db.WarehouseLinks.AsNoTracking()
                .FirstOrDefaultAsync(x => x.TenantId == tid && x.OmsWarehouseId == omsWh, ct);
            wmsWh = link?.WmsWarehouseId;
        }
        wmsWh ??= await db.TwsWarehouses.AsNoTracking()
            .Where(x => x.TenantId == tid && x.IsActive).Select(x => (Guid?)x.Id).FirstOrDefaultAsync(ct);
        if (wmsWh is Guid whId && !string.Equals(r.Reason, "non_restock", StringComparison.OrdinalIgnoreCase))
        {
            var gr = GoodsReceipt.Create(tid, whId, $"GR-RTN-{r.ReturnNumber}", r.Sku, r.Quantity, actorId: user.UserId);
            db.TwsGoodsReceipts.Add(gr);
        }
        await db.SaveChangesAsync(ct);
        return MapR(r);
    }

    public async Task<ReturnDto> RefundReturnAsync(Guid id, RefundRequest request, CancellationToken ct = default)
    {
        guard.RequirePermission("OMS.REFUND.APPROVE");
        var tid = guard.RequireTenantId();
        var r = await db.OmsReturns.FirstOrDefaultAsync(x => x.TenantId == tid && x.Id == id, ct)
            ?? throw new NotFoundException("Return", id);
        r.Refund(request.Amount, guard.RequireUserId());
        await db.SaveChangesAsync(ct);
        return MapR(r);
    }

    public async Task<ExceptionDto> CreateExceptionAsync(CreateExceptionRequest request, CancellationToken ct = default)
    {
        guard.RequirePermission("OMS.EXCEPTION.MANAGE");
        var tid = guard.RequireTenantId();
        _ = await LoadOrder(request.OrderId, ct);
        var e = OrderExceptionCase.Create(tid, request.OrderId, request.Type, request.Title, request.Description, request.Priority, user.UserId);
        db.OmsExceptions.Add(e);
        await db.SaveChangesAsync(ct);
        return MapE(e);
    }

    public async Task<ExceptionDto> ResolveExceptionAsync(Guid id, CancellationToken ct = default)
    {
        guard.RequirePermission("OMS.EXCEPTION.MANAGE");
        var tid = guard.RequireTenantId();
        var e = await db.OmsExceptions.FirstOrDefaultAsync(x => x.TenantId == tid && x.Id == id, ct)
            ?? throw new NotFoundException("Exception", id);
        e.Resolve(guard.RequireUserId());
        await db.SaveChangesAsync(ct);
        return MapE(e);
    }

    public async Task<PagedResult<ExceptionDto>> ListExceptionsAsync(string? status, int page, int pageSize, CancellationToken ct = default)
    {
        guard.RequirePermission("OMS.EXCEPTION.MANAGE", "OMS.ORDER.VIEW");
        var tid = guard.RequireTenantId();
        page = Math.Max(1, page); pageSize = Math.Clamp(pageSize, 1, 100);
        var q = db.OmsExceptions.AsNoTracking().Where(x => x.TenantId == tid);
        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<ExceptionStatus>(status, true, out var st))
            q = q.Where(x => x.Status == st);
        var total = await q.LongCountAsync(ct);
        var items = await q.OrderBy(x => x.Priority).ThenByDescending(x => x.CreatedAtUtc).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        var orderNos = await OrderLabels(tid, items.Select(x => x.OrderId), ct);
        return new PagedResult<ExceptionDto> {
            Items = items.Select(x => MapE(x, orderNos)).ToList(),
            Page = page, PageSize = pageSize, TotalCount = total };
    }

    public async Task<WarehouseDto> CreateWarehouseAsync(CreateWarehouseRequest request, CancellationToken ct = default)
    {
        guard.RequirePermission("OMS.FULFILLMENT.MANAGE", "OMS.ORDER.ALLOCATE");
        var tid = guard.RequireTenantId();
        var w = WarehouseRef.Create(tid, request.Code, request.Name, request.Address, user.UserId);
        db.OmsWarehouses.Add(w);
        await db.SaveChangesAsync(ct);
        return new WarehouseDto(w.Id, w.Code, w.Name, w.Address, w.IsActive);
    }

    public async Task<IReadOnlyList<WarehouseDto>> ListWarehousesAsync(CancellationToken ct = default)
    {
        guard.RequirePermission("OMS.ORDER.VIEW", "OMS.ORDER.ALLOCATE", "OMS.FULFILLMENT.VIEW");
        var tid = guard.RequireTenantId();
        var items = await db.OmsWarehouses.AsNoTracking().Where(x => x.TenantId == tid && x.IsActive).OrderBy(x => x.Code).ToListAsync(ct);
        return items.Select(w => new WarehouseDto(w.Id, w.Code, w.Name, w.Address, w.IsActive)).ToList();
    }

    private async Task<Order> LoadOrder(Guid id, CancellationToken ct, bool track = false)
    {
        var tid = guard.RequireTenantId();
        IQueryable<Order> q = track ? db.OmsOrders.Include(x => x.Lines) : db.OmsOrders.AsNoTracking().Include(x => x.Lines);
        return await q.FirstOrDefaultAsync(x => x.TenantId == tid && x.Id == id, ct)
            ?? throw new NotFoundException("Order", id);
    }

    private async Task<FulfillmentOrder> LoadF(Guid id, CancellationToken ct)
    {
        var tid = guard.RequireTenantId();
        return await db.OmsFulfillments.FirstOrDefaultAsync(x => x.TenantId == tid && x.Id == id, ct)
            ?? throw new NotFoundException("Fulfillment", id);
    }

    private static OrderDto MapOrder(Order o, string? warehouseName = null) => new(
        o.Id, o.OrderNumber, o.Channel, o.CustomerName, o.ShippingAddress, o.Status.ToString(),
        o.Subtotal, o.Discount, o.Tax, o.ShippingFee, o.Total, o.Currency, o.WarehouseId,
        o.Lines.Select(l => new OrderLineDto(l.Sku, l.ProductName, l.Quantity, l.UnitPrice, l.LineAmount, l.AllocatedQty)).ToList(),
        warehouseName);
    private static FulfillmentDto MapF(FulfillmentOrder f, IReadOnlyDictionary<Guid, string>? orders = null, IReadOnlyDictionary<Guid, string>? whs = null) =>
        new(f.Id, f.OrderId, f.WarehouseId, f.FulfillmentNumber, f.Status.ToString(),
            Label(orders, f.OrderId), Label(whs, f.WarehouseId));
    private static ShipmentDto MapS(Shipment s, IReadOnlyDictionary<Guid, string>? orders = null) =>
        new(s.Id, s.OrderId, s.ShipmentNumber, s.Carrier, s.TrackingNumber, s.Status.ToString(), Label(orders, s.OrderId));
    private static ReturnDto MapR(OmsReturn r, IReadOnlyDictionary<Guid, string>? orders = null) =>
        new(r.Id, r.OrderId, r.ReturnNumber, r.Reason, r.Status.ToString(), r.Sku, r.Quantity, r.RefundAmount, Label(orders, r.OrderId));
    private static ExceptionDto MapE(OrderExceptionCase e, IReadOnlyDictionary<Guid, string>? orders = null) =>
        new(e.Id, e.OrderId, e.Type, e.Title, e.Status.ToString(), e.Priority, e.AssigneeUserId, Label(orders, e.OrderId));

    private static string? Label(IReadOnlyDictionary<Guid, string>? map, Guid id) =>
        map is not null && map.TryGetValue(id, out var v) ? v : null;

    private async Task<Dictionary<Guid, string>> OrderLabels(Guid tid, IEnumerable<Guid> ids, CancellationToken ct)
    {
        var list = ids.Distinct().ToList();
        if (list.Count == 0) return new();
        return await db.OmsOrders.AsNoTracking()
            .Where(x => x.TenantId == tid && list.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, x => x.OrderNumber + (string.IsNullOrEmpty(x.CustomerName) ? "" : " — " + x.CustomerName), ct);
    }

    private async Task<Dictionary<Guid, string>> OmsWhLabels(Guid tid, IEnumerable<Guid> ids, CancellationToken ct)
    {
        var list = ids.Distinct().ToList();
        if (list.Count == 0) return new();
        return await db.OmsWarehouses.AsNoTracking()
            .Where(x => x.TenantId == tid && list.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, x => x.Code + " — " + x.Name, ct);
    }
}
