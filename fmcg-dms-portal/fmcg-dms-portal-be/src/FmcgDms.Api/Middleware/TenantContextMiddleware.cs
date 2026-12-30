using FmcgDms.Application.Interfaces;

namespace FmcgDms.Api.Middleware;

/// <summary>
/// Resolves tenant from JWT claim tid or X-Tenant-Id header (must match JWT when both present).
/// </summary>
public sealed class TenantContextMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, ITenantContext tenantContext, ICurrentUser currentUser)
    {
        Guid? fromJwt = currentUser.TenantId;
        Guid? fromHeader = null;
        if (context.Request.Headers.TryGetValue("X-Tenant-Id", out var header) &&
            Guid.TryParse(header.ToString(), out var hid))
            fromHeader = hid;

        if (fromJwt.HasValue && fromHeader.HasValue && fromJwt != fromHeader)
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            await context.Response.WriteAsJsonAsync(new { success = false, message = "Tenant header does not match token." });
            return;
        }

        var tenantId = fromJwt ?? fromHeader;
        if (tenantId.HasValue)
            tenantContext.SetTenant(tenantId.Value);

        await next(context);
    }
}
