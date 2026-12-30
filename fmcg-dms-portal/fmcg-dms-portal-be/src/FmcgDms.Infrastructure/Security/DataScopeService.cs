using FmcgDms.Application.Authorization;
using FmcgDms.Application.Interfaces;
using FmcgDms.Domain.Enums;
using FmcgDms.Domain.Exceptions;

namespace FmcgDms.Infrastructure.Security;

public sealed class DataScopeService(
    ICurrentUser currentUser,
    IUserDataScopeRepository scopeRepo) : IDataScopeService
{
    public async Task<DataScopeSnapshot> GetEffectiveScopesAsync(CancellationToken ct = default)
    {
        if (currentUser.IsSuperAdmin)
            return Unrestricted();

        // Tenant-level roles without local scopes are unrestricted within tenant
        if (currentUser.Roles.Any(r =>
                r.Equals("Tenant Admin", StringComparison.OrdinalIgnoreCase) ||
                r.Equals("Super Admin", StringComparison.OrdinalIgnoreCase) ||
                r.Equals("DMS Manager", StringComparison.OrdinalIgnoreCase) ||
                r.Equals("DMS Admin", StringComparison.OrdinalIgnoreCase)))
            return Unrestricted();

        if (currentUser.TenantId is null || currentUser.UserId is null)
            return Unrestricted(); // fail-open only for missing identity handled elsewhere; treat as tenant-wide if no scopes

        var scopes = await scopeRepo.ListActiveForUserAsync(currentUser.TenantId.Value, currentUser.UserId.Value, ct);
        if (scopes.Count == 0)
            return Unrestricted(); // no explicit scopes => tenant-wide (least surprise for bootstrap)

        if (scopes.Any(s => s.ScopeType is DataScopeType.Global or DataScopeType.Tenant))
            return Unrestricted();

        var distributors = scopes
            .Where(s => s.ScopeType == DataScopeType.Distributor && s.ScopeEntityId.HasValue)
            .Select(s => s.ScopeEntityId!.Value)
            .ToHashSet();

        var regions = scopes
            .Where(s => s.ScopeType is DataScopeType.Region or DataScopeType.Area && !string.IsNullOrWhiteSpace(s.ScopeKey))
            .Select(s => s.ScopeKey!)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var assigned = scopes
            .Where(s => s.ScopeType is DataScopeType.Assigned or DataScopeType.Own && s.ScopeEntityId.HasValue)
            .Select(s => s.ScopeEntityId!.Value)
            .ToHashSet();

        // Also parse JWT claims "scope" if present: DISTRIBUTOR:{guid} or REGION:HN
        foreach (var claim in currentUser.Permissions) { } // permissions not scopes

        return new DataScopeSnapshot(false, distributors, regions, assigned);
    }

    public async Task EnsureDistributorAccessAsync(Guid distributorId, CancellationToken ct = default)
    {
        var scope = await GetEffectiveScopesAsync(ct);
        if (scope.IsUnrestricted) return;
        if (scope.DistributorIds.Count == 0 && scope.RegionCodes.Count == 0) return;
        if (scope.DistributorIds.Contains(distributorId)) return;
        throw new ForbiddenException("Distributor is outside your data scope.");
    }

    public async Task EnsureOutletAccessAsync(Guid outletId, Guid distributorId, string? regionCode, CancellationToken ct = default)
    {
        var scope = await GetEffectiveScopesAsync(ct);
        if (scope.IsUnrestricted) return;
        if (scope.AssignedEntityIds.Contains(outletId)) return;
        if (scope.DistributorIds.Count > 0 && !scope.DistributorIds.Contains(distributorId))
            throw new ForbiddenException("Outlet distributor is outside your data scope.");
        if (scope.RegionCodes.Count > 0 && (regionCode is null || !scope.RegionCodes.Contains(regionCode)))
            throw new ForbiddenException("Outlet region is outside your data scope.");
    }

    private static DataScopeSnapshot Unrestricted() =>
        new(true, new HashSet<Guid>(), new HashSet<string>(StringComparer.OrdinalIgnoreCase), new HashSet<Guid>());
}
