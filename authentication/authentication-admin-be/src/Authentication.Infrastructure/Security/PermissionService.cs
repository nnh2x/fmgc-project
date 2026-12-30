using Authentication.Application.Interfaces;
using Authentication.Domain.Enums;
using Authentication.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Authentication.Infrastructure.Security;

public sealed class PermissionService : IPermissionService
{
    private readonly IMemberRoleRepository _memberRoles;
    private readonly AuthenticationDbContext _db;
    private readonly ICacheService _cache;

    public PermissionService(
        IMemberRoleRepository memberRoles,
        AuthenticationDbContext db,
        ICacheService cache)
    {
        _memberRoles = memberRoles;
        _db = db;
        _cache = cache;
    }

    public async Task<IReadOnlyCollection<string>> GetEffectivePermissionsAsync(
        Guid membershipId,
        CancellationToken cancellationToken = default)
    {
        var cacheKey = $"perms:{membershipId}";
        var cached = await _cache.GetAsync<List<string>>(cacheKey, cancellationToken);
        if (cached is not null)
            return cached;

        var memberRoles = await _memberRoles.GetByMembershipIdAsync(membershipId, cancellationToken);
        var granted = memberRoles
            .Where(mr => mr.Role is { IsActive: true })
            .SelectMany(mr => mr.Role.RolePermissions)
            .Where(rp => rp.Permission is { IsActive: true })
            .Select(rp => rp.Permission.Code)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        // Permission overrides (deny wins)
        var now = DateTime.UtcNow;
        var overrides = await _db.PermissionOverrides
            .AsNoTracking()
            .Include(o => o.Permission)
            .Where(o => o.MembershipId == membershipId && o.IsActive)
            .ToListAsync(cancellationToken);

        foreach (var o in overrides.Where(o => o.IsCurrentlyEffective(now)))
        {
            var code = o.Permission?.Code;
            if (string.IsNullOrWhiteSpace(code)) continue;
            if (o.Effect == PermissionOverrideEffect.Deny)
                granted.Remove(code);
            else
                granted.Add(code);
        }

        // Temporary approval delegations → grant delegated permission codes
        var delegated = await _db.ApprovalDelegations
            .AsNoTracking()
            .Where(d => d.ToMembershipId == membershipId && d.IsActive)
            .ToListAsync(cancellationToken);

        foreach (var d in delegated.Where(d => d.IsCurrentlyEffective(now)))
        {
            if (!string.IsNullOrWhiteSpace(d.PermissionCode))
                granted.Add(d.PermissionCode);
        }

        var permissions = granted.OrderBy(c => c).ToList();
        await _cache.SetAsync(cacheKey, permissions, TimeSpan.FromMinutes(10), cancellationToken);
        return permissions;
    }

    public async Task<IReadOnlyCollection<string>> GetRoleNamesAsync(
        Guid membershipId,
        CancellationToken cancellationToken = default)
    {
        var cacheKey = $"roles:{membershipId}";
        var cached = await _cache.GetAsync<List<string>>(cacheKey, cancellationToken);
        if (cached is not null)
            return cached;

        var memberRoles = await _memberRoles.GetByMembershipIdAsync(membershipId, cancellationToken);
        var roles = memberRoles
            .Where(mr => mr.Role is { IsActive: true })
            .Select(mr => mr.Role.Name)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(r => r)
            .ToList();

        await _cache.SetAsync(cacheKey, roles, TimeSpan.FromMinutes(10), cancellationToken);
        return roles;
    }

    public async Task<bool> HasPermissionAsync(
        Guid membershipId,
        string permissionCode,
        CancellationToken cancellationToken = default)
    {
        var permissions = await GetEffectivePermissionsAsync(membershipId, cancellationToken);
        if (permissions.Contains("AUTHENTICATION.ADMIN.FULL", StringComparer.OrdinalIgnoreCase))
            return true;
        return permissions.Contains(permissionCode, StringComparer.OrdinalIgnoreCase);
    }
}
