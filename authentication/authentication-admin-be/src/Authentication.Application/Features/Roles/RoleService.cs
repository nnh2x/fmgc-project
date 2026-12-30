using Authentication.Application.Common.Exceptions;
using Authentication.Application.DTOs;
using Authentication.Application.Interfaces;
using Authentication.Domain.Entities;
using Authentication.Domain.Enums;

namespace Authentication.Application.Features.Roles;

public interface IRoleService
{
    Task<IReadOnlyList<RoleDto>> ListAsync(Guid? tenantId, CancellationToken ct = default);
    Task<RoleDto> GetAsync(Guid id, CancellationToken ct = default);
    Task<RoleDto> CreateAsync(CreateRoleRequest request, Guid actorUserId, CancellationToken ct = default);
    Task<RoleDto> UpdateAsync(Guid id, UpdateRoleRequest request, Guid actorUserId, CancellationToken ct = default);
    Task DeleteAsync(Guid id, Guid actorUserId, CancellationToken ct = default);
    Task AssignPermissionsAsync(Guid roleId, AssignPermissionsRequest request, Guid actorUserId, CancellationToken ct = default);
    Task AssignRoleToMemberAsync(Guid membershipId, Guid roleId, Guid actorUserId, CancellationToken ct = default);
    Task RemoveRoleFromMemberAsync(Guid membershipId, Guid roleId, Guid actorUserId, CancellationToken ct = default);
    Task<IReadOnlyList<PermissionDto>> ListPermissionsAsync(CancellationToken ct = default);
    Task<RoleDto> CloneAsync(Guid sourceRoleId, CloneRoleRequest request, Guid actorUserId, CancellationToken ct = default);
}

public sealed class RoleService : IRoleService
{
    private readonly IRoleRepository _roles;
    private readonly IPermissionRepository _permissions;
    private readonly IRolePermissionRepository _rolePermissions;
    private readonly IMemberRoleRepository _memberRoles;
    private readonly IMembershipRepository _memberships;
    private readonly IAuditLogRepository _auditLogs;
    private readonly ICacheService _cache;
    private readonly IUnitOfWork _uow;

    public RoleService(
        IRoleRepository roles,
        IPermissionRepository permissions,
        IRolePermissionRepository rolePermissions,
        IMemberRoleRepository memberRoles,
        IMembershipRepository memberships,
        IAuditLogRepository auditLogs,
        ICacheService cache,
        IUnitOfWork uow)
    {
        _roles = roles;
        _permissions = permissions;
        _rolePermissions = rolePermissions;
        _memberRoles = memberRoles;
        _memberships = memberships;
        _auditLogs = auditLogs;
        _cache = cache;
        _uow = uow;
    }

    public async Task<IReadOnlyList<RoleDto>> ListAsync(Guid? tenantId, CancellationToken ct = default)
    {
        var system = await _roles.GetSystemRolesAsync(ct);
        var list = system.ToList();
        if (tenantId.HasValue)
            list.AddRange(await _roles.GetTenantRolesAsync(tenantId.Value, ct));

        var result = new List<RoleDto>();
        foreach (var role in list)
            result.Add(await MapAsync(role, ct));
        return result;
    }

    public async Task<RoleDto> GetAsync(Guid id, CancellationToken ct = default)
    {
        var role = await _roles.GetWithPermissionsAsync(id, ct)
            ?? throw new AppException("not_found", "Role not found.", 404);
        return await MapAsync(role, ct);
    }

    public async Task<RoleDto> CreateAsync(CreateRoleRequest request, Guid actorUserId, CancellationToken ct = default)
    {
        Role role;
        if (request.TenantId.HasValue)
        {
            var existing = await _roles.GetByNameAsync(request.Name, request.TenantId, ct);
            if (existing is not null)
                throw new AppException("conflict", "Role name already exists in tenant.", 409);
            role = Role.CreateTenant(request.TenantId.Value, request.Name, request.Description);
        }
        else
        {
            throw new AppException("forbidden", "Only tenant-scoped custom roles can be created via API.", 403);
        }

        await _roles.AddAsync(role, ct);
        await _auditLogs.AddAsync(AuditLog.Create(
            "role.create",
            "Role",
            role.Id.ToString(),
            tenantId: role.TenantId,
            userId: actorUserId), ct);
        await _uow.SaveChangesAsync(ct);
        return await MapAsync(role, ct);
    }

    public async Task<RoleDto> UpdateAsync(Guid id, UpdateRoleRequest request, Guid actorUserId, CancellationToken ct = default)
    {
        var role = await _roles.GetByIdAsync(id, ct)
            ?? throw new AppException("not_found", "Role not found.", 404);

        role.Update(request.Name, request.Description, actorUserId);
        _roles.Update(role);
        await _auditLogs.AddAsync(AuditLog.Create(
            "role.update",
            "Role",
            role.Id.ToString(),
            tenantId: role.TenantId,
            userId: actorUserId), ct);
        await _uow.SaveChangesAsync(ct);
        await InvalidatePermissionCachesAsync(ct);
        return await MapAsync(role, ct);
    }

    public async Task DeleteAsync(Guid id, Guid actorUserId, CancellationToken ct = default)
    {
        var role = await _roles.GetByIdAsync(id, ct)
            ?? throw new AppException("not_found", "Role not found.", 404);

        role.EnsureNotSystem();
        _roles.Remove(role);
        await _auditLogs.AddAsync(AuditLog.Create(
            "role.delete",
            "Role",
            role.Id.ToString(),
            tenantId: role.TenantId,
            userId: actorUserId), ct);
        await _uow.SaveChangesAsync(ct);
        await InvalidatePermissionCachesAsync(ct);
    }

    public async Task AssignPermissionsAsync(Guid roleId, AssignPermissionsRequest request, Guid actorUserId, CancellationToken ct = default)
    {
        var role = await _roles.GetWithPermissionsAsync(roleId, ct)
            ?? throw new AppException("not_found", "Role not found.", 404);

        if (role.IsSystem && role.Scope == RoleScope.System)
            throw new AppException("forbidden", "System role permissions are managed by the platform.", 403);

        // Full replace: keep only requested codes so UI edit can add/remove safely
        var desired = request.PermissionCodes
            .Where(c => !string.IsNullOrWhiteSpace(c))
            .Select(c => c.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var existingByCode = role.RolePermissions
            .Where(rp => rp.Permission is not null)
            .GroupBy(rp => rp.Permission.Code, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

        // Remove permissions no longer selected
        foreach (var (code, rp) in existingByCode)
        {
            if (desired.Contains(code)) continue;
            await _rolePermissions.RemoveAsync(roleId, rp.PermissionId, ct);
        }

        // Add newly selected permissions
        foreach (var code in desired)
        {
            if (existingByCode.ContainsKey(code)) continue;
            var permission = await _permissions.GetByCodeAsync(code, ct)
                ?? throw new AppException("not_found", $"Permission '{code}' not found.", 404);
            await _rolePermissions.AddAsync(RolePermission.Create(roleId, permission.Id, actorUserId), ct);
        }

        await _auditLogs.AddAsync(AuditLog.Create(
            "role.permissions.assign",
            "Role",
            roleId.ToString(),
            tenantId: role.TenantId,
            userId: actorUserId,
            newValuesJson: System.Text.Json.JsonSerializer.Serialize(desired.OrderBy(c => c).ToList())), ct);

        await _uow.SaveChangesAsync(ct);
        await InvalidatePermissionCachesAsync(ct);
    }

    public async Task AssignRoleToMemberAsync(Guid membershipId, Guid roleId, Guid actorUserId, CancellationToken ct = default)
    {
        var membership = await _memberships.GetByIdAsync(membershipId, ct)
            ?? throw new AppException("not_found", "Membership not found.", 404);

        var role = await _roles.GetByIdAsync(roleId, ct)
            ?? throw new AppException("not_found", "Role not found.", 404);

        if (role.TenantId is not null && role.TenantId != membership.TenantId)
            throw new AppException("forbidden", "Role does not belong to this tenant.", 403);

        if (await _memberRoles.ExistsAsync(membershipId, roleId, ct))
            return;

        await _memberRoles.AddAsync(MemberRole.Create(membershipId, roleId, actorUserId), ct);
        await _auditLogs.AddAsync(AuditLog.Create(
            "member.role.assign",
            "MemberRole",
            $"{membershipId}:{roleId}",
            tenantId: membership.TenantId,
            userId: actorUserId,
            membershipId: membershipId), ct);
        await _uow.SaveChangesAsync(ct);
        await _cache.RemoveAsync($"perms:{membershipId}", ct);
        await _cache.RemoveAsync($"roles:{membershipId}", ct);
    }

    public async Task RemoveRoleFromMemberAsync(Guid membershipId, Guid roleId, Guid actorUserId, CancellationToken ct = default)
    {
        var membership = await _memberships.GetByIdAsync(membershipId, ct)
            ?? throw new AppException("not_found", "Membership not found.", 404);

        await _memberRoles.RemoveAsync(membershipId, roleId, ct);
        await _auditLogs.AddAsync(AuditLog.Create(
            "member.role.remove",
            "MemberRole",
            $"{membershipId}:{roleId}",
            tenantId: membership.TenantId,
            userId: actorUserId,
            membershipId: membershipId), ct);
        await _uow.SaveChangesAsync(ct);
        await _cache.RemoveAsync($"perms:{membershipId}", ct);
        await _cache.RemoveAsync($"roles:{membershipId}", ct);
    }

    public async Task<RoleDto> CloneAsync(Guid sourceRoleId, CloneRoleRequest request, Guid actorUserId, CancellationToken ct = default)
    {
        var source = await _roles.GetWithPermissionsAsync(sourceRoleId, ct)
            ?? throw new AppException("not_found", "Source role not found.", 404);

        var tenantId = request.TenantId ?? source.TenantId
            ?? throw new AppException("validation_failed", "TenantId is required to clone a role.", 400);

        var name = string.IsNullOrWhiteSpace(request.Name)
            ? $"{source.Name} (copy)"
            : request.Name.Trim();

        var existing = await _roles.GetByNameAsync(name, tenantId, ct);
        if (existing is not null)
            throw new AppException("conflict", "Role name already exists in tenant.", 409);

        var clone = Role.CreateTenant(tenantId, name, source.Description);
        await _roles.AddAsync(clone, ct);
        await _uow.SaveChangesAsync(ct);

        var codes = source.RolePermissions
            .Select(rp => rp.Permission?.Code)
            .Where(c => !string.IsNullOrWhiteSpace(c))
            .Cast<string>()
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (codes.Count > 0)
            await AssignPermissionsAsync(clone.Id, new AssignPermissionsRequest(codes), actorUserId, ct);

        await _auditLogs.AddAsync(AuditLog.Create(
            "role.clone",
            "Role",
            clone.Id.ToString(),
            tenantId: tenantId,
            userId: actorUserId,
            newValuesJson: System.Text.Json.JsonSerializer.Serialize(new { sourceRoleId, name })), ct);
        await _uow.SaveChangesAsync(ct);

        return await GetAsync(clone.Id, ct);
    }

    public async Task<IReadOnlyList<PermissionDto>> ListPermissionsAsync(CancellationToken ct = default)
    {
        var permissions = await _permissions.GetAllAsync(ct);
        return permissions.Select(p => new PermissionDto(
            p.Id, p.Code, p.Name, p.Description, p.Module, p.Resource, p.Action, p.IsSystem, p.IsActive)).ToList();
    }

    private async Task<RoleDto> MapAsync(Role role, CancellationToken ct)
    {
        var withPerms = role.RolePermissions.Count > 0
            ? role
            : await _roles.GetWithPermissionsAsync(role.Id, ct) ?? role;

        var codes = withPerms.RolePermissions
            .Select(rp => rp.Permission?.Code)
            .Where(c => c is not null)
            .Cast<string>()
            .OrderBy(c => c)
            .ToList();

        return new RoleDto(
            role.Id,
            role.Name,
            role.Description,
            role.Scope.ToString(),
            role.TenantId,
            role.IsSystem,
            role.IsDefault,
            role.IsActive,
            codes);
    }

    private Task InvalidatePermissionCachesAsync(CancellationToken ct) =>
        _cache.RemoveByPrefixAsync("perms:", ct);
}
