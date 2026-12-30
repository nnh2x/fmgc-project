using FluentValidation;
using Authentication.Api.Extensions;
using Authentication.Application.Common.Models;
using Authentication.Application.DTOs;
using Authentication.Application.Features.Authentication;
using Authentication.Application.Options;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;

namespace Authentication.Api.Controllers.V1;

[ApiController]
[Route("api/v1/auth")]
[EnableRateLimiting("auth")]
public sealed class AuthController(
    IAuthService authService,
    IValidator<LoginRequest> loginValidator,
    IValidator<TenantLoginRequest> tenantLoginValidator,
    IValidator<ChangePasswordRequest> changePasswordValidator,
    IValidator<ForgotPasswordRequest> forgotPasswordValidator,
    IValidator<ResetPasswordRequest> resetPasswordValidator,
    IValidator<RegisterRequest> registerValidator,
    IValidator<SwitchTenantRequest> switchTenantValidator,
    IValidator<MfaVerifyRequest> mfaValidator,
    IValidator<TenantMfaVerifyRequest> tenantMfaValidator,
    IOptions<SecurityOptions> securityOptions) : ControllerBase
{
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<LoginResponse>>> Login([FromBody] LoginRequest request, CancellationToken ct)
    {
        await loginValidator.ValidateAndThrowAsync(request, ct);
        var result = await authService.LoginAsync(request, HttpContext.GetClientIp(), HttpContext.GetUserAgent(), ct);
        if (result.Tokens?.RefreshToken is not null)
            HttpContext.SetRefreshTokenCookie(result.Tokens.RefreshToken, result.Tokens.RefreshTokenExpiresAtUtc, securityOptions.Value);

        // Prefer cookie transport for refresh tokens in browser clients
        var sanitized = result with
        {
            Tokens = result.Tokens is null ? null : result.Tokens with { RefreshToken = null }
        };
        return Ok(ApiResponse<LoginResponse>.Ok(sanitized, traceId: HttpContext.TraceIdentifier));
    }

    /// <summary>
    /// Tenant-scoped login for other backend services.
    /// Requires TenantId OR TenantSlug; never auto-picks a default tenant.
    /// Returns refresh token in the JSON body (service clients do not rely on cookies).
    /// JWT always includes paired tid + mid (+ tslug) for the resolved tenant only.
    /// </summary>
    [HttpPost("tenant/login")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<TenantLoginResponse>>> TenantLogin(
        [FromBody] TenantLoginRequest request,
        CancellationToken ct)
    {
        await tenantLoginValidator.ValidateAndThrowAsync(request, ct);
        var result = await authService.TenantLoginAsync(
            request, HttpContext.GetClientIp(), HttpContext.GetUserAgent(), ct);

        // Optional cookie for mixed clients; body still keeps refresh token for services
        if (result.Tokens?.RefreshToken is not null)
            HttpContext.SetRefreshTokenCookie(
                result.Tokens.RefreshToken, result.Tokens.RefreshTokenExpiresAtUtc, securityOptions.Value);

        return Ok(ApiResponse<TenantLoginResponse>.Ok(result, traceId: HttpContext.TraceIdentifier));
    }

    [HttpPost("mfa/verify")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<LoginResponse>>> VerifyMfa([FromBody] MfaVerifyRequest request, CancellationToken ct)
    {
        await mfaValidator.ValidateAndThrowAsync(request, ct);
        var result = await authService.VerifyMfaAsync(request, HttpContext.GetClientIp(), HttpContext.GetUserAgent(), ct);
        if (result.Tokens?.RefreshToken is not null)
            HttpContext.SetRefreshTokenCookie(result.Tokens.RefreshToken, result.Tokens.RefreshTokenExpiresAtUtc, securityOptions.Value);

        var sanitized = result with
        {
            Tokens = result.Tokens is null ? null : result.Tokens with { RefreshToken = null }
        };
        return Ok(ApiResponse<LoginResponse>.Ok(sanitized, traceId: HttpContext.TraceIdentifier));
    }

    /// <summary>
    /// Completes MFA for a tenant-scoped login. MFA challenge token already binds tid+mid;
    /// tokens are re-issued only for that same tenant context.
    /// </summary>
    [HttpPost("tenant/mfa/verify")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<TenantLoginResponse>>> TenantVerifyMfa(
        [FromBody] TenantMfaVerifyRequest request,
        CancellationToken ct)
    {
        await tenantMfaValidator.ValidateAndThrowAsync(request, ct);
        var result = await authService.TenantVerifyMfaAsync(
            request, HttpContext.GetClientIp(), HttpContext.GetUserAgent(), ct);

        if (result.Tokens?.RefreshToken is not null)
            HttpContext.SetRefreshTokenCookie(
                result.Tokens.RefreshToken, result.Tokens.RefreshTokenExpiresAtUtc, securityOptions.Value);

        return Ok(ApiResponse<TenantLoginResponse>.Ok(result, traceId: HttpContext.TraceIdentifier));
    }

    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<AuthTokensDto>>> Refresh(
        [FromBody] RefreshTokenRequest? request,
        [FromQuery] bool includeRefreshToken = false,
        CancellationToken ct = default)
    {
        var refreshToken = request?.RefreshToken
                           ?? HttpContext.GetRefreshTokenFromCookie(securityOptions)
                           ?? throw new Application.Common.Exceptions.AuthenticationFailedException("Invalid refresh token.");

        var tokens = await authService.RefreshAsync(refreshToken, HttpContext.GetClientIp(), HttpContext.GetUserAgent(), ct);
        HttpContext.SetRefreshTokenCookie(tokens.RefreshToken!, tokens.RefreshTokenExpiresAtUtc, securityOptions.Value);

        // Service clients: pass includeRefreshToken=true (or send RT only in body) to receive rotated RT in JSON
        var payload = includeRefreshToken || !string.IsNullOrEmpty(request?.RefreshToken)
            ? tokens
            : tokens with { RefreshToken = null };
        return Ok(ApiResponse<AuthTokensDto>.Ok(payload, traceId: HttpContext.TraceIdentifier));
    }

    [HttpPost("logout")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<object>>> Logout([FromBody] LogoutRequest? request, CancellationToken ct)
    {
        var userId = User.GetRequiredUserId();
        var refresh = request?.RefreshToken ?? HttpContext.GetRefreshTokenFromCookie(securityOptions);
        var sessionId = User.TryGetGuidClaim("sid")?.ToString()
                        ?? User.FindFirst("sid")?.Value;
        // session id claim is entity guid; also support opaque session key via tokens
        await authService.LogoutAsync(userId, refresh, null, allDevices: false, ct);
        HttpContext.ClearRefreshTokenCookie(securityOptions.Value);
        return Ok(ApiResponse<object>.Ok(new { }, "Logged out", HttpContext.TraceIdentifier));
    }

    [HttpPost("logout-all")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<object>>> LogoutAll(CancellationToken ct)
    {
        var userId = User.GetRequiredUserId();
        await authService.LogoutAsync(userId, null, null, allDevices: true, ct);
        HttpContext.ClearRefreshTokenCookie(securityOptions.Value);
        return Ok(ApiResponse<object>.Ok(new { }, "Logged out from all devices", HttpContext.TraceIdentifier));
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<UserMeDto>>> Me(CancellationToken ct)
    {
        var userId = User.GetRequiredUserId();
        var tenantId = User.TryGetGuidClaim("tid");
        var membershipId = User.TryGetGuidClaim("mid");
        var me = await authService.GetMeAsync(userId, tenantId, membershipId, ct);
        return Ok(ApiResponse<UserMeDto>.Ok(me, traceId: HttpContext.TraceIdentifier));
    }

    [HttpPost("switch-tenant")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<AuthTokensDto>>> SwitchTenant([FromBody] SwitchTenantRequest request, CancellationToken ct)
    {
        await switchTenantValidator.ValidateAndThrowAsync(request, ct);
        var userId = User.GetRequiredUserId();
        var sessionEntityId = User.TryGetGuidClaim("sid") ?? Guid.Empty;
        var tokens = await authService.SwitchTenantAsync(
            userId,
            sessionEntityId,
            sessionEntityId.ToString(),
            request,
            HttpContext.GetClientIp(),
            ct);
        HttpContext.SetRefreshTokenCookie(tokens.RefreshToken!, tokens.RefreshTokenExpiresAtUtc, securityOptions.Value);
        return Ok(ApiResponse<AuthTokensDto>.Ok(tokens with { RefreshToken = null }, traceId: HttpContext.TraceIdentifier));
    }

    [HttpPost("change-password")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<object>>> ChangePassword([FromBody] ChangePasswordRequest request, CancellationToken ct)
    {
        await changePasswordValidator.ValidateAndThrowAsync(request, ct);
        await authService.ChangePasswordAsync(User.GetRequiredUserId(), request, ct);
        HttpContext.ClearRefreshTokenCookie(securityOptions.Value);
        return Ok(ApiResponse<object>.Ok(new { }, "Password changed. Please sign in again.", HttpContext.TraceIdentifier));
    }

    [HttpPost("forgot-password")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<object>>> ForgotPassword([FromBody] ForgotPasswordRequest request, CancellationToken ct)
    {
        await forgotPasswordValidator.ValidateAndThrowAsync(request, ct);
        await authService.ForgotPasswordAsync(request, HttpContext.GetClientIp(), ct);
        return Ok(ApiResponse<object>.Ok(new { }, "If the account exists, a reset email has been sent.", HttpContext.TraceIdentifier));
    }

    [HttpPost("reset-password")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<object>>> ResetPassword([FromBody] ResetPasswordRequest request, CancellationToken ct)
    {
        await resetPasswordValidator.ValidateAndThrowAsync(request, ct);
        await authService.ResetPasswordAsync(request, HttpContext.GetClientIp(), ct);
        return Ok(ApiResponse<object>.Ok(new { }, "Password has been reset.", HttpContext.TraceIdentifier));
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<LoginResponse>>> Register([FromBody] RegisterRequest request, CancellationToken ct)
    {
        await registerValidator.ValidateAndThrowAsync(request, ct);
        var result = await authService.RegisterAsync(request, HttpContext.GetClientIp(), HttpContext.GetUserAgent(), ct);
        if (result.Tokens?.RefreshToken is not null)
            HttpContext.SetRefreshTokenCookie(result.Tokens.RefreshToken, result.Tokens.RefreshTokenExpiresAtUtc, securityOptions.Value);

        var sanitized = result with
        {
            Tokens = result.Tokens is null ? null : result.Tokens with { RefreshToken = null }
        };
        return Ok(ApiResponse<LoginResponse>.Ok(sanitized, traceId: HttpContext.TraceIdentifier));
    }

    [HttpGet("tenants")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<TenantSummaryDto>>>> MyTenants(CancellationToken ct)
    {
        var tenants = await authService.GetUserTenantsAsync(User.GetRequiredUserId(), ct);
        return Ok(ApiResponse<IReadOnlyList<TenantSummaryDto>>.Ok(tenants, traceId: HttpContext.TraceIdentifier));
    }
}
