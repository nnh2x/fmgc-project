using System.Security.Claims;
using Authentication.Application.Options;
using Microsoft.Extensions.Options;

namespace Authentication.Api.Extensions;

public static class HttpContextExtensions
{
    public static string? GetClientIp(this HttpContext context) =>
        context.Connection.RemoteIpAddress?.ToString();

    public static string? GetUserAgent(this HttpContext context) =>
        context.Request.Headers.UserAgent.ToString();

    public static Guid GetRequiredUserId(this ClaimsPrincipal user)
    {
        var sub = user.FindFirstValue("sub") ?? user.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(sub, out var id))
            throw new UnauthorizedAccessException();
        return id;
    }

    public static Guid? TryGetGuidClaim(this ClaimsPrincipal user, string claimType) =>
        Guid.TryParse(user.FindFirstValue(claimType), out var id) ? id : null;

    public static void SetRefreshTokenCookie(this HttpContext context, string refreshToken, DateTime expiresAtUtc, SecurityOptions options)
    {
        context.Response.Cookies.Append(options.RefreshTokenCookieName, refreshToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = options.UseSecureCookies,
            SameSite = SameSiteMode.Strict,
            Expires = expiresAtUtc,
            Domain = options.CookieDomain,
            Path = "/api/v1/auth",
            IsEssential = true
        });
    }

    public static void ClearRefreshTokenCookie(this HttpContext context, SecurityOptions options)
    {
        context.Response.Cookies.Delete(options.RefreshTokenCookieName, new CookieOptions
        {
            HttpOnly = true,
            Secure = options.UseSecureCookies,
            SameSite = SameSiteMode.Strict,
            Domain = options.CookieDomain,
            Path = "/api/v1/auth"
        });
    }

    public static string? GetRefreshTokenFromCookie(this HttpContext context, IOptions<SecurityOptions> options) =>
        context.Request.Cookies.TryGetValue(options.Value.RefreshTokenCookieName, out var token) ? token : null;
}
