using FmcgDms.Domain.Enums;

namespace FmcgDms.Application.Authorization;

public sealed record DataScopeSnapshot(
    bool IsUnrestricted,
    IReadOnlySet<Guid> DistributorIds,
    IReadOnlySet<string> RegionCodes,
    IReadOnlySet<Guid> AssignedEntityIds);

public interface IDataScopeService
{
    Task<DataScopeSnapshot> GetEffectiveScopesAsync(CancellationToken ct = default);
    Task EnsureDistributorAccessAsync(Guid distributorId, CancellationToken ct = default);
    Task EnsureOutletAccessAsync(Guid outletId, Guid distributorId, string? regionCode, CancellationToken ct = default);
}

public interface IAuthorizationGuard
{
    void RequireAuthenticated();
    void RequirePermission(params string[] permissions);
    Guid RequireTenantId();
    Guid RequireUserId();
}
