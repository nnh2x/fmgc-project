using FmcgDms.Application.Authorization;
using FmcgDms.Application.Common.Models;
using FmcgDms.Application.Interfaces;
using FmcgDms.Application.Modules.Wms;
using FmcgDms.Domain.Entities;
using FmcgDms.Domain.Exceptions;
using FmcgDms.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FmcgDms.Infrastructure.Modules.Wms;

public sealed class WmsService(DmsDbContext db, IAuthorizationGuard guard, ICurrentUser user) : IWmsService
{
    public async Task<WarehouseDto> CreateWarehouseAsync(CreateWarehouseRequest r, CancellationToken ct = default)
    {
        guard.RequirePermission("WAREHOUSE.WAREHOUSE.MANAGE");
        var w = WhSite.Create(guard.RequireTenantId(), r.Code, r.Name, r.Address, user.UserId);
        db.TwsWarehouses.Add(w);
        await db.SaveChangesAsync(ct);
        return new WarehouseDto(w.Id, w.Code, w.Name, w.Address);
    }

    public async Task<IReadOnlyList<WarehouseDto>> ListWarehousesAsync(CancellationToken ct = default)
    {
        guard.RequirePermission("WAREHOUSE.WAREHOUSE.VIEW", "WAREHOUSE.INVENTORY.VIEW");
        var tid = guard.RequireTenantId();
        var items = await db.TwsWarehouses.AsNoTracking()
            .Where(x => x.TenantId == tid && x.IsActive)
            .OrderBy(x => x.Code)
            .ToListAsync(ct);
        return items.Select(w => new WarehouseDto(w.Id, w.Code, w.Name, w.Address)).ToList();
    }


    public async Task<PagedResult<LocationDto>> ListLocationsAsync(Guid? warehouseId, int page, int pageSize, CancellationToken ct = default)
    {
        guard.RequirePermission("WAREHOUSE.LOCATION.MANAGE", "WAREHOUSE.WAREHOUSE.VIEW", "WAREHOUSE.INVENTORY.VIEW");
        var tid = guard.RequireTenantId();
        page = Math.Max(1, page); pageSize = Math.Clamp(pageSize, 1, 100);
        var q = db.TwsLocations.AsNoTracking().Where(x => x.TenantId == tid);
        if (warehouseId.HasValue) q = q.Where(x => x.WarehouseId == warehouseId);
        var total = await q.LongCountAsync(ct);
        var items = await q.OrderBy(x => x.Code).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        var wh = await WhLabels(tid, items.Select(x => x.WarehouseId), ct);
        return new PagedResult<LocationDto>
        {
            Items = items.Select(l => new LocationDto(l.Id, l.WarehouseId, l.Code, l.Type, Label(wh, l.WarehouseId))).ToList(),
            Page = page, PageSize = pageSize, TotalCount = total
        };
    }

    public async Task<LocationDto> CreateLocationAsync(CreateLocationRequest r, CancellationToken ct = default)
    {
        guard.RequirePermission("WAREHOUSE.LOCATION.MANAGE");
        var l = WhLocation.Create(guard.RequireTenantId(), r.WarehouseId, r.Code, r.Type, user.UserId);
        db.TwsLocations.Add(l);
        await db.SaveChangesAsync(ct);
        return new LocationDto(l.Id, l.WarehouseId, l.Code, l.Type);
    }

    public async Task<StockDto> UpsertStockAsync(UpsertStockRequest r, CancellationToken ct = default)
    {
        guard.RequirePermission("WAREHOUSE.INVENTORY.ADJUST");
        var tid = guard.RequireTenantId();
        var sku = r.Sku.Trim().ToUpperInvariant();
        var s = await db.TwsStocks.FirstOrDefaultAsync(
            x => x.TenantId == tid && x.WarehouseId == r.WarehouseId && x.Sku == sku && x.Lot == r.Lot, ct);
        if (s is null)
        {
            s = WhStock.Create(tid, r.WarehouseId, r.Sku, r.ProductName, r.OnHand, r.LocationId, r.Lot, user.UserId);
            db.TwsStocks.Add(s);
        }
        else
        {
            s.Adjust(r.OnHand - s.OnHand, guard.RequireUserId());
        }

        await db.SaveChangesAsync(ct);
        return MapSt(s);
    }

    public async Task<PagedResult<StockDto>> ListStockAsync(Guid? warehouseId, int page, int pageSize, CancellationToken ct = default)
    {
        guard.RequirePermission("WAREHOUSE.INVENTORY.VIEW");
        var tid = guard.RequireTenantId();
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var q = db.TwsStocks.AsNoTracking().Where(x => x.TenantId == tid);
        if (warehouseId.HasValue) q = q.Where(x => x.WarehouseId == warehouseId);
        var total = await q.LongCountAsync(ct);
        var items = await q.OrderBy(x => x.Sku).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        var wh = await WhLabels(tid, items.Select(x => x.WarehouseId), ct);
        return new PagedResult<StockDto>
        {
            Items = items.Select(s => MapSt(s, wh)).ToList(),
            Page = page,
            PageSize = pageSize,
            TotalCount = total
        };
    }


    public async Task<PagedResult<ReceiptDto>> ListReceiptsAsync(int page, int pageSize, CancellationToken ct = default)
    {
        guard.RequirePermission("WAREHOUSE.GOODS_RECEIPT.CREATE", "WAREHOUSE.GOODS_RECEIPT.CONFIRM", "WAREHOUSE.INVENTORY.VIEW");
        var tid = guard.RequireTenantId();
        page = Math.Max(1, page); pageSize = Math.Clamp(pageSize, 1, 100);
        var q = db.TwsGoodsReceipts.AsNoTracking().Where(x => x.TenantId == tid);
        var total = await q.LongCountAsync(ct);
        var items = await q.OrderByDescending(x => x.CreatedAtUtc).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        var wh = await WhLabels(tid, items.Select(x => x.WarehouseId), ct);
        return new PagedResult<ReceiptDto>
        {
            Items = items.Select(g => new ReceiptDto(g.Id, g.WarehouseId, g.DocumentNo, g.Sku, g.Quantity, g.Status.ToString(), Label(wh, g.WarehouseId))).ToList(),
            Page = page, PageSize = pageSize, TotalCount = total
        };
    }

    public async Task<PagedResult<TransferDto>> ListTransfersAsync(int page, int pageSize, CancellationToken ct = default)
    {
        guard.RequirePermission("WAREHOUSE.TRANSFER.CREATE", "WAREHOUSE.TRANSFER.APPROVE", "WAREHOUSE.INVENTORY.VIEW");
        var tid = guard.RequireTenantId();
        page = Math.Max(1, page); pageSize = Math.Clamp(pageSize, 1, 100);
        var q = db.TwsTransfers.AsNoTracking().Where(x => x.TenantId == tid);
        var total = await q.LongCountAsync(ct);
        var items = await q.OrderByDescending(x => x.CreatedAtUtc).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        var whIds = items.Select(x => x.FromWarehouseId).Concat(items.Select(x => x.ToWarehouseId));
        var wh = await WhLabels(tid, whIds, ct);
        return new PagedResult<TransferDto>
        {
            Items = items.Select(x => new TransferDto(x.Id, x.FromWarehouseId, x.ToWarehouseId, x.DocumentNo, x.Sku, x.Quantity, x.Status.ToString(),
                Label(wh, x.FromWarehouseId), Label(wh, x.ToWarehouseId))).ToList(),
            Page = page, PageSize = pageSize, TotalCount = total
        };
    }

    public async Task<ReceiptDto> CreateReceiptAsync(CreateReceiptRequest r, CancellationToken ct = default)
    {
        guard.RequirePermission("WAREHOUSE.GOODS_RECEIPT.CREATE");
        var g = GoodsReceipt.Create(guard.RequireTenantId(), r.WarehouseId, r.DocumentNo, r.Sku, r.Quantity, r.Lot, user.UserId);
        db.TwsGoodsReceipts.Add(g);
        await db.SaveChangesAsync(ct);
        return new ReceiptDto(g.Id, g.WarehouseId, g.DocumentNo, g.Sku, g.Quantity, g.Status.ToString());
    }

    public async Task<ReceiptDto> ConfirmReceiptAsync(Guid id, CancellationToken ct = default)
    {
        guard.RequirePermission("WAREHOUSE.GOODS_RECEIPT.CONFIRM");
        var tid = guard.RequireTenantId();
        var g = await db.TwsGoodsReceipts.FirstOrDefaultAsync(x => x.TenantId == tid && x.Id == id, ct)
            ?? throw new NotFoundException("GoodsReceipt", id);
        g.Confirm(guard.RequireUserId());
        var stock = await db.TwsStocks.FirstOrDefaultAsync(
            x => x.TenantId == tid && x.WarehouseId == g.WarehouseId && x.Sku == g.Sku && x.Lot == g.Lot, ct);
        if (stock is null)
        {
            stock = WhStock.Create(tid, g.WarehouseId, g.Sku, g.Sku, g.Quantity, lot: g.Lot, actorId: user.UserId);
            db.TwsStocks.Add(stock);
        }
        else
        {
            stock.Adjust(g.Quantity, guard.RequireUserId());
        }

        db.StockMovements.Add(StockMovement.Create(tid, g.WarehouseId, g.Sku, "GR", g.Quantity, g.DocumentNo, "goods_receipt_confirm", user.UserId));
        await db.SaveChangesAsync(ct);
        return new ReceiptDto(g.Id, g.WarehouseId, g.DocumentNo, g.Sku, g.Quantity, g.Status.ToString());
    }

    public async Task<TransferDto> CreateTransferAsync(CreateTransferRequest r, CancellationToken ct = default)
    {
        guard.RequirePermission("WAREHOUSE.TRANSFER.CREATE");
        var t = StockTransfer.Create(guard.RequireTenantId(), r.FromWarehouseId, r.ToWarehouseId, r.DocumentNo, r.Sku, r.Quantity, user.UserId);
        db.TwsTransfers.Add(t);
        await db.SaveChangesAsync(ct);
        return new TransferDto(t.Id, t.FromWarehouseId, t.ToWarehouseId, t.DocumentNo, t.Sku, t.Quantity, t.Status.ToString());
    }

    public async Task<TransferDto> ApproveTransferAsync(Guid id, CancellationToken ct = default)
    {
        guard.RequirePermission("WAREHOUSE.TRANSFER.APPROVE");
        var tid = guard.RequireTenantId();
        var t = await db.TwsTransfers.FirstOrDefaultAsync(x => x.TenantId == tid && x.Id == id, ct)
            ?? throw new NotFoundException("Transfer", id);
        t.Approve(guard.RequireUserId());
        var from = await db.TwsStocks.FirstOrDefaultAsync(x => x.TenantId == tid && x.WarehouseId == t.FromWarehouseId && x.Sku == t.Sku, ct)
            ?? throw new DomainException("no_stock", "Source stock missing.");
        from.Adjust(-t.Quantity, guard.RequireUserId());
        var to = await db.TwsStocks.FirstOrDefaultAsync(x => x.TenantId == tid && x.WarehouseId == t.ToWarehouseId && x.Sku == t.Sku, ct);
        if (to is null)
        {
            to = WhStock.Create(tid, t.ToWarehouseId, t.Sku, t.Sku, t.Quantity, actorId: user.UserId);
            db.TwsStocks.Add(to);
        }
        else
        {
            to.Adjust(t.Quantity, guard.RequireUserId());
        }

        db.StockMovements.Add(StockMovement.Create(tid, t.FromWarehouseId, t.Sku, "TRANSFER_OUT", -t.Quantity, t.DocumentNo, null, user.UserId));
        db.StockMovements.Add(StockMovement.Create(tid, t.ToWarehouseId, t.Sku, "TRANSFER_IN", t.Quantity, t.DocumentNo, null, user.UserId));
        await db.SaveChangesAsync(ct);
        return new TransferDto(t.Id, t.FromWarehouseId, t.ToWarehouseId, t.DocumentNo, t.Sku, t.Quantity, t.Status.ToString());
    }

    private static StockDto MapSt(WhStock s, IReadOnlyDictionary<Guid, string>? wh = null) =>
        new(s.Id, s.WarehouseId, s.Sku, s.ProductName, s.OnHand, s.Reserved, s.Available, s.Lot, Label(wh, s.WarehouseId));

    private static string? Label(IReadOnlyDictionary<Guid, string>? map, Guid id) =>
        map is not null && map.TryGetValue(id, out var v) ? v : null;

    private async Task<Dictionary<Guid, string>> WhLabels(Guid tid, IEnumerable<Guid> ids, CancellationToken ct)
    {
        var list = ids.Distinct().ToList();
        if (list.Count == 0) return new();
        return await db.TwsWarehouses.AsNoTracking()
            .Where(x => x.TenantId == tid && list.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, x => x.Code + " — " + x.Name, ct);
    }
}
