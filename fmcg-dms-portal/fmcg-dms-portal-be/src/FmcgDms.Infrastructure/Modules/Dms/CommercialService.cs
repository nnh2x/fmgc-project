using FmcgDms.Application.Authorization;
using FmcgDms.Application.Common.Models;
using FmcgDms.Application.Modules.Dms.Commercial;
using FmcgDms.Application.Interfaces;
using FmcgDms.Domain.Authorization;
using FmcgDms.Domain.Entities;
using FmcgDms.Domain.Exceptions;
using FmcgDms.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FmcgDms.Infrastructure.Modules.Dms;

public sealed class CommercialService(
    DmsDbContext db,
    IAuthorizationGuard guard,
    IDataScopeService scopes,
    ICurrentUser currentUser,
    IAuditService audit) : ICommercialService
{
    public async Task<PagedResult<SellTxnDto>> ListSellAsync(string? direction, Guid? distributorId, int page, int pageSize, CancellationToken ct = default)
    {
        guard.RequirePermission(DmsPermissionCatalog.ReportView, DmsPermissionCatalog.SalesOrderView, "DMS.SELL_IN.VIEW", "DMS.SELL_OUT.VIEW");
        var tenantId = guard.RequireTenantId();
        var scope = await scopes.GetEffectiveScopesAsync(ct);
        page = Math.Max(1, page); pageSize = Math.Clamp(pageSize, 1, 100);
        var q = db.SellTransactions.AsNoTracking().Where(x => x.TenantId == tenantId);
        if (!string.IsNullOrWhiteSpace(direction) && Enum.TryParse<SellDirection>(direction, true, out var dir))
            q = q.Where(x => x.Direction == dir);
        if (distributorId.HasValue) q = q.Where(x => x.DistributorId == distributorId);
        if (!scope.IsUnrestricted && scope.DistributorIds.Count > 0)
            q = q.Where(x => scope.DistributorIds.Contains(x.DistributorId));
        var total = await q.LongCountAsync(ct);
        var items = await q.OrderByDescending(x => x.DocumentDateUtc).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        var labels = await LoadDistOutletLabels(tenantId, items.Select(x => x.DistributorId), items.Select(x => x.OutletId), ct);
        return new PagedResult<SellTxnDto> {
            Items = items.Select(x => MapSell(x, labels.dists, labels.outlets)).ToList(),
            Page = page, PageSize = pageSize, TotalCount = total };
    }

    public async Task<SellTxnDto> CreateSellAsync(CreateSellTxnRequest request, CancellationToken ct = default)
    {
        guard.RequirePermission(DmsPermissionCatalog.SalesOrderCreate, "DMS.SELL_IN.VIEW", "DMS.SELL_OUT.VIEW", DmsPermissionCatalog.InventoryAdjust);
        var tenantId = guard.RequireTenantId();
        await scopes.EnsureDistributorAccessAsync(request.DistributorId, ct);
        if (!Enum.TryParse<SellDirection>(request.Direction, true, out var dir))
            throw new DomainException("invalid_direction", "Direction must be SellIn or SellOut.");
        var entity = SellTransaction.Create(
            tenantId, request.DistributorId, dir, request.DocumentNo, request.DocumentDateUtc,
            request.Sku, request.ProductName, request.Quantity, request.OutletId, request.Uom ?? "EA",
            request.UnitPrice, request.Source, request.ExternalRef, currentUser.UserId);
        db.SellTransactions.Add(entity);
        await db.SaveChangesAsync(ct);
        await audit.WriteAsync("sell.create", "SellTransaction", entity.Id.ToString(), new { entity.Direction, entity.DocumentNo }, ct);
        return MapSell(entity);
    }

    public async Task<PagedResult<SalesTargetDto>> ListTargetsAsync(string? period, Guid? distributorId, int page, int pageSize, CancellationToken ct = default)
    {
        guard.RequirePermission("DMS.TARGET.VIEW", "DMS.TARGET.MANAGE", DmsPermissionCatalog.ReportView);
        var tenantId = guard.RequireTenantId();
        var scope = await scopes.GetEffectiveScopesAsync(ct);
        page = Math.Max(1, page); pageSize = Math.Clamp(pageSize, 1, 100);
        var q = db.SalesTargets.AsNoTracking().Where(x => x.TenantId == tenantId);
        if (!string.IsNullOrWhiteSpace(period)) q = q.Where(x => x.Period == period.Trim().ToUpperInvariant());
        if (distributorId.HasValue) q = q.Where(x => x.DistributorId == distributorId);
        if (!scope.IsUnrestricted && scope.DistributorIds.Count > 0)
            q = q.Where(x => x.DistributorId == null || scope.DistributorIds.Contains(x.DistributorId.Value));
        var total = await q.LongCountAsync(ct);
        var items = await q.OrderByDescending(x => x.Period).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        var dLabels = await DistLabels(tenantId, items.Select(x => x.DistributorId), ct);
        return new PagedResult<SalesTargetDto> { Items = items.Select(x => MapTarget(x, dLabels)).ToList(), Page = page, PageSize = pageSize, TotalCount = total };
    }

    public async Task<SalesTargetDto> CreateTargetAsync(CreateSalesTargetRequest request, CancellationToken ct = default)
    {
        guard.RequirePermission("DMS.TARGET.MANAGE");
        var tenantId = guard.RequireTenantId();
        if (request.DistributorId.HasValue)
            await scopes.EnsureDistributorAccessAsync(request.DistributorId.Value, ct);
        var entity = SalesTarget.Create(tenantId, request.Period, request.TargetValue, request.Metric,
            request.DistributorId, request.SalesRepUserId, request.SkuOrCategory, currentUser.UserId);
        db.SalesTargets.Add(entity);
        await db.SaveChangesAsync(ct);
        await audit.WriteAsync("target.create", "SalesTarget", entity.Id.ToString(), new { entity.Period }, ct);
        return MapTarget(entity);
    }

    public async Task<SalesTargetDto> SetTargetActualAsync(Guid id, SetActualRequest request, CancellationToken ct = default)
    {
        guard.RequirePermission("DMS.TARGET.MANAGE");
        var tenantId = guard.RequireTenantId();
        var entity = await db.SalesTargets.FirstOrDefaultAsync(x => x.TenantId == tenantId && x.Id == id, ct)
            ?? throw new NotFoundException("SalesTarget", id);
        if (entity.DistributorId.HasValue)
            await scopes.EnsureDistributorAccessAsync(entity.DistributorId.Value, ct);
        entity.SetActual(request.ActualValue, currentUser.UserId);
        await db.SaveChangesAsync(ct);
        return MapTarget(entity);
    }

    public async Task<CreditLimitDto?> GetCreditAsync(Guid distributorId, CancellationToken ct = default)
    {
        guard.RequirePermission("DMS.CREDIT.VIEW", "DMS.CREDIT.MANAGE");
        var tenantId = guard.RequireTenantId();
        await scopes.EnsureDistributorAccessAsync(distributorId, ct);
        var c = await db.CreditLimits.AsNoTracking()
            .FirstOrDefaultAsync(x => x.TenantId == tenantId && x.DistributorId == distributorId, ct);
        if (c is null) return null;
        var d = await DistLabels(tenantId, new Guid?[] { distributorId }, ct);
        return MapCredit(c, d);
    }

    public async Task<PagedResult<CreditLimitDto>> ListCreditsAsync(Guid? distributorId, int page, int pageSize, CancellationToken ct = default)
    {
        guard.RequirePermission("DMS.CREDIT.VIEW", "DMS.CREDIT.MANAGE", DmsPermissionCatalog.ReportView);
        var tenantId = guard.RequireTenantId();
        var scope = await scopes.GetEffectiveScopesAsync(ct);
        page = Math.Max(1, page); pageSize = Math.Clamp(pageSize, 1, 100);
        var q = db.CreditLimits.AsNoTracking().Where(x => x.TenantId == tenantId);
        if (distributorId.HasValue) q = q.Where(x => x.DistributorId == distributorId);
        if (!scope.IsUnrestricted && scope.DistributorIds.Count > 0)
            q = q.Where(x => scope.DistributorIds.Contains(x.DistributorId));
        var total = await q.LongCountAsync(ct);
        var items = await q.OrderByDescending(x => x.CreatedAtUtc).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        var dLabels = await DistLabels(tenantId, items.Select(x => (Guid?)x.DistributorId), ct);
        return new PagedResult<CreditLimitDto>
        {
            Items = items.Select(x => MapCredit(x, dLabels)).ToList(),
            Page = page,
            PageSize = pageSize,
            TotalCount = total,
        };
    }

    public async Task<CreditLimitDto> UpsertCreditAsync(UpsertCreditRequest request, CancellationToken ct = default)
    {
        guard.RequirePermission("DMS.CREDIT.MANAGE");
        var tenantId = guard.RequireTenantId();
        await scopes.EnsureDistributorAccessAsync(request.DistributorId, ct);
        var c = await db.CreditLimits.FirstOrDefaultAsync(x => x.TenantId == tenantId && x.DistributorId == request.DistributorId, ct);
        if (c is null)
        {
            c = CreditLimit.Create(tenantId, request.DistributorId, request.LimitAmount, request.Currency ?? "VND", currentUser.UserId);
            if (request.OutstandingAmount.HasValue) c.SetOutstanding(request.OutstandingAmount.Value, currentUser.UserId);
            db.CreditLimits.Add(c);
        }
        else if (c.LimitAmount != request.LimitAmount)
        {
            var outstanding = request.OutstandingAmount ?? c.OutstandingAmount;
            db.CreditLimits.Remove(c);
            c = CreditLimit.Create(tenantId, request.DistributorId, request.LimitAmount, request.Currency ?? c.Currency, currentUser.UserId);
            c.SetOutstanding(outstanding, currentUser.UserId);
            db.CreditLimits.Add(c);
        }
        else if (request.OutstandingAmount.HasValue)
        {
            c.SetOutstanding(request.OutstandingAmount.Value, currentUser.UserId);
        }
        await db.SaveChangesAsync(ct);
        await audit.WriteAsync("credit.upsert", "CreditLimit", c.Id.ToString(), new { c.LimitAmount }, ct);
        var d = await DistLabels(tenantId, new Guid?[] { c.DistributorId }, ct);
        return MapCredit(c, d);
    }

    public async Task<PagedResult<ReturnDto>> ListReturnsAsync(Guid? distributorId, int page, int pageSize, CancellationToken ct = default)
    {
        guard.RequirePermission("DMS.RETURN.MANAGE", DmsPermissionCatalog.SalesOrderView);
        var tenantId = guard.RequireTenantId();
        var scope = await scopes.GetEffectiveScopesAsync(ct);
        page = Math.Max(1, page); pageSize = Math.Clamp(pageSize, 1, 100);
        var q = db.ReturnRequests.AsNoTracking().Where(x => x.TenantId == tenantId);
        if (distributorId.HasValue) q = q.Where(x => x.DistributorId == distributorId);
        if (!scope.IsUnrestricted && scope.DistributorIds.Count > 0)
            q = q.Where(x => scope.DistributorIds.Contains(x.DistributorId));
        var total = await q.LongCountAsync(ct);
        var items = await q.OrderByDescending(x => x.CreatedAtUtc).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        var labels = await LoadDistOutletLabels(tenantId, items.Select(x => x.DistributorId), items.Select(x => x.OutletId), ct);
        return new PagedResult<ReturnDto> { Items = items.Select(x => MapReturn(x, labels.dists, labels.outlets)).ToList(), Page = page, PageSize = pageSize, TotalCount = total };
    }

    public async Task<ReturnDto> CreateReturnAsync(CreateReturnRequest request, CancellationToken ct = default)
    {
        guard.RequirePermission("DMS.RETURN.MANAGE");
        var tenantId = guard.RequireTenantId();
        await scopes.EnsureDistributorAccessAsync(request.DistributorId, ct);
        var entity = ReturnRequest.Create(tenantId, request.DistributorId, request.ReturnNumber, request.Reason,
            request.Sku, request.Quantity, request.OutletId, request.SalesOrderId, request.Notes, currentUser.UserId);
        db.ReturnRequests.Add(entity);
        await db.SaveChangesAsync(ct);
        await audit.WriteAsync("return.create", "ReturnRequest", entity.Id.ToString(), new { entity.ReturnNumber }, ct);
        return MapReturn(entity);
    }

    public async Task<ReturnDto> SubmitReturnAsync(Guid id, CancellationToken ct = default)
    {
        guard.RequirePermission("DMS.RETURN.MANAGE");
        var entity = await LoadReturn(id, ct);
        entity.Submit(guard.RequireUserId());
        await db.SaveChangesAsync(ct);
        return MapReturn(entity);
    }

    public async Task<ReturnDto> ApproveReturnAsync(Guid id, CancellationToken ct = default)
    {
        guard.RequirePermission("DMS.RETURN.MANAGE", DmsPermissionCatalog.SalesOrderApprove);
        var entity = await LoadReturn(id, ct);
        entity.Approve(guard.RequireUserId());
        await db.SaveChangesAsync(ct);
        await audit.WriteAsync("return.approve", "ReturnRequest", entity.Id.ToString(), null, ct);
        return MapReturn(entity);
    }

    private async Task<ReturnRequest> LoadReturn(Guid id, CancellationToken ct)
    {
        var tenantId = guard.RequireTenantId();
        var entity = await db.ReturnRequests.FirstOrDefaultAsync(x => x.TenantId == tenantId && x.Id == id, ct)
            ?? throw new NotFoundException("ReturnRequest", id);
        await scopes.EnsureDistributorAccessAsync(entity.DistributorId, ct);
        return entity;
    }

    private static SellTxnDto MapSell(SellTransaction x, IReadOnlyDictionary<Guid, string>? dists = null, IReadOnlyDictionary<Guid, string>? outlets = null) => new(
        x.Id, x.Direction.ToString(), x.DistributorId, x.OutletId, x.DocumentNo, x.DocumentDateUtc,
        x.Sku, x.ProductName, x.Quantity, x.Uom, x.UnitPrice,
        Label(dists, x.DistributorId), x.OutletId is Guid oid ? Label(outlets, oid) : null);

    private static SalesTargetDto MapTarget(SalesTarget x, IReadOnlyDictionary<Guid, string>? dists = null) => new(
        x.Id, x.Period, x.Metric, x.TargetValue, x.ActualValue, x.AchievementRate,
        x.DistributorId, x.SalesRepUserId, x.SkuOrCategory,
        x.DistributorId is Guid did ? Label(dists, did) : null);

    private static CreditLimitDto MapCredit(CreditLimit x, IReadOnlyDictionary<Guid, string>? dists = null) => new(
        x.Id, x.DistributorId, x.LimitAmount, x.OutstandingAmount, x.Available, x.Currency,
        Label(dists, x.DistributorId));

    private static ReturnDto MapReturn(ReturnRequest x, IReadOnlyDictionary<Guid, string>? dists = null, IReadOnlyDictionary<Guid, string>? outlets = null) => new(
        x.Id, x.ReturnNumber, x.DistributorId, x.OutletId, x.SalesOrderId, x.Reason,
        x.Status.ToString(), x.Sku, x.Quantity, x.Notes,
        Label(dists, x.DistributorId), x.OutletId is Guid oid ? Label(outlets, oid) : null);

    private static string? Label(IReadOnlyDictionary<Guid, string>? map, Guid id) =>
        map is not null && map.TryGetValue(id, out var v) ? v : null;

    private async Task<Dictionary<Guid, string>> DistLabels(Guid tenantId, IEnumerable<Guid?> ids, CancellationToken ct)
    {
        var list = ids.Where(x => x.HasValue).Select(x => x!.Value).Distinct().ToList();
        if (list.Count == 0) return new();
        return await db.Distributors.AsNoTracking()
            .Where(x => x.TenantId == tenantId && list.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, x => x.Code + " — " + x.Name, ct);
    }

    private async Task<(Dictionary<Guid, string> dists, Dictionary<Guid, string> outlets)> LoadDistOutletLabels(
        Guid tenantId, IEnumerable<Guid> distIds, IEnumerable<Guid?> outletIds, CancellationToken ct)
    {
        var d = await DistLabels(tenantId, distIds.Select(x => (Guid?)x), ct);
        var oList = outletIds.Where(x => x.HasValue).Select(x => x!.Value).Distinct().ToList();
        var o = oList.Count == 0
            ? new Dictionary<Guid, string>()
            : await db.Outlets.AsNoTracking()
                .Where(x => x.TenantId == tenantId && oList.Contains(x.Id))
                .ToDictionaryAsync(x => x.Id, x => x.Code + " — " + x.Name, ct);
        return (d, o);
    }
}
