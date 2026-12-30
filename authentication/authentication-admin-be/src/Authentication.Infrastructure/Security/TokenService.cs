using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Authentication.Application.Interfaces;
using Authentication.Application.Options;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Authentication.Infrastructure.Security;

public sealed class TokenService : ITokenService
{
    private readonly JwtOptions _options;
    private readonly JwtSecurityTokenHandler _handler = new() { MapInboundClaims = false };

    public TokenService(IOptions<JwtOptions> options)
    {
        _options = options.Value;
        if (string.IsNullOrWhiteSpace(_options.SigningKey))
            throw new InvalidOperationException("Jwt:SigningKey is not configured.");
    }

    public string CreateAccessToken(AccessTokenClaims claims, out string jti, out DateTime expiresAtUtc)
    {
        jti = Guid.NewGuid().ToString("N");
        expiresAtUtc = DateTime.UtcNow.AddMinutes(_options.AccessTokenMinutes);

        var claimList = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, claims.UserId.ToString()),
            new(JwtRegisteredClaimNames.Email, claims.Email),
            new(JwtRegisteredClaimNames.Jti, jti),
            new(JwtRegisteredClaimNames.Iat, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64),
            new("sid", claims.SessionId.ToString())
        };

        if (claims.TenantId.HasValue)
            claimList.Add(new Claim("tid", claims.TenantId.Value.ToString()));
        if (claims.MembershipId.HasValue)
            claimList.Add(new Claim("mid", claims.MembershipId.Value.ToString()));
        if (!string.IsNullOrWhiteSpace(claims.TenantSlug))
            claimList.Add(new Claim("tslug", claims.TenantSlug.Trim().ToLowerInvariant()));

        // Tenant-scoped tokens must always carry tid + mid together to avoid ambiguous context
        if (claims.TenantId.HasValue != claims.MembershipId.HasValue)
            throw new InvalidOperationException("Access tokens must include both tid and mid, or neither.");

        foreach (var role in claims.Roles.Distinct(StringComparer.OrdinalIgnoreCase))
            claimList.Add(new Claim(ClaimTypes.Role, role));

        // Embed permissions when set is small; large sets should use permission cache + mid lookup
        foreach (var permission in claims.Permissions.Distinct(StringComparer.OrdinalIgnoreCase).Take(100))
            claimList.Add(new Claim("perm", permission));

        var credentials = new SigningCredentials(GetPrimaryKey(), SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: _options.Issuer,
            audience: _options.Audience,
            claims: claimList,
            notBefore: DateTime.UtcNow,
            expires: expiresAtUtc,
            signingCredentials: credentials);

        return _handler.WriteToken(token);
    }

    public string CreateMfaChallengeToken(Guid userId, Guid? tenantId, Guid? membershipId, out DateTime expiresAtUtc)
    {
        expiresAtUtc = DateTime.UtcNow.AddMinutes(_options.MfaChallengeMinutes);
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new("amr", "mfa_pending"),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString("N"))
        };
        if (tenantId.HasValue) claims.Add(new Claim("tid", tenantId.Value.ToString()));
        if (membershipId.HasValue) claims.Add(new Claim("mid", membershipId.Value.ToString()));

        var token = new JwtSecurityToken(
            issuer: _options.Issuer,
            audience: _options.Audience + ":mfa",
            claims: claims,
            expires: expiresAtUtc,
            signingCredentials: new SigningCredentials(GetPrimaryKey(), SecurityAlgorithms.HmacSha256));

        return _handler.WriteToken(token);
    }

    public bool TryValidateMfaChallengeToken(string token, out Guid userId, out Guid? tenantId, out Guid? membershipId)
    {
        userId = Guid.Empty;
        tenantId = null;
        membershipId = null;

        try
        {
            var parameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = _options.Issuer,
                ValidateAudience = true,
                ValidAudience = _options.Audience + ":mfa",
                ValidateIssuerSigningKey = true,
                IssuerSigningKeys = GetAllValidationKeys(),
                ValidateLifetime = true,
                ClockSkew = TimeSpan.FromSeconds(30)
            };

            var principal = _handler.ValidateToken(token, parameters, out _);
            var amr = principal.FindFirst("amr")?.Value;
            if (amr != "mfa_pending") return false;

            if (!Guid.TryParse(principal.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
                               ?? principal.FindFirst(ClaimTypes.NameIdentifier)?.Value, out userId))
                return false;

            if (Guid.TryParse(principal.FindFirst("tid")?.Value, out var tid))
                tenantId = tid;
            if (Guid.TryParse(principal.FindFirst("mid")?.Value, out var mid))
                membershipId = mid;

            return true;
        }
        catch
        {
            return false;
        }
    }

    public string GenerateSecureToken(int bytes = 64)
    {
        var data = RandomNumberGenerator.GetBytes(bytes);
        return Base64UrlEncoder.Encode(data);
    }

    public string HashToken(string token)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(token));
        return Convert.ToHexString(hash).ToLowerInvariant();
    }

    private SymmetricSecurityKey GetPrimaryKey()
    {
        var keyBytes = Convert.FromBase64String(_options.SigningKey);
        if (keyBytes.Length < 32)
            throw new InvalidOperationException("Jwt signing key must be at least 256 bits.");
        return new SymmetricSecurityKey(keyBytes);
    }

    private IEnumerable<SecurityKey> GetAllValidationKeys()
    {
        yield return GetPrimaryKey();
        if (_options.PreviousSigningKeys is null) yield break;
        foreach (var prev in _options.PreviousSigningKeys.Where(k => !string.IsNullOrWhiteSpace(k)))
        {
            var bytes = Convert.FromBase64String(prev);
            if (bytes.Length >= 32)
                yield return new SymmetricSecurityKey(bytes);
        }
    }
}
