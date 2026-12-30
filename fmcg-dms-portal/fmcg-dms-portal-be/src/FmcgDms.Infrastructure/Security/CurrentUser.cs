using System.Security.Claims;
using FmcgDms.Application.Interfaces;
using FmcgDms.Domain.Authorization;
using Microsoft.AspNetCore.Http;

namespace FmcgDms.Infrastructure.Security;

public sealed class CurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    private ClaimsPrincipal? User => accessor.HttpContext?.User;

    public bool IsAuthenticated => User?.Identity?.IsAuthenticated == true;

    public Guid? UserId => Guid.TryParse(User?.FindFirstValue("sub") ?? User?.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

    public Guid? TenantId => Guid.TryParse(User?.FindFirstValue("tid"), out var id) ? id : null;

    public Guid? MembershipId => Guid.TryParse(User?.FindFirstValue("mid"), out var id) ? id : null;

    public string? Email => User?.FindFirstValue("email") ?? User?.FindFirstValue(ClaimTypes.Email);

    public IReadOnlyCollection<string> Roles =>
        User?.FindAll(ClaimTypes.Role).Select(c => c.Value).ToArray() ?? [];

    public IReadOnlyCollection<string> Permissions =>
        User?.FindAll("perm").Select(c => c.Value).ToArray() ?? [];

    public bool IsSuperAdmin =>
        Roles.Contains("Super Admin", StringComparer.OrdinalIgnoreCase) ||
        HasPermission(DmsPermissionCatalog.AdminFull);

    public bool HasPermission(string permission) =>
        IsSuperAdmin || Permissions.Contains(permission, StringComparer.OrdinalIgnoreCase);

    public bool HasAnyPermission(params string[] permissions) =>
        IsSuperAdmin || permissions.Any(HasPermission);
}

public sealed class TenantContext : ITenantContext
{
    private Guid? _tenantId;
    public Guid? TenantId => _tenantId;
    public void SetTenant(Guid tenantId) => _tenantId = tenantId;
}
