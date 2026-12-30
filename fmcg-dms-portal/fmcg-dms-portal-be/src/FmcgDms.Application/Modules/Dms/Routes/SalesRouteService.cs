using FmcgDms.Application.Authorization;
using FmcgDms.Application.Common.Models;
using FmcgDms.Application.DTOs;
using FmcgDms.Application.Interfaces;
using FmcgDms.Domain.Authorization;
using FmcgDms.Domain.Entities;
using FmcgDms.Domain.Exceptions;

namespace FmcgDms.Application.Modules.Dms.Routes;

public interface ISalesRouteService
{
    Task<PagedResult<SalesRouteDto>> SearchAsync(Guid? distributorId, int page, int pageSize, CancellationToken ct = default);
    Task<SalesRouteDto> GetAsync(Guid id, CancellationToken ct = default);
    Task<SalesRouteDto> CreateAsync(CreateSalesRouteRequest request, CancellationToken ct = default);
    Task<SalesRouteDto> UpdateAsync(Guid id, UpdateSalesRouteRequest request, CancellationToken ct = default);
}

public sealed class SalesRouteService(
    ISalesRouteRepository routeRepo,
    IDistributorRepository distributorRepo,
    IOutletRepository outletRepo,
    IUnitOfWork uow,
    IAuthorizationGuard guard,
    IDataScopeService scopes,
    ICurrentUser currentUser,
    IAuditService audit) : ISalesRouteService
{
    public async Task<PagedResult<SalesRouteDto>> SearchAsync(Guid? distributorId, int page, int pageSize, CancellationToken ct = default)
    {
        guard.RequirePermission(DmsPermissionCatalog.RouteView, DmsPermissionCatalog.RouteManage);
        var tenantId = guard.RequireTenantId();
        var scope = await scopes.GetEffectiveScopesAsync(ct);
        page = Math.Max(1, page); pageSize = Math.Clamp(pageSize, 1, 100);
        var (items, total) = await routeRepo.SearchAsync(
            tenantId, distributorId, scope.IsUnrestricted ? null : scope.DistributorIds, page, pageSize, ct);
        var dLabels = new Dictionary<Guid, string>();
        foreach (var id in items.Select(x => x.DistributorId).Distinct())
        {
            var d = await distributorRepo.GetByIdAsync(tenantId, id, ct);
            if (d is not null) dLabels[id] = d.Code + " — " + d.Name;
        }
        return new PagedResult<SalesRouteDto>
        {
            Items = items.Select(x => Map(x, dLabels)).ToList(), Page = page, PageSize = pageSize, TotalCount = total
        };
    }

    public async Task<SalesRouteDto> GetAsync(Guid id, CancellationToken ct = default)
    {
        guard.RequirePermission(DmsPermissionCatalog.RouteView, DmsPermissionCatalog.RouteManage);
        var route = await LoadScoped(id, ct);
        return Map(route);
    }

    public async Task<SalesRouteDto> CreateAsync(CreateSalesRouteRequest request, CancellationToken ct = default)
    {
        guard.RequirePermission(DmsPermissionCatalog.RouteManage);
        var tenantId = guard.RequireTenantId();
        await scopes.EnsureDistributorAccessAsync(request.DistributorId, ct);
        _ = await distributorRepo.GetByIdAsync(tenantId, request.DistributorId, ct)
            ?? throw new NotFoundException("Distributor", request.DistributorId);
        if (await routeRepo.GetByCodeAsync(tenantId, request.Code, ct) is not null)
            throw new ConflictException($"Route code '{request.Code}' already exists.");

        var route = SalesRoute.Create(
            tenantId, request.DistributorId, request.Code, request.Name,
            request.RegionCode, request.AssignedSalesRepUserId, currentUser.UserId);

        var seq = 1;
        foreach (var outletId in request.OutletIds ?? [])
        {
            var outlet = await outletRepo.GetByIdAsync(tenantId, outletId, ct)
                ?? throw new NotFoundException("Outlet", outletId);
            if (outlet.DistributorId != request.DistributorId)
                throw new DomainException("invalid_outlet", "Outlet not under distributor.");
            route.AssignOutlet(outletId, seq++, currentUser.UserId);
        }

        await routeRepo.AddAsync(route, ct);
        await uow.SaveChangesAsync(ct);
        await audit.WriteAsync("route.create", "SalesRoute", route.Id.ToString(), new { route.Code }, ct);
        return Map(route);
    }

    public async Task<SalesRouteDto> UpdateAsync(Guid id, UpdateSalesRouteRequest request, CancellationToken ct = default)
    {
        guard.RequirePermission(DmsPermissionCatalog.RouteManage);
        var tenantId = guard.RequireTenantId();
        var route = await LoadScoped(id, ct);
        route.Update(request.Name, request.RegionCode, request.AssignedSalesRepUserId, currentUser.UserId);
        if (request.OutletIds is not null)
        {
            foreach (var outletId in request.OutletIds)
            {
                var outlet = await outletRepo.GetByIdAsync(tenantId, outletId, ct)
                    ?? throw new NotFoundException("Outlet", outletId);
                if (outlet.DistributorId != route.DistributorId)
                    throw new DomainException("invalid_outlet", "Outlet not under distributor.");
            }
            route.ReplaceOutlets(request.OutletIds, currentUser.UserId);
        }
        await uow.SaveChangesAsync(ct);
        await audit.WriteAsync("route.update", "SalesRoute", route.Id.ToString(), new { route.Name }, ct);
        return Map(route);
    }

    private async Task<SalesRoute> LoadScoped(Guid id, CancellationToken ct)
    {
        var tenantId = guard.RequireTenantId();
        var route = await routeRepo.GetByIdAsync(tenantId, id, ct) ?? throw new NotFoundException("SalesRoute", id);
        await scopes.EnsureDistributorAccessAsync(route.DistributorId, ct);
        return route;
    }

    private static SalesRouteDto Map(SalesRoute r, IReadOnlyDictionary<Guid, string>? dists = null) => new(
        r.Id, r.DistributorId, r.Code, r.Name, r.RegionCode, r.AssignedSalesRepUserId, r.Status,
        r.Outlets.Select(o => o.OutletId).ToList(),
        dists is not null && dists.TryGetValue(r.DistributorId, out var n) ? n : null);
}
