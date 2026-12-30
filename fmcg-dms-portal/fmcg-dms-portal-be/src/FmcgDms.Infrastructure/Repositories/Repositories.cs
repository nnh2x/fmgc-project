using FmcgDms.Application.Interfaces;
using FmcgDms.Domain.Entities;
using FmcgDms.Domain.Enums;
using FmcgDms.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FmcgDms.Infrastructure.Repositories;

public sealed class UnitOfWork(DmsDbContext db) : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken ct = default) => db.SaveChangesAsync(ct);
}

public sealed class DistributorRepository(DmsDbContext db) : IDistributorRepository
{
    public Task<Distributor?> GetByIdAsync(Guid tenantId, Guid id, CancellationToken ct = default) =>
        db.Distributors.FirstOrDefaultAsync(x => x.TenantId == tenantId && x.Id == id, ct);

    public Task<Distributor?> GetByCodeAsync(Guid tenantId, string code, CancellationToken ct = default)
    {
        var c = code.Trim().ToUpperInvariant();
        return db.Distributors.FirstOrDefaultAsync(x => x.TenantId == tenantId && x.Code == c, ct);
    }

    public async Task<(IReadOnlyList<Distributor> Items, long Total)> SearchAsync(
        Guid tenantId, string? search, IReadOnlyCollection<Guid>? distributorFilter,
        IReadOnlyCollection<string>? regionFilter, int page, int pageSize, CancellationToken ct = default)
    {
        var q = db.Distributors.AsNoTracking().Where(x => x.TenantId == tenantId);
        if (distributorFilter is { Count: > 0 }) q = q.Where(x => distributorFilter.Contains(x.Id));
        if (regionFilter is { Count: > 0 }) q = q.Where(x => x.RegionCode != null && regionFilter.Contains(x.RegionCode));
        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLowerInvariant();
            q = q.Where(x => x.Code.ToLower().Contains(s) || x.Name.ToLower().Contains(s));
        }
        var total = await q.LongCountAsync(ct);
        var items = await q.OrderBy(x => x.Code).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        return (items, total);
    }

    public Task AddAsync(Distributor entity, CancellationToken ct = default) =>
        db.Distributors.AddAsync(entity, ct).AsTask();
}

public sealed class OutletRepository(DmsDbContext db) : IOutletRepository
{
    public Task<Outlet?> GetByIdAsync(Guid tenantId, Guid id, CancellationToken ct = default) =>
        db.Outlets.FirstOrDefaultAsync(x => x.TenantId == tenantId && x.Id == id, ct);

    public Task<Outlet?> GetByCodeAsync(Guid tenantId, string code, CancellationToken ct = default)
    {
        var c = code.Trim().ToUpperInvariant();
        return db.Outlets.FirstOrDefaultAsync(x => x.TenantId == tenantId && x.Code == c, ct);
    }

    public async Task<(IReadOnlyList<Outlet> Items, long Total)> SearchAsync(
        Guid tenantId, Guid? distributorId, string? search,
        IReadOnlyCollection<Guid>? distributorFilter, IReadOnlyCollection<string>? regionFilter,
        int page, int pageSize, CancellationToken ct = default)
    {
        var q = db.Outlets.AsNoTracking().Where(x => x.TenantId == tenantId);
        if (distributorId.HasValue) q = q.Where(x => x.DistributorId == distributorId);
        if (distributorFilter is { Count: > 0 }) q = q.Where(x => distributorFilter.Contains(x.DistributorId));
        if (regionFilter is { Count: > 0 }) q = q.Where(x => x.RegionCode != null && regionFilter.Contains(x.RegionCode));
        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLowerInvariant();
            q = q.Where(x => x.Code.ToLower().Contains(s) || x.Name.ToLower().Contains(s));
        }
        var total = await q.LongCountAsync(ct);
        var items = await q.OrderBy(x => x.Code).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        return (items, total);
    }

    public Task AddAsync(Outlet entity, CancellationToken ct = default) =>
        db.Outlets.AddAsync(entity, ct).AsTask();
}

public sealed class SalesOrderRepository(DmsDbContext db) : ISalesOrderRepository
{
    public Task<SalesOrder?> GetByIdAsync(Guid tenantId, Guid id, CancellationToken ct = default) =>
        db.SalesOrders.Include(x => x.Lines).FirstOrDefaultAsync(x => x.TenantId == tenantId && x.Id == id, ct);

    public async Task<(IReadOnlyList<SalesOrder> Items, long Total)> SearchAsync(
        Guid tenantId, Guid? distributorId, Guid? outletId,
        IReadOnlyCollection<Guid>? distributorFilter, int page, int pageSize, CancellationToken ct = default)
    {
        var q = db.SalesOrders.AsNoTracking().Include(x => x.Lines).Where(x => x.TenantId == tenantId);
        if (distributorId.HasValue) q = q.Where(x => x.DistributorId == distributorId);
        if (outletId.HasValue) q = q.Where(x => x.OutletId == outletId);
        if (distributorFilter is { Count: > 0 }) q = q.Where(x => distributorFilter.Contains(x.DistributorId));
        var total = await q.LongCountAsync(ct);
        var items = await q.OrderByDescending(x => x.OrderDateUtc).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        return (items, total);
    }

    public Task AddAsync(SalesOrder entity, CancellationToken ct = default) =>
        db.SalesOrders.AddAsync(entity, ct).AsTask();
}

public sealed class SalesRouteRepository(DmsDbContext db) : ISalesRouteRepository
{
    public Task<SalesRoute?> GetByIdAsync(Guid tenantId, Guid id, CancellationToken ct = default) =>
        db.SalesRoutes.Include(x => x.Outlets).FirstOrDefaultAsync(x => x.TenantId == tenantId && x.Id == id, ct);

    public Task<SalesRoute?> GetByCodeAsync(Guid tenantId, string code, CancellationToken ct = default)
    {
        var c = code.Trim().ToUpperInvariant();
        return db.SalesRoutes.Include(x => x.Outlets).FirstOrDefaultAsync(x => x.TenantId == tenantId && x.Code == c, ct);
    }

    public async Task<(IReadOnlyList<SalesRoute> Items, long Total)> SearchAsync(
        Guid tenantId, Guid? distributorId, IReadOnlyCollection<Guid>? distributorFilter,
        int page, int pageSize, CancellationToken ct = default)
    {
        var q = db.SalesRoutes.AsNoTracking().Include(x => x.Outlets).Where(x => x.TenantId == tenantId);
        if (distributorId.HasValue) q = q.Where(x => x.DistributorId == distributorId);
        if (distributorFilter is { Count: > 0 }) q = q.Where(x => distributorFilter.Contains(x.DistributorId));
        var total = await q.LongCountAsync(ct);
        var items = await q.OrderBy(x => x.Code).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        return (items, total);
    }

    public Task AddAsync(SalesRoute entity, CancellationToken ct = default) =>
        db.SalesRoutes.AddAsync(entity, ct).AsTask();
}

public sealed class VisitRepository(DmsDbContext db) : IVisitRepository
{
    public Task<Visit?> GetByIdAsync(Guid tenantId, Guid id, CancellationToken ct = default) =>
        db.Visits.FirstOrDefaultAsync(x => x.TenantId == tenantId && x.Id == id, ct);

    public async Task<(IReadOnlyList<Visit> Items, long Total)> SearchAsync(
        Guid tenantId, Guid? distributorId, Guid? outletId, Guid? salesRepUserId,
        VisitStatus? status, IReadOnlyCollection<Guid>? distributorFilter,
        int page, int pageSize, CancellationToken ct = default)
    {
        var q = db.Visits.AsNoTracking().Where(x => x.TenantId == tenantId);
        if (distributorId.HasValue) q = q.Where(x => x.DistributorId == distributorId);
        if (outletId.HasValue) q = q.Where(x => x.OutletId == outletId);
        if (salesRepUserId.HasValue) q = q.Where(x => x.SalesRepUserId == salesRepUserId);
        if (status.HasValue) q = q.Where(x => x.Status == status);
        if (distributorFilter is { Count: > 0 }) q = q.Where(x => distributorFilter.Contains(x.DistributorId));
        var total = await q.LongCountAsync(ct);
        var items = await q.OrderByDescending(x => x.PlannedAtUtc).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        return (items, total);
    }

    public Task AddAsync(Visit entity, CancellationToken ct = default) =>
        db.Visits.AddAsync(entity, ct).AsTask();
}

public sealed class InventoryRepository(DmsDbContext db) : IInventoryRepository
{
    public Task<InventoryBalance?> GetByIdAsync(Guid tenantId, Guid id, CancellationToken ct = default) =>
        db.InventoryBalances.FirstOrDefaultAsync(x => x.TenantId == tenantId && x.Id == id, ct);

    public Task<InventoryBalance?> GetBySkuAsync(Guid tenantId, Guid distributorId, string sku, CancellationToken ct = default)
    {
        var s = sku.Trim().ToUpperInvariant();
        return db.InventoryBalances.FirstOrDefaultAsync(
            x => x.TenantId == tenantId && x.DistributorId == distributorId && x.Sku == s, ct);
    }

    public async Task<(IReadOnlyList<InventoryBalance> Items, long Total)> SearchAsync(
        Guid tenantId, Guid? distributorId, string? search,
        IReadOnlyCollection<Guid>? distributorFilter, int page, int pageSize, CancellationToken ct = default)
    {
        var q = db.InventoryBalances.AsNoTracking().Where(x => x.TenantId == tenantId);
        if (distributorId.HasValue) q = q.Where(x => x.DistributorId == distributorId);
        if (distributorFilter is { Count: > 0 }) q = q.Where(x => distributorFilter.Contains(x.DistributorId));
        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLowerInvariant();
            q = q.Where(x => x.Sku.ToLower().Contains(s) || x.ProductName.ToLower().Contains(s));
        }
        var total = await q.LongCountAsync(ct);
        var items = await q.OrderBy(x => x.Sku).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        return (items, total);
    }

    public Task AddAsync(InventoryBalance entity, CancellationToken ct = default) =>
        db.InventoryBalances.AddAsync(entity, ct).AsTask();
}

public sealed class UserDataScopeRepository(DmsDbContext db) : IUserDataScopeRepository
{
    public async Task<IReadOnlyList<UserDataScope>> ListActiveForUserAsync(Guid tenantId, Guid userId, CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        return await db.UserDataScopes.AsNoTracking()
            .Where(x => x.TenantId == tenantId && x.UserId == userId && x.IsActive
                        && (x.ExpiresAtUtc == null || x.ExpiresAtUtc > now))
            .ToListAsync(ct);
    }

    public Task AddAsync(UserDataScope entity, CancellationToken ct = default) =>
        db.UserDataScopes.AddAsync(entity, ct).AsTask();

    public Task<UserDataScope?> GetByIdAsync(Guid tenantId, Guid id, CancellationToken ct = default) =>
        db.UserDataScopes.FirstOrDefaultAsync(x => x.TenantId == tenantId && x.Id == id, ct);

    public async Task<(IReadOnlyList<UserDataScope> Items, long Total)> ListByUserAsync(
        Guid tenantId, Guid userId, int page, int pageSize, CancellationToken ct = default)
    {
        var q = db.UserDataScopes.AsNoTracking().Where(x => x.TenantId == tenantId && x.UserId == userId);
        var total = await q.LongCountAsync(ct);
        var items = await q.OrderByDescending(x => x.CreatedAtUtc).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        return (items, total);
    }
}

public sealed class AuditRepository(DmsDbContext db) : IAuditRepository
{
    public Task AddAsync(AuditEntry entry, CancellationToken ct = default) =>
        db.AuditEntries.AddAsync(entry, ct).AsTask();

    public async Task<(IReadOnlyList<AuditEntry> Items, long Total)> SearchAsync(
        Guid tenantId, string? action, string? resourceType, int page, int pageSize, CancellationToken ct = default)
    {
        var q = db.AuditEntries.AsNoTracking().Where(x => x.TenantId == tenantId);
        if (!string.IsNullOrWhiteSpace(action)) q = q.Where(x => x.Action.Contains(action));
        if (!string.IsNullOrWhiteSpace(resourceType)) q = q.Where(x => x.ResourceType == resourceType);
        var total = await q.LongCountAsync(ct);
        var items = await q.OrderByDescending(x => x.CreatedAtUtc).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        return (items, total);
    }
}
