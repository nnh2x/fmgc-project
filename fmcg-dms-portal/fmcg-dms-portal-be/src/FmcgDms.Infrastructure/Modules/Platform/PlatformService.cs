using FmcgDms.Application.Authorization;
using FmcgDms.Application.Common.Models;
using FmcgDms.Application.Interfaces;
using FmcgDms.Application.Modules.Platform;
using FmcgDms.Domain.Entities;
using FmcgDms.Domain.Exceptions;
using FmcgDms.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FmcgDms.Infrastructure.Modules.Platform;

public sealed class PlatformService(DmsDbContext db, IAuthorizationGuard guard, ICurrentUser user) : IPlatformService
{
    public async Task<IReadOnlyList<FeatureFlagDto>> ListFlagsAsync(CancellationToken ct = default)
    {
        guard.RequirePermission("FEATURE_FLAG.VIEW", "FEATURE_FLAG.MANAGE", "AUTHENTICATION.AUDIT.VIEW");
        var tid = guard.RequireTenantId();
        var items = await db.FeatureFlags.AsNoTracking().Where(x => x.TenantId == tid).OrderBy(x => x.FlagKey).ToListAsync(ct);
        return items.Select(f => new FeatureFlagDto(f.Id, f.FlagKey, f.Enabled, f.Description)).ToList();
    }

    public async Task<FeatureFlagDto> UpsertFlagAsync(UpsertFlagRequest r, CancellationToken ct = default)
    {
        guard.RequirePermission("FEATURE_FLAG.MANAGE");
        var tid = guard.RequireTenantId();
        var key = r.FlagKey.Trim().ToUpperInvariant();
        var f = await db.FeatureFlags.FirstOrDefaultAsync(x => x.TenantId == tid && x.FlagKey == key, ct);
        if (f is null)
        {
            f = FeatureFlag.Create(tid, key, r.Enabled, r.Description, user.UserId);
            db.FeatureFlags.Add(f);
        }
        else f.SetEnabled(r.Enabled, user.UserId);
        await db.SaveChangesAsync(ct);
        return new FeatureFlagDto(f.Id, f.FlagKey, f.Enabled, f.Description);
    }

    public async Task<bool> IsEnabledAsync(string flagKey, CancellationToken ct = default)
    {
        var tid = guard.RequireTenantId();
        var key = flagKey.Trim().ToUpperInvariant();
        var f = await db.FeatureFlags.AsNoTracking().FirstOrDefaultAsync(x => x.TenantId == tid && x.FlagKey == key, ct);
        return f?.Enabled == true;
    }

    public async Task<PagedResult<NotificationDto>> ListNotificationsAsync(int page, int pageSize, CancellationToken ct = default)
    {
        var tid = guard.RequireTenantId();
        var uid = guard.RequireUserId();
        page = Math.Max(1, page); pageSize = Math.Clamp(pageSize, 1, 100);
        var q = db.AppNotifications.AsNoTracking().Where(x => x.TenantId == tid && x.UserId == uid);
        var total = await q.LongCountAsync(ct);
        var items = await q.OrderByDescending(x => x.CreatedAtUtc).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        return new PagedResult<NotificationDto>
        {
            Items = items.Select(n => new NotificationDto(n.Id, n.Type, n.Title, n.Body, n.Link, n.IsRead, n.CreatedAtUtc)).ToList(),
            Page = page, PageSize = pageSize, TotalCount = total
        };
    }

    public async Task<NotificationDto> CreateNotificationAsync(CreateNotificationRequest r, CancellationToken ct = default)
    {
        var tid = guard.RequireTenantId();
        var n = AppNotification.Create(tid, r.UserId, r.Type, r.Title, r.Body, r.Link, user.UserId);
        db.AppNotifications.Add(n);
        await db.SaveChangesAsync(ct);
        return new NotificationDto(n.Id, n.Type, n.Title, n.Body, n.Link, n.IsRead, n.CreatedAtUtc);
    }

    public async Task MarkNotificationReadAsync(Guid id, CancellationToken ct = default)
    {
        var tid = guard.RequireTenantId();
        var uid = guard.RequireUserId();
        var n = await db.AppNotifications.FirstOrDefaultAsync(x => x.TenantId == tid && x.UserId == uid && x.Id == id, ct)
            ?? throw new NotFoundException("Notification", id);
        n.MarkRead(uid);
        await db.SaveChangesAsync(ct);
    }

    public async Task<int> UnreadCountAsync(CancellationToken ct = default)
    {
        var tid = guard.RequireTenantId();
        var uid = guard.RequireUserId();
        return await db.AppNotifications.CountAsync(x => x.TenantId == tid && x.UserId == uid && !x.IsRead, ct);
    }

    public async Task<ImportResultDto> ImportOutletsCsvAsync(string csv, CancellationToken ct = default)
    {
        guard.RequirePermission("MASTER.IMPORT", "DMS.OUTLET.CREATE");
        var tid = guard.RequireTenantId();
        var lines = csv.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var errors = new List<string>();
        var ok = 0;
        foreach (var (line, i) in lines.Select((l, i) => (l, i + 1)))
        {
            if (i == 1 && line.Contains("code", StringComparison.OrdinalIgnoreCase)) continue;
            var parts = line.Split(',');
            if (parts.Length < 3) { errors.Add($"row {i}: need distributorId,code,name"); continue; }
            try
            {
                var distId = Guid.Parse(parts[0].Trim());
                var code = parts[1].Trim();
                var name = parts[2].Trim();
                if (await db.Outlets.AnyAsync(x => x.TenantId == tid && x.Code == code.ToUpperInvariant(), ct))
                { errors.Add($"row {i}: duplicate code {code}"); continue; }
                db.Outlets.Add(Outlet.Create(tid, distId, code, name, actorId: user.UserId));
                ok++;
            }
            catch (Exception ex) { errors.Add($"row {i}: {ex.Message}"); }
        }
        await db.SaveChangesAsync(ct);
        return new ImportResultDto(ok, errors.Count, errors);
    }

    public async Task<ImportResultDto> ImportDistributorsCsvAsync(string csv, CancellationToken ct = default)
    {
        guard.RequirePermission("MASTER.IMPORT", "DMS.DISTRIBUTOR.CREATE");
        var tid = guard.RequireTenantId();
        var lines = csv.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var errors = new List<string>();
        var ok = 0;
        foreach (var (line, i) in lines.Select((l, i) => (l, i + 1)))
        {
            if (i == 1 && line.Contains("code", StringComparison.OrdinalIgnoreCase)) continue;
            var parts = line.Split(',');
            if (parts.Length < 2) { errors.Add($"row {i}: need code,name"); continue; }
            try
            {
                var code = parts[0].Trim();
                var name = parts[1].Trim();
                var region = parts.Length > 2 ? parts[2].Trim() : null;
                if (await db.Distributors.AnyAsync(x => x.TenantId == tid && x.Code == code.ToUpperInvariant(), ct))
                { errors.Add($"row {i}: duplicate {code}"); continue; }
                db.Distributors.Add(Distributor.Create(tid, code, name, regionCode: region, actorId: user.UserId));
                ok++;
            }
            catch (Exception ex) { errors.Add($"row {i}: {ex.Message}"); }
        }
        await db.SaveChangesAsync(ct);
        return new ImportResultDto(ok, errors.Count, errors);
    }
}

public sealed class WmsAdvancedService(DmsDbContext db, IAuthorizationGuard guard, ICurrentUser user) : IWmsAdvancedService
{
    public async Task<PagedResult<CycleCountDto>> ListCycleCountsAsync(int page, int pageSize, CancellationToken ct = default)
    {
        guard.RequirePermission("WAREHOUSE.CYCLE_COUNT.EXECUTE", "WAREHOUSE.INVENTORY.VIEW");
        var tid = guard.RequireTenantId();
        page = Math.Max(1, page); pageSize = Math.Clamp(pageSize, 1, 100);
        var q = db.CycleCounts.AsNoTracking().Where(x => x.TenantId == tid);
        var total = await q.LongCountAsync(ct);
        var items = await q.OrderByDescending(x => x.CreatedAtUtc).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        var wh = await WmsWhLabels(tid, items.Select(x => x.WarehouseId), ct);
        return new PagedResult<CycleCountDto>
        {
            Items = items.Select(c => MapCc(c, wh)).ToList(), Page = page, PageSize = pageSize, TotalCount = total
        };
    }

    public async Task<CycleCountDto> CreateCycleCountAsync(CreateCycleCountRequest r, CancellationToken ct = default)
    {
        guard.RequirePermission("WAREHOUSE.CYCLE_COUNT.EXECUTE");
        var tid = guard.RequireTenantId();
        var sku = r.Sku.Trim().ToUpperInvariant();
        var stock = await db.TwsStocks.AsNoTracking()
            .FirstOrDefaultAsync(x => x.TenantId == tid && x.WarehouseId == r.WarehouseId && x.Sku == sku, ct);
        var system = stock?.OnHand ?? 0;
        var c = CycleCount.Create(tid, r.WarehouseId, r.DocumentNo, sku, system, user.UserId);
        db.CycleCounts.Add(c);
        await db.SaveChangesAsync(ct);
        return MapCc(c);
    }

    public async Task<CycleCountDto> EnterCountAsync(Guid id, EnterCountRequest r, CancellationToken ct = default)
    {
        guard.RequirePermission("WAREHOUSE.CYCLE_COUNT.EXECUTE");
        var tid = guard.RequireTenantId();
        var c = await db.CycleCounts.FirstOrDefaultAsync(x => x.TenantId == tid && x.Id == id, ct)
            ?? throw new NotFoundException("CycleCount", id);
        c.EnterCount(r.CountedQty, guard.RequireUserId());
        await db.SaveChangesAsync(ct);
        return MapCc(c);
    }

    public async Task<CycleCountDto> PostCycleCountAsync(Guid id, CancellationToken ct = default)
    {
        guard.RequirePermission("WAREHOUSE.CYCLE_COUNT.EXECUTE");
        var tid = guard.RequireTenantId();
        var c = await db.CycleCounts.FirstOrDefaultAsync(x => x.TenantId == tid && x.Id == id, ct)
            ?? throw new NotFoundException("CycleCount", id);
        var variance = c.Post(guard.RequireUserId());
        var stock = await db.TwsStocks.FirstOrDefaultAsync(x => x.TenantId == tid && x.WarehouseId == c.WarehouseId && x.Sku == c.Sku, ct);
        if (stock is null)
        {
            stock = WhStock.Create(tid, c.WarehouseId, c.Sku, c.Sku, c.CountedQty ?? 0, actorId: user.UserId);
            db.TwsStocks.Add(stock);
        }
        else stock.Adjust(variance, guard.RequireUserId());
        db.StockMovements.Add(StockMovement.Create(tid, c.WarehouseId, c.Sku, "CYCLE", variance, c.DocumentNo, "cycle_count_post", user.UserId));
        await db.SaveChangesAsync(ct);
        return MapCc(c);
    }

    public async Task<PagedResult<StockMovementDto>> ListMovementsAsync(Guid? warehouseId, int page, int pageSize, CancellationToken ct = default)
    {
        guard.RequirePermission("WAREHOUSE.INVENTORY.VIEW");
        var tid = guard.RequireTenantId();
        page = Math.Max(1, page); pageSize = Math.Clamp(pageSize, 1, 100);
        var q = db.StockMovements.AsNoTracking().Where(x => x.TenantId == tid);
        if (warehouseId.HasValue) q = q.Where(x => x.WarehouseId == warehouseId);
        var total = await q.LongCountAsync(ct);
        var items = await q.OrderByDescending(x => x.CreatedAtUtc).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        return new PagedResult<StockMovementDto>
        {
            Items = await MapMovements(tid, items, ct),
            Page = page, PageSize = pageSize, TotalCount = total
        };
    }

    public async Task<WmsDashboardDto> DashboardAsync(CancellationToken ct = default)
    {
        guard.RequirePermission("WAREHOUSE.REPORT.VIEW", "WAREHOUSE.INVENTORY.VIEW");
        var tid = guard.RequireTenantId();
        var wh = await db.TwsWarehouses.CountAsync(x => x.TenantId == tid && x.IsActive, ct);
        var draftGr = await db.TwsGoodsReceipts.CountAsync(x => x.TenantId == tid && x.Status == StockDocStatus.Draft, ct);
        var pendingTf = await db.TwsTransfers.CountAsync(x => x.TenantId == tid && x.Status == StockDocStatus.Draft, ct);
        var stocks = await db.TwsStocks.AsNoTracking().Where(x => x.TenantId == tid).ToListAsync(ct);
        var low = stocks.Count(s => s.Available < 10);
        var totalOn = stocks.Sum(s => s.OnHand);
        return new WmsDashboardDto(wh, draftGr, pendingTf, low, totalOn);
    }

    public async Task<WarehouseLinkDto> LinkWarehousesAsync(CreateWarehouseLinkRequest r, CancellationToken ct = default)
    {
        guard.RequirePermission("WAREHOUSE.WAREHOUSE.MANAGE", "OMS.FULFILLMENT.MANAGE");
        var tid = guard.RequireTenantId();
        var existing = await db.WarehouseLinks.FirstOrDefaultAsync(x => x.TenantId == tid && x.OmsWarehouseId == r.OmsWarehouseId, ct);
        if (existing is not null) return await MapLink(tid, existing, ct);
        var link = WarehouseLink.Create(tid, r.OmsWarehouseId, r.WmsWarehouseId, user.UserId);
        db.WarehouseLinks.Add(link);
        await db.SaveChangesAsync(ct);
        return await MapLink(tid, link, ct);
    }

    public async Task<IReadOnlyList<WarehouseLinkDto>> ListLinksAsync(CancellationToken ct = default)
    {
        var tid = guard.RequireTenantId();
        var items = await db.WarehouseLinks.AsNoTracking().Where(x => x.TenantId == tid).ToListAsync(ct);
        var oms = await OmsWhLabels(tid, items.Select(x => x.OmsWarehouseId), ct);
        var wms = await WmsWhLabels(tid, items.Select(x => x.WmsWarehouseId), ct);
        return items.Select(x => new WarehouseLinkDto(x.Id, x.OmsWarehouseId, x.WmsWarehouseId,
            Label(oms, x.OmsWarehouseId), Label(wms, x.WmsWarehouseId))).ToList();
    }

    private static CycleCountDto MapCc(CycleCount c, IReadOnlyDictionary<Guid, string>? wh = null) =>
        new(c.Id, c.WarehouseId, c.DocumentNo, c.Sku, c.SystemQty, c.CountedQty, c.Status, Label(wh, c.WarehouseId));

    private async Task<List<StockMovementDto>> MapMovements(Guid tid, List<StockMovement> items, CancellationToken ct)
    {
        var wh = await WmsWhLabels(tid, items.Select(x => x.WarehouseId), ct);
        return items.Select(m => new StockMovementDto(m.Id, m.WarehouseId, m.Sku, m.MovementType, m.Quantity, m.Reference, m.Reason, m.CreatedAtUtc, Label(wh, m.WarehouseId))).ToList();
    }

    private async Task<WarehouseLinkDto> MapLink(Guid tid, WarehouseLink x, CancellationToken ct)
    {
        var oms = await OmsWhLabels(tid, new[] { x.OmsWarehouseId }, ct);
        var wms = await WmsWhLabels(tid, new[] { x.WmsWarehouseId }, ct);
        return new WarehouseLinkDto(x.Id, x.OmsWarehouseId, x.WmsWarehouseId, Label(oms, x.OmsWarehouseId), Label(wms, x.WmsWarehouseId));
    }

    private static string? Label(IReadOnlyDictionary<Guid, string>? map, Guid id) =>
        map is not null && map.TryGetValue(id, out var v) ? v : null;

    private async Task<Dictionary<Guid, string>> WmsWhLabels(Guid tid, IEnumerable<Guid> ids, CancellationToken ct)
    {
        var list = ids.Distinct().ToList();
        if (list.Count == 0) return new();
        return await db.TwsWarehouses.AsNoTracking()
            .Where(x => x.TenantId == tid && list.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, x => x.Code + " — " + x.Name, ct);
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
