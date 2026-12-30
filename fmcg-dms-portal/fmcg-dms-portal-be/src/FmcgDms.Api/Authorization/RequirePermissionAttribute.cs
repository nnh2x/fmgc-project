using FmcgDms.Application.Interfaces;
using FmcgDms.Domain.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace FmcgDms.Api.Authorization;

/// <summary>
/// Enforces JWT permission claims issued by Authentication service.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public sealed class RequirePermissionAttribute(params string[] permissions) : Attribute, IAsyncAuthorizationFilter
{
    public string[] Permissions { get; } = permissions is { Length: > 0 }
        ? permissions
        : throw new ArgumentException("At least one permission is required.");

    public Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        var user = context.HttpContext.User;
        if (user.Identity?.IsAuthenticated != true)
        {
            context.Result = new UnauthorizedResult();
            return Task.CompletedTask;
        }

        var current = context.HttpContext.RequestServices.GetRequiredService<ICurrentUser>();
        if (current.IsSuperAdmin || current.HasAnyPermission(Permissions) ||
            current.HasPermission(DmsPermissionCatalog.AdminFull))
            return Task.CompletedTask;

        context.Result = new ForbidResult();
        return Task.CompletedTask;
    }
}
