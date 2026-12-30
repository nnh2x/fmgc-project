using FmcgDms.Application.Authorization;
using FmcgDms.Application.Common.Models;
using FmcgDms.Application.DTOs;
using FmcgDms.Application.Interfaces;
using FmcgDms.Domain.Authorization;
using FmcgDms.Domain.Entities;
using FmcgDms.Domain.Exceptions;

namespace FmcgDms.Application.Modules.Dms.Outlets;

public interface IOutletService
{
    Task<PagedResult<OutletDto>> SearchAsync(Guid? distributorId, string? search, int page, int pageSize, CancellationToken ct = default);
    Task<OutletDto> GetAsync(Guid id, CancellationToken ct = default);
    Task<OutletDto> CreateAsync(CreateOutletRequest request, CancellationToken ct = default);
    Task<OutletDto> UpdateAsync(Guid id, UpdateOutletRequest request, CancellationToken ct = default);
}

public sealed class OutletService(
    IOutletRepository outletRepo,
    IDistributorRepository distributorRepo,
    IUnitOfWork uow,
    IAuthorizationGuard guard,
    IDataScopeService scopes,
    ICurrentUser currentUser,
    IAuditService audit) : IOutletService
{
    public async Task<PagedResult<OutletDto>> SearchAsync(Guid? distributorId, string? search, int page, int pageSize, CancellationToken ct = default)
    {
        guard.RequirePermission(DmsPermissionCatalog.OutletView);
        var tenantId = guard.RequireTenantId();
        var scope = await scopes.GetEffectiveScopesAsync(ct);
        page = Math.Max(1, page); pageSize = Math.Clamp(pageSize, 1, 100);

        var (items, total) = await outletRepo.SearchAsync(
            tenantId, distributorId, search,
            scope.IsUnrestricted ? null : scope.DistributorIds,
            scope.IsUnrestricted ? null : scope.RegionCodes,
            page, pageSize, ct);

        var distLabels = await DistLabels(tenantId, items.Select(x => x.DistributorId), ct);
        return new PagedResult<OutletDto>
        {
            Items = items.Select(x => Map(x, distLabels)).ToList(), Page = page, PageSize = pageSize, TotalCount = total
        };
    }

    public async Task<OutletDto> GetAsync(Guid id, CancellationToken ct = default)
    {
        guard.RequirePermission(DmsPermissionCatalog.OutletView);
        var tenantId = guard.RequireTenantId();
        var entity = await outletRepo.GetByIdAsync(tenantId, id, ct) ?? throw new NotFoundException("Outlet", id);
        await scopes.EnsureOutletAccessAsync(entity.Id, entity.DistributorId, entity.RegionCode, ct);
        return Map(entity);
    }

    public async Task<OutletDto> CreateAsync(CreateOutletRequest request, CancellationToken ct = default)
    {
        guard.RequirePermission(DmsPermissionCatalog.OutletCreate);
        var tenantId = guard.RequireTenantId();
        await scopes.EnsureDistributorAccessAsync(request.DistributorId, ct);
        _ = await distributorRepo.GetByIdAsync(tenantId, request.DistributorId, ct)
            ?? throw new NotFoundException("Distributor", request.DistributorId);

        if (await outletRepo.GetByCodeAsync(tenantId, request.Code, ct) is not null)
            throw new ConflictException($"Outlet code '{request.Code}' already exists.");

        var entity = Outlet.Create(
            tenantId, request.DistributorId, request.Code, request.Name, request.Phone, request.Address,
            request.RegionCode, request.AreaCode, request.Latitude, request.Longitude, currentUser.UserId);

        await outletRepo.AddAsync(entity, ct);
        await uow.SaveChangesAsync(ct);
        await audit.WriteAsync("outlet.create", "Outlet", entity.Id.ToString(), new { entity.Code }, ct);
        return Map(entity);
    }

    public async Task<OutletDto> UpdateAsync(Guid id, UpdateOutletRequest request, CancellationToken ct = default)
    {
        guard.RequirePermission(DmsPermissionCatalog.OutletUpdate);
        var tenantId = guard.RequireTenantId();
        var entity = await outletRepo.GetByIdAsync(tenantId, id, ct) ?? throw new NotFoundException("Outlet", id);
        await scopes.EnsureOutletAccessAsync(entity.Id, entity.DistributorId, entity.RegionCode, ct);

        entity.Update(request.Name, request.Phone, request.Address, request.RegionCode, request.AreaCode,
            request.Latitude, request.Longitude, currentUser.UserId);
        await uow.SaveChangesAsync(ct);
        await audit.WriteAsync("outlet.update", "Outlet", entity.Id.ToString(), new { entity.Name }, ct);
        return Map(entity);
    }

    private static OutletDto Map(Outlet o, IReadOnlyDictionary<Guid, string>? dists = null) => new(
        o.Id, o.DistributorId, o.Code, o.Name, o.Phone, o.Address,
        o.RegionCode, o.AreaCode, o.Latitude, o.Longitude, o.Status,
        dists is not null && dists.TryGetValue(o.DistributorId, out var n) ? n : null);

    private async Task<Dictionary<Guid, string>> DistLabels(Guid tenantId, IEnumerable<Guid> ids, CancellationToken ct)
    {
        var map = new Dictionary<Guid, string>();
        foreach (var id in ids.Distinct())
        {
            var d = await distributorRepo.GetByIdAsync(tenantId, id, ct);
            if (d is not null) map[id] = d.Code + " — " + d.Name;
        }
        return map;
    }
}
