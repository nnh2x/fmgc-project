using FmcgDms.Application.Authorization;
using FmcgDms.Application.DTOs;
using FmcgDms.Application.Interfaces;

namespace FmcgDms.Application.Modules.Platform.Access;

public interface IAccessContextService
{
    Task<AccessContextDto> GetAsync(CancellationToken ct = default);
}

public sealed class AccessContextService(
    ICurrentUser currentUser,
    IDataScopeService scopes,
    IAuthorizationGuard guard) : IAccessContextService
{
    public async Task<AccessContextDto> GetAsync(CancellationToken ct = default)
    {
        guard.RequireAuthenticated();
        var scope = await scopes.GetEffectiveScopesAsync(ct);
        return new AccessContextDto(
            currentUser.UserId,
            currentUser.TenantId,
            currentUser.MembershipId,
            currentUser.Email,
            currentUser.Roles.ToList(),
            currentUser.Permissions.ToList(),
            currentUser.IsSuperAdmin,
            scope.IsUnrestricted,
            scope.DistributorIds.ToList(),
            scope.RegionCodes.ToList());
    }
}
