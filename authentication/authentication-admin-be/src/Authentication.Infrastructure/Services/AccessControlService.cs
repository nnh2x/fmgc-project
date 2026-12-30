using Authentication.Application.Common.Exceptions;
using Authentication.Application.Common.Models;
using Authentication.Application.DTOs;
using Authentication.Application.Features.AccessControl;
using Authentication.Application.Interfaces;
using Authentication.Domain.Entities;
using Authentication.Domain.Enums;
using Authentication.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Authentication.Infrastructure.Services;

public sealed class AccessControlService(
    AuthenticationDbContext db,
    IPermissionService permissionService,
    ICacheService cache) : IAccessControlService
{
    public async Task<IReadOnlyList<DataScopeDto>> ListScopesAsync(Guid membershipId, CancellationToken ct = default)
    {
        var items = await db.UserDataScopes.AsNoTracking()
            .Where(x => x.MembershipId == membershipId)
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToListAsync(ct);
        return items.Select(MapScope).ToList();
    }

    public async Task<DataScopeDto> AssignScopeAsync(AssignDataScopeRequest request, Guid actorUserId, CancellationToken ct = default)
    {
        _ = await db.TenantMemberships.FirstOrDefaultAsync(m => m.Id == request.MembershipId, ct)
            ?? throw new AppException("not_found", "Membership not found.", 404);

        if (!Enum.TryParse<DataScopeType>(request.ScopeType, true, out var scopeType))
            throw new AppException("validation_failed", "Invalid scope type.", 400);

        var scope = UserDataScope.Create(
            request.MembershipId,
            scopeType,
            request.ScopeValueId,
            request.ScopeValueCode,
            request.Label,
            request.EffectiveFromUtc,
            request.EffectiveToUtc,
            actorUserId);

        db.UserDataScopes.Add(scope);
        db.AuditLogs.Add(AuditLog.Create(
            "user.scope.assign",
            "UserDataScope",
            scope.Id.ToString(),
            userId: actorUserId,
            membershipId: request.MembershipId,
            newValuesJson: System.Text.Json.JsonSerializer.Serialize(request)));
        await db.SaveChangesAsync(ct);
        return MapScope(scope);
    }

    public async Task RevokeScopeAsync(Guid scopeId, Guid actorUserId, CancellationToken ct = default)
    {
        var scope = await db.UserDataScopes.FirstOrDefaultAsync(x => x.Id == scopeId, ct)
            ?? throw new AppException("not_found", "Scope not found.", 404);
        scope.Revoke(actorUserId);
        db.AuditLogs.Add(AuditLog.Create(
            "user.scope.revoke",
            "UserDataScope",
            scopeId.ToString(),
            userId: actorUserId,
            membershipId: scope.MembershipId));
        await db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<UserGroupDto>> ListGroupsAsync(Guid tenantId, CancellationToken ct = default)
    {
        var groups = await db.UserGroups.AsNoTracking()
            .Where(g => g.TenantId == tenantId && !g.IsDeleted)
            .OrderBy(g => g.Name)
            .Select(g => new UserGroupDto(
                g.Id,
                g.TenantId,
                g.Name,
                g.Description,
                g.IsActive,
                g.Members.Count))
            .ToListAsync(ct);
        return groups;
    }

    public async Task<UserGroupDto> CreateGroupAsync(CreateUserGroupRequest request, Guid actorUserId, CancellationToken ct = default)
    {
        _ = await db.Tenants.FirstOrDefaultAsync(t => t.Id == request.TenantId, ct)
            ?? throw new AppException("not_found", "Tenant not found.", 404);

        if (await db.UserGroups.AnyAsync(
                g => g.TenantId == request.TenantId && g.NormalizedName == request.Name.Trim().ToUpperInvariant() && !g.IsDeleted, ct))
            throw new AppException("conflict", "Group name already exists.", 409);

        var group = UserGroup.Create(request.TenantId, request.Name, request.Description, actorUserId);
        db.UserGroups.Add(group);
        db.AuditLogs.Add(AuditLog.Create("group.create", "UserGroup", group.Id.ToString(), tenantId: request.TenantId, userId: actorUserId));
        await db.SaveChangesAsync(ct);
        return new UserGroupDto(group.Id, group.TenantId, group.Name, group.Description, group.IsActive, 0);
    }

    public async Task<UserGroupDto> UpdateGroupAsync(Guid id, UpdateUserGroupRequest request, Guid actorUserId, CancellationToken ct = default)
    {
        var group = await db.UserGroups.Include(g => g.Members).FirstOrDefaultAsync(g => g.Id == id && !g.IsDeleted, ct)
            ?? throw new AppException("not_found", "Group not found.", 404);
        group.Update(request.Name, request.Description, actorUserId);
        await db.SaveChangesAsync(ct);
        return new UserGroupDto(group.Id, group.TenantId, group.Name, group.Description, group.IsActive, group.Members.Count);
    }

    public async Task DeleteGroupAsync(Guid id, Guid actorUserId, CancellationToken ct = default)
    {
        var group = await db.UserGroups.FirstOrDefaultAsync(g => g.Id == id && !g.IsDeleted, ct)
            ?? throw new AppException("not_found", "Group not found.", 404);
        group.SoftDelete(actorUserId);
        db.AuditLogs.Add(AuditLog.Create("group.delete", "UserGroup", id.ToString(), tenantId: group.TenantId, userId: actorUserId));
        await db.SaveChangesAsync(ct);
    }

    public async Task AddGroupMemberAsync(Guid groupId, Guid membershipId, Guid actorUserId, CancellationToken ct = default)
    {
        var group = await db.UserGroups.FirstOrDefaultAsync(g => g.Id == groupId && !g.IsDeleted, ct)
            ?? throw new AppException("not_found", "Group not found.", 404);
        _ = await db.TenantMemberships.FirstOrDefaultAsync(m => m.Id == membershipId && m.TenantId == group.TenantId, ct)
            ?? throw new AppException("not_found", "Membership not found in tenant.", 404);

        if (await db.UserGroupMembers.AnyAsync(m => m.GroupId == groupId && m.MembershipId == membershipId, ct))
            return;

        db.UserGroupMembers.Add(UserGroupMember.Create(groupId, membershipId, actorUserId));
        await db.SaveChangesAsync(ct);
    }

    public async Task RemoveGroupMemberAsync(Guid groupId, Guid membershipId, Guid actorUserId, CancellationToken ct = default)
    {
        var item = await db.UserGroupMembers.FirstOrDefaultAsync(m => m.GroupId == groupId && m.MembershipId == membershipId, ct);
        if (item is null) return;
        db.UserGroupMembers.Remove(item);
        await db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<PermissionOverrideDto>> ListOverridesAsync(Guid membershipId, CancellationToken ct = default)
    {
        var items = await db.PermissionOverrides.AsNoTracking()
            .Include(o => o.Permission)
            .Where(o => o.MembershipId == membershipId)
            .OrderByDescending(o => o.CreatedAtUtc)
            .ToListAsync(ct);
        return items.Select(MapOverride).ToList();
    }

    public async Task<PermissionOverrideDto> CreateOverrideAsync(CreatePermissionOverrideRequest request, Guid actorUserId, CancellationToken ct = default)
    {
        _ = await db.TenantMemberships.FirstOrDefaultAsync(m => m.Id == request.MembershipId, ct)
            ?? throw new AppException("not_found", "Membership not found.", 404);

        var permission = await db.Permissions.FirstOrDefaultAsync(
            p => p.Code == request.PermissionCode.Trim().ToUpperInvariant(), ct)
            ?? throw new AppException("not_found", "Permission not found.", 404);

        if (!Enum.TryParse<PermissionOverrideEffect>(request.Effect, true, out var effect))
            throw new AppException("validation_failed", "Effect must be Grant or Deny.", 400);

        var o = PermissionOverride.Create(
            request.MembershipId,
            permission.Id,
            effect,
            request.Reason,
            request.EffectiveFromUtc,
            request.EffectiveToUtc,
            actorUserId);

        db.PermissionOverrides.Add(o);
        db.AuditLogs.Add(AuditLog.Create(
            "permission.override.create",
            "PermissionOverride",
            o.Id.ToString(),
            userId: actorUserId,
            membershipId: request.MembershipId,
            newValuesJson: System.Text.Json.JsonSerializer.Serialize(request)));
        await db.SaveChangesAsync(ct);
        await cache.RemoveAsync($"perms:{request.MembershipId}", ct);
        o = await db.PermissionOverrides.Include(x => x.Permission).FirstAsync(x => x.Id == o.Id, ct);
        return MapOverride(o);
    }

    public async Task RevokeOverrideAsync(Guid overrideId, Guid actorUserId, CancellationToken ct = default)
    {
        var o = await db.PermissionOverrides.FirstOrDefaultAsync(x => x.Id == overrideId, ct)
            ?? throw new AppException("not_found", "Override not found.", 404);
        o.Revoke(actorUserId);
        await db.SaveChangesAsync(ct);
        await cache.RemoveAsync($"perms:{o.MembershipId}", ct);
    }

    public async Task<IReadOnlyList<OrganizationDto>> ListOrganizationsAsync(Guid tenantId, CancellationToken ct = default)
    {
        return await db.Organizations.AsNoTracking()
            .Where(o => o.TenantId == tenantId && !o.IsDeleted)
            .OrderBy(o => o.Name)
            .Select(o => new OrganizationDto(o.Id, o.TenantId, o.ParentId, o.Name, o.Code, o.IsActive))
            .ToListAsync(ct);
    }

    public async Task<OrganizationDto> CreateOrganizationAsync(CreateOrganizationRequest request, Guid actorUserId, CancellationToken ct = default)
    {
        _ = await db.Tenants.FirstOrDefaultAsync(t => t.Id == request.TenantId, ct)
            ?? throw new AppException("not_found", "Tenant not found.", 404);

        var org = Organization.Create(request.TenantId, request.Name, request.Code, request.ParentId, actorUserId);
        db.Organizations.Add(org);
        await db.SaveChangesAsync(ct);
        return new OrganizationDto(org.Id, org.TenantId, org.ParentId, org.Name, org.Code, org.IsActive);
    }

    public async Task<PagedResult<AuditLogDto>> ListAuditLogsAsync(
        int page,
        int pageSize,
        Guid? tenantId = null,
        string? action = null,
        CancellationToken ct = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var q = db.AuditLogs.AsNoTracking().AsQueryable();
        if (tenantId.HasValue) q = q.Where(x => x.TenantId == tenantId);
        if (!string.IsNullOrWhiteSpace(action))
        {
            var a = action.Trim().ToLowerInvariant();
            q = q.Where(x => x.Action.ToLower().Contains(a));
        }

        var total = await q.LongCountAsync(ct);
        var items = await q.OrderByDescending(x => x.OccurredAtUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new AuditLogDto(
                x.Id, x.Action, x.EntityType, x.EntityId, x.TenantId, x.UserId,
                x.OccurredAtUtc, x.IpAddress, x.NewValuesJson))
            .ToListAsync(ct);

        return new PagedResult<AuditLogDto>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = total
        };
    }

    public async Task<EffectiveAccessDto> GetEffectiveAccessAsync(Guid membershipId, CancellationToken ct = default)
    {
        _ = await db.TenantMemberships.FirstOrDefaultAsync(m => m.Id == membershipId, ct)
            ?? throw new AppException("not_found", "Membership not found.", 404);

        var roles = await permissionService.GetRoleNamesAsync(membershipId, ct);
        var perms = await permissionService.GetEffectivePermissionsAsync(membershipId, ct);
        var scopes = await ListScopesAsync(membershipId, ct);
        return new EffectiveAccessDto(membershipId, roles.ToList(), perms.ToList(), scopes);
    }

    private static DataScopeDto MapScope(UserDataScope s) => new(
        s.Id, s.MembershipId, s.ScopeType.ToString(), s.ScopeValueId, s.ScopeValueCode,
        s.Label, s.EffectiveFromUtc, s.EffectiveToUtc, s.IsActive, s.IsCurrentlyEffective());

    private static PermissionOverrideDto MapOverride(PermissionOverride o) => new(
        o.Id, o.MembershipId, o.Permission.Code, o.Effect.ToString(), o.Reason,
        o.EffectiveFromUtc, o.EffectiveToUtc, o.IsActive, o.IsCurrentlyEffective());
}
