using FmcgDms.Application.Authorization;
using FmcgDms.Application.Common.Models;
using FmcgDms.Application.DTOs;
using FmcgDms.Application.Interfaces;
using FmcgDms.Domain.Authorization;
using FmcgDms.Domain.Entities;
using FmcgDms.Domain.Enums;
using FmcgDms.Domain.Exceptions;

namespace FmcgDms.Application.Modules.Dms.Visits;

public interface IVisitService
{
    Task<PagedResult<VisitDto>> SearchAsync(Guid? distributorId, Guid? outletId, Guid? salesRepUserId, VisitStatus? status, int page, int pageSize, CancellationToken ct = default);
    Task<VisitDto> GetAsync(Guid id, CancellationToken ct = default);
    Task<VisitDto> CreateAsync(CreateVisitRequest request, CancellationToken ct = default);
    Task<VisitDto> CheckInAsync(Guid id, VisitCheckInRequest request, CancellationToken ct = default);
    Task<VisitDto> CompleteAsync(Guid id, VisitCompleteRequest request, CancellationToken ct = default);
    Task<VisitDto> CancelAsync(Guid id, CancellationToken ct = default);
}

public sealed class VisitService(
    IVisitRepository visitRepo,
    IOutletRepository outletRepo,
    IUnitOfWork uow,
    IAuthorizationGuard guard,
    IDataScopeService scopes,
    ICurrentUser currentUser,
    IAuditService audit) : IVisitService
{
    public async Task<PagedResult<VisitDto>> SearchAsync(
        Guid? distributorId, Guid? outletId, Guid? salesRepUserId, VisitStatus? status,
        int page, int pageSize, CancellationToken ct = default)
    {
        guard.RequirePermission(DmsPermissionCatalog.VisitView, DmsPermissionCatalog.VisitManage, DmsPermissionCatalog.VisitCreate);
        var tenantId = guard.RequireTenantId();
        var scope = await scopes.GetEffectiveScopesAsync(ct);
        page = Math.Max(1, page); pageSize = Math.Clamp(pageSize, 1, 100);
        var (items, total) = await visitRepo.SearchAsync(
            tenantId, distributorId, outletId, salesRepUserId, status,
            scope.IsUnrestricted ? null : scope.DistributorIds, page, pageSize, ct);
        return new PagedResult<VisitDto>
        {
            Items = items.Select(Map).ToList(), Page = page, PageSize = pageSize, TotalCount = total
        };
    }

    public async Task<VisitDto> GetAsync(Guid id, CancellationToken ct = default)
    {
        guard.RequirePermission(DmsPermissionCatalog.VisitView, DmsPermissionCatalog.VisitManage);
        return Map(await LoadScoped(id, ct));
    }

    public async Task<VisitDto> CreateAsync(CreateVisitRequest request, CancellationToken ct = default)
    {
        guard.RequirePermission(DmsPermissionCatalog.VisitCreate, DmsPermissionCatalog.VisitManage);
        var tenantId = guard.RequireTenantId();
        await scopes.EnsureDistributorAccessAsync(request.DistributorId, ct);
        var outlet = await outletRepo.GetByIdAsync(tenantId, request.OutletId, ct)
            ?? throw new NotFoundException("Outlet", request.OutletId);
        if (outlet.DistributorId != request.DistributorId)
            throw new DomainException("invalid_outlet", "Outlet does not belong to distributor.");

        var visit = Visit.Create(
            tenantId, request.DistributorId, request.OutletId, request.SalesRepUserId,
            request.PlannedAtUtc, request.SalesRouteId, request.Notes, currentUser.UserId);

        await visitRepo.AddAsync(visit, ct);
        await uow.SaveChangesAsync(ct);
        await audit.WriteAsync("visit.create", "Visit", visit.Id.ToString(), null, ct);
        return Map(visit);
    }

    public async Task<VisitDto> CheckInAsync(Guid id, VisitCheckInRequest request, CancellationToken ct = default)
    {
        guard.RequirePermission(DmsPermissionCatalog.VisitCreate, DmsPermissionCatalog.VisitManage);
        var visit = await LoadScoped(id, ct);
        visit.CheckIn(request.Latitude, request.Longitude, guard.RequireUserId());
        await uow.SaveChangesAsync(ct);
        await audit.WriteAsync("visit.check_in", "Visit", visit.Id.ToString(), null, ct);
        return Map(visit);
    }

    public async Task<VisitDto> CompleteAsync(Guid id, VisitCompleteRequest request, CancellationToken ct = default)
    {
        guard.RequirePermission(DmsPermissionCatalog.VisitCreate, DmsPermissionCatalog.VisitManage);
        var visit = await LoadScoped(id, ct);
        visit.Complete(request.Notes, guard.RequireUserId());
        await uow.SaveChangesAsync(ct);
        await audit.WriteAsync("visit.complete", "Visit", visit.Id.ToString(), null, ct);
        return Map(visit);
    }

    public async Task<VisitDto> CancelAsync(Guid id, CancellationToken ct = default)
    {
        guard.RequirePermission(DmsPermissionCatalog.VisitManage);
        var visit = await LoadScoped(id, ct);
        visit.Cancel(guard.RequireUserId());
        await uow.SaveChangesAsync(ct);
        await audit.WriteAsync("visit.cancel", "Visit", visit.Id.ToString(), null, ct);
        return Map(visit);
    }

    private async Task<Visit> LoadScoped(Guid id, CancellationToken ct)
    {
        var tenantId = guard.RequireTenantId();
        var visit = await visitRepo.GetByIdAsync(tenantId, id, ct) ?? throw new NotFoundException("Visit", id);
        await scopes.EnsureDistributorAccessAsync(visit.DistributorId, ct);
        return visit;
    }

    private static VisitDto Map(Visit v) => new(
        v.Id, v.DistributorId, v.OutletId, v.SalesRouteId, v.SalesRepUserId,
        v.PlannedAtUtc, v.CheckInAtUtc, v.CheckOutAtUtc, v.Status, v.Notes);
}
