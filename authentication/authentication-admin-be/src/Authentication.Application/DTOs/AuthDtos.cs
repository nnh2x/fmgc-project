namespace Authentication.Application.DTOs;

public sealed record LoginRequest(
    string Email,
    string Password,
    Guid? TenantId = null,
    string? DeviceName = null,
    string? DeviceFingerprint = null);

/// <summary>
/// Service-to-service / tenant-scoped login. Tenant is REQUIRED (id or slug) so callers
/// never receive tokens for an unintended tenant when a user belongs to many.
/// </summary>
public sealed record TenantLoginRequest(
    string Email,
    string Password,
    /// <summary>Preferred stable id. Mutually exclusive with <see cref="TenantSlug"/>.</summary>
    Guid? TenantId = null,
    /// <summary>Human-readable tenant key. Mutually exclusive with <see cref="TenantId"/>.</summary>
    string? TenantSlug = null,
    /// <summary>Calling service identifier for audit (e.g. procurement-api).</summary>
    string? ClientId = null,
    string? DeviceName = null,
    string? DeviceFingerprint = null);

public sealed record TenantMfaVerifyRequest(
    string MfaToken,
    string Code,
    string? ClientId = null,
    bool RememberDevice = false,
    string? DeviceName = null,
    string? DeviceFingerprint = null);

public sealed record MfaVerifyRequest(
    string MfaToken,
    string Code,
    bool RememberDevice = false,
    string? DeviceName = null,
    string? DeviceFingerprint = null);

public sealed record RefreshTokenRequest(string? RefreshToken = null);

public sealed record LogoutRequest(string? RefreshToken = null);

public sealed record SwitchTenantRequest(Guid TenantId);

public sealed record ChangePasswordRequest(
    string CurrentPassword,
    string NewPassword);

public sealed record ForgotPasswordRequest(string Email);

public sealed record ResetPasswordRequest(
    string Token,
    string NewPassword);

public sealed record RegisterRequest(
    string Email,
    string Password,
    string? FirstName = null,
    string? LastName = null,
    string? TenantName = null);

public sealed record AuthTokensDto(
    string AccessToken,
    string? RefreshToken,
    DateTime AccessTokenExpiresAtUtc,
    DateTime RefreshTokenExpiresAtUtc,
    string TokenType,
    string SessionId);

public sealed record TenantSummaryDto(
    Guid Id,
    string Name,
    string Slug,
    Guid MembershipId,
    string MembershipStatus,
    bool IsDefault,
    IReadOnlyList<string> Roles);

public sealed record LoginResponse(
    bool RequiresMfa,
    string? MfaToken,
    AuthTokensDto? Tokens,
    UserMeDto? User,
    IReadOnlyList<TenantSummaryDto>? Tenants,
    Guid? SelectedTenantId);

/// <summary>
/// Bound tenant context always present after successful tenant login (and mirrored in JWT tid/mid/tslug).
/// </summary>
public sealed record TenantBoundContextDto(
    Guid TenantId,
    string TenantSlug,
    string TenantName,
    Guid MembershipId,
    IReadOnlyList<string> Roles,
    IReadOnlyList<string> Permissions);

/// <summary>
/// Response for tenant-scoped login used by other services.
/// Refresh token is returned in the body (not cookie-only) for non-browser clients.
/// </summary>
public sealed record TenantLoginResponse(
    bool RequiresMfa,
    string? MfaToken,
    AuthTokensDto? Tokens,
    UserMeDto? User,
    TenantBoundContextDto? Tenant);

public sealed record UserMeDto(
    Guid Id,
    string Email,
    bool EmailConfirmed,
    string Status,
    string? FirstName,
    string? LastName,
    string? DisplayName,
    Guid? TenantId,
    Guid? MembershipId,
    IReadOnlyList<string> Roles,
    IReadOnlyList<string> Permissions,
    bool MfaEnabled);
