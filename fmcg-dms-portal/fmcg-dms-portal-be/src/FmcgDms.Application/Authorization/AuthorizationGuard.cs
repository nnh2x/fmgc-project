using FmcgDms.Application.Interfaces;
using FmcgDms.Domain.Exceptions;

namespace FmcgDms.Application.Authorization;

public sealed class AuthorizationGuard(ICurrentUser currentUser, ITenantContext tenantContext) : IAuthorizationGuard
{
    public void RequireAuthenticated()
    {
        if (!currentUser.IsAuthenticated)
            throw new UnauthorizedDomainException();
    }

    public void RequirePermission(params string[] permissions)
    {
        RequireAuthenticated();
        if (currentUser.IsSuperAdmin) return;
        if (!currentUser.HasAnyPermission(permissions))
            throw new ForbiddenException($"Missing permission: {string.Join(" | ", permissions)}");
    }

    public Guid RequireTenantId()
    {
        RequireAuthenticated();
        return tenantContext.TenantId ?? currentUser.TenantId
            ?? throw new ForbiddenException("Tenant context is required.");
    }

    public Guid RequireUserId()
    {
        RequireAuthenticated();
        return currentUser.UserId
            ?? throw new UnauthorizedDomainException("User id missing from token.");
    }
}
