using System.Security.Claims;
using Authentication.Application.Interfaces;

namespace Authentication.Api.Middleware;

public sealed class TenantContextMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, ITenantContextSetter setter)
    {
        if (context.User.Identity?.IsAuthenticated == true)
        {
            var sub = context.User.FindFirstValue("sub")
                      ?? context.User.FindFirstValue(ClaimTypes.NameIdentifier);
            Guid? userId = Guid.TryParse(sub, out var uid) ? uid : null;
            Guid? tenantId = Guid.TryParse(context.User.FindFirstValue("tid"), out var tid) ? tid : null;
            Guid? membershipId = Guid.TryParse(context.User.FindFirstValue("mid"), out var mid) ? mid : null;
            Guid? sessionId = Guid.TryParse(context.User.FindFirstValue("sid"), out var sid) ? sid : null;

            var roles = context.User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToArray();
            var permissions = context.User.FindAll("perm").Select(c => c.Value).ToArray();

            if (userId.HasValue)
            {
                setter.Set(userId.Value, tenantId, membershipId, sessionId, roles, permissions);
            }
        }

        try
        {
            await next(context);
        }
        finally
        {
            setter.Clear();
        }
    }
}
