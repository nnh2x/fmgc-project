namespace Authentication.Application.Interfaces;

public sealed record AccessTokenClaims(
    Guid UserId,
    Guid? TenantId,
    Guid? MembershipId,
    Guid SessionId,
    string Email,
    IReadOnlyCollection<string> Roles,
    IReadOnlyCollection<string> Permissions,
    string? Jti = null,
    /// <summary>Optional tenant slug claim (tslug) for downstream services.</summary>
    string? TenantSlug = null);

public sealed record TokenPair(
    string AccessToken,
    string RefreshToken,
    DateTime AccessTokenExpiresAtUtc,
    DateTime RefreshTokenExpiresAtUtc,
    string SessionId);

public interface ITokenService
{
    string CreateAccessToken(AccessTokenClaims claims, out string jti, out DateTime expiresAtUtc);
    string CreateMfaChallengeToken(Guid userId, Guid? tenantId, Guid? membershipId, out DateTime expiresAtUtc);
    bool TryValidateMfaChallengeToken(string token, out Guid userId, out Guid? tenantId, out Guid? membershipId);
    string GenerateSecureToken(int bytes = 64);
    string HashToken(string token);
}
