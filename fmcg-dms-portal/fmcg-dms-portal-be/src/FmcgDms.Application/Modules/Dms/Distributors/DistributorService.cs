using FmcgDms.Application.Authorization;
using FmcgDms.Application.Common.Models;
using FmcgDms.Application.DTOs;
using FmcgDms.Application.Interfaces;
using FmcgDms.Domain.Authorization;
using FmcgDms.Domain.Entities;
using FmcgDms.Domain.Exceptions;

namespace FmcgDms.Application.Modules.Dms.Distributors;

public interface IDistributorService
{
    Task<PagedResult<DistributorDto>> SearchAsync(string? search, int page, int pageSize, CancellationToken ct = default);
    Task<DistributorDto> GetAsync(Guid id, CancellationToken ct = default);
    Task<DistributorDto> CreateAsync(CreateDistributorRequest request, CancellationToken ct = default);
    Task<DistributorDto> UpdateAsync(Guid id, UpdateDistributorRequest request, CancellationToken ct = default);
}

public sealed class DistributorService(
    IDistributorRepository repo,
    IUnitOfWork uow,
    IAuthorizationGuard guard,
    IDataScopeService scopes,
    ICurrentUser currentUser,
    IAuditService audit) : IDistributorService
{
    public async Task<PagedResult<DistributorDto>> SearchAsync(string? search, int page, int pageSize, CancellationToken ct = default)
    {
        guard.RequirePermission(DmsPermissionCatalog.DistributorView, DmsPermissionCatalog.DistributorManage);
        var tenantId = guard.RequireTenantId();
        var scope = await scopes.GetEffectiveScopesAsync(ct);
        page = Math.Max(1, page); pageSize = Math.Clamp(pageSize, 1, 100);

        var (items, total) = await repo.SearchAsync(
            tenantId, search,
            scope.IsUnrestricted ? null : scope.DistributorIds,
            scope.IsUnrestricted ? null : scope.RegionCodes,
            page, pageSize, ct);

        return new PagedResult<DistributorDto>
        {
            Items = items.Select(Map).ToList(), Page = page, PageSize = pageSize, TotalCount = total
        };
    }

    public async Task<DistributorDto> GetAsync(Guid id, CancellationToken ct = default)
    {
        guard.RequirePermission(DmsPermissionCatalog.DistributorView, DmsPermissionCatalog.DistributorManage);
        var tenantId = guard.RequireTenantId();
        var entity = await repo.GetByIdAsync(tenantId, id, ct) ?? throw new NotFoundException("Distributor", id);
        await scopes.EnsureDistributorAccessAsync(entity.Id, ct);
        return Map(entity);
    }

    public async Task<DistributorDto> CreateAsync(CreateDistributorRequest request, CancellationToken ct = default)
    {
        guard.RequirePermission(DmsPermissionCatalog.DistributorCreate, DmsPermissionCatalog.DistributorManage);
        var tenantId = guard.RequireTenantId();
        if (await repo.GetByCodeAsync(tenantId, request.Code, ct) is not null)
            throw new ConflictException($"Distributor code '{request.Code}' already exists.");

        var entity = Distributor.Create(
            tenantId, request.Code, request.Name, request.TaxCode, request.Phone,
            request.Email, request.Address, request.RegionCode, currentUser.UserId);

        await repo.AddAsync(entity, ct);
        await uow.SaveChangesAsync(ct);
        await audit.WriteAsync("distributor.create", "Distributor", entity.Id.ToString(), new { entity.Code, entity.Name }, ct);
        return Map(entity);
    }

    public async Task<DistributorDto> UpdateAsync(Guid id, UpdateDistributorRequest request, CancellationToken ct = default)
    {
        guard.RequirePermission(DmsPermissionCatalog.DistributorUpdate, DmsPermissionCatalog.DistributorManage);
        var tenantId = guard.RequireTenantId();
        var entity = await repo.GetByIdAsync(tenantId, id, ct) ?? throw new NotFoundException("Distributor", id);
        await scopes.EnsureDistributorAccessAsync(entity.Id, ct);

        entity.Update(request.Name, request.TaxCode, request.Phone, request.Email, request.Address, request.RegionCode, currentUser.UserId);
        await uow.SaveChangesAsync(ct);
        await audit.WriteAsync("distributor.update", "Distributor", entity.Id.ToString(), new { entity.Name }, ct);
        return Map(entity);
    }

    private static DistributorDto Map(Distributor d) => new(
        d.Id, d.Code, d.Name, d.TaxCode, d.Phone, d.Email, d.Address, d.RegionCode, d.Status, d.CreatedAtUtc);
}
