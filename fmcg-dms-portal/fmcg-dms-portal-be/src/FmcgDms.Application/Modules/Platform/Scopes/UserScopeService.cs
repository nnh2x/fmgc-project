using FmcgDms.Application.Authorization;
using FmcgDms.Application.Common.Models;
using FmcgDms.Application.DTOs;
using FmcgDms.Application.Interfaces;
using FmcgDms.Domain.Authorization;
using FmcgDms.Domain.Entities;
using FmcgDms.Domain.Exceptions;

namespace FmcgDms.Application.Modules.Platform.Scopes;

public interface IUserScopeService
{
    Task<PagedResult<UserScopeDto>> ListForUserAsync(Guid userId, int page, int pageSize, CancellationToken ct = default);
    Task<UserScopeDto> AssignAsync(AssignUserScopeRequest request, CancellationToken ct = default);
    Task DeactivateAsync(Guid id, CancellationToken ct = default);
}

public sealed class UserScopeService(
    IUserDataScopeRepository scopeRepo,
    IUnitOfWork uow,
    IAuthorizationGuard guard,
    ICurrentUser currentUser,
    IAuditService audit) : IUserScopeService
{
    public async Task<PagedResult<UserScopeDto>> ListForUserAsync(Guid userId, int page, int pageSize, CancellationToken ct = default)
    {
        guard.RequirePermission(DmsPermissionCatalog.DistributorManage, DmsPermissionCatalog.AdminFull, "AUTHENTICATION.SCOPE.VIEW", "AUTHENTICATION.SCOPE.ASSIGN");
        var tenantId = guard.RequireTenantId();
        page = Math.Max(1, page); pageSize = Math.Clamp(pageSize, 1, 100);
        var (items, total) = await scopeRepo.ListByUserAsync(tenantId, userId, page, pageSize, ct);
        return new PagedResult<UserScopeDto>
        {
            Items = items.Select(Map).ToList(), Page = page, PageSize = pageSize, TotalCount = total
        };
    }

    public async Task<UserScopeDto> AssignAsync(AssignUserScopeRequest request, CancellationToken ct = default)
    {
        guard.RequirePermission(DmsPermissionCatalog.DistributorManage, "AUTHENTICATION.SCOPE.ASSIGN", DmsPermissionCatalog.AdminFull);
        var tenantId = guard.RequireTenantId();

        // Prevent self privilege expansion beyond super admin
        if (request.UserId == currentUser.UserId && !currentUser.IsSuperAdmin)
            throw new ForbiddenException("Cannot expand own data scope.");

        var entity = UserDataScope.Create(
            tenantId, request.UserId, request.ScopeType, request.ScopeKey,
            request.ScopeEntityId, request.ExpiresAtUtc, currentUser.UserId);

        await scopeRepo.AddAsync(entity, ct);
        await uow.SaveChangesAsync(ct);
        await audit.WriteAsync("scope.assign", "UserDataScope", entity.Id.ToString(),
            new { entity.UserId, entity.ScopeType, entity.ScopeEntityId, entity.ScopeKey }, ct);
        return Map(entity);
    }

    public async Task DeactivateAsync(Guid id, CancellationToken ct = default)
    {
        guard.RequirePermission(DmsPermissionCatalog.DistributorManage, "AUTHENTICATION.SCOPE.ASSIGN", DmsPermissionCatalog.AdminFull);
        var tenantId = guard.RequireTenantId();
        var entity = await scopeRepo.GetByIdAsync(tenantId, id, ct) ?? throw new NotFoundException("UserDataScope", id);
        entity.Deactivate(currentUser.UserId);
        await uow.SaveChangesAsync(ct);
        await audit.WriteAsync("scope.revoke", "UserDataScope", entity.Id.ToString(), null, ct);
    }

    private static UserScopeDto Map(UserDataScope s) => new(
        s.Id, s.UserId, s.ScopeType, s.ScopeKey, s.ScopeEntityId, s.IsActive, s.ExpiresAtUtc);
}
