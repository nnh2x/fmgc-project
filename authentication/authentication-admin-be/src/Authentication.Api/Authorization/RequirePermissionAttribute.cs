using System.Security.Claims;
using Authentication.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Authentication.Api.Authorization;

/// <summary>
/// Requires the caller to have ANY of the listed permissions (OR).
/// AUTHENTICATION.ADMIN.FULL and Super Admin always pass.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public sealed class RequirePermissionAttribute : Attribute, IAsyncAuthorizationFilter
{
    public string[] Permissions { get; }

    public RequirePermissionAttribute(params string[] permissions)
    {
        if (permissions is null || permissions.Length == 0)
            throw new ArgumentException("At least one permission is required.", nameof(permissions));
        Permissions = permissions;
    }

    /// <summary>Backward-compatible single permission accessor.</summary>
    public string Permission => Permissions[0];

    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        var user = context.HttpContext.User;
        if (user.Identity?.IsAuthenticated != true)
        {
            context.Result = new UnauthorizedResult();
            return;
        }

        var claimPerms = user.FindAll("perm").Select(c => c.Value).ToHashSet(StringComparer.OrdinalIgnoreCase);
        if (claimPerms.Contains("AUTHENTICATION.ADMIN.FULL") || Permissions.Any(p => claimPerms.Contains(p)))
            return;

        if (user.IsInRole("Super Admin"))
            return;

        var membershipIdClaim = user.FindFirst("mid")?.Value;
        if (!Guid.TryParse(membershipIdClaim, out var membershipId))
        {
            context.Result = new ForbidResult();
            return;
        }

        var permissionService = context.HttpContext.RequestServices.GetRequiredService<IPermissionService>();
        foreach (var permission in Permissions)
        {
            if (await permissionService.HasPermissionAsync(membershipId, permission, context.HttpContext.RequestAborted))
                return;
        }

        context.Result = new ForbidResult();
    }
}

public sealed class PermissionAuthorizationHandler : AuthorizationHandler<PermissionRequirement>
{
    private readonly IPermissionService _permissionService;

    public PermissionAuthorizationHandler(IPermissionService permissionService)
    {
        _permissionService = permissionService;
    }

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PermissionRequirement requirement)
    {
        if (context.User.IsInRole("Super Admin") ||
            context.User.HasClaim("perm", "AUTHENTICATION.ADMIN.FULL") ||
            context.User.HasClaim("perm", requirement.Permission))
        {
            context.Succeed(requirement);
            return;
        }

        var mid = context.User.FindFirst("mid")?.Value;
        if (!Guid.TryParse(mid, out var membershipId))
            return;

        if (await _permissionService.HasPermissionAsync(membershipId, requirement.Permission))
            context.Succeed(requirement);
    }
}

public sealed class PermissionRequirement : IAuthorizationRequirement
{
    public string Permission { get; }
    public PermissionRequirement(string permission) => Permission = permission;
}

public static class AuthorizationExtensions
{
    public static AuthorizationPolicyBuilder RequirePermission(this AuthorizationPolicyBuilder builder, string permission)
    {
        builder.AddRequirements(new PermissionRequirement(permission));
        return builder;
    }
}
