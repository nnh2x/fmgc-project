using FluentAssertions;
using Authentication.Application.Interfaces;
using Authentication.Application.Options;
using Authentication.Infrastructure.Security;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Authentication.SecurityTests;

public class TokenSecurityTests
{
    private static TokenService CreateSut(string? key = null)
    {
        key ??= Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(32));
        return new TokenService(Options.Create(new JwtOptions
        {
            Issuer = "authentication.platform",
            Audience = "authentication.api",
            SigningKey = key,
            AccessTokenMinutes = 15,
            MfaChallengeMinutes = 5
        }));
    }

    [Fact]
    public void Tampered_access_token_fails_signature_validation()
    {
        var keyBytes = System.Security.Cryptography.RandomNumberGenerator.GetBytes(32);
        var sut = CreateSut(Convert.ToBase64String(keyBytes));
        var token = sut.CreateAccessToken(new AccessTokenClaims(
            Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(),
            "a@b.com", ["Viewer"], ["USER.PROFILE.READ"]), out _, out _);

        var parts = token.Split('.');
        parts.Length.Should().Be(3);
        var payload = Base64UrlEncoder.DecodeBytes(parts[1]);
        payload[0] ^= 0xFF;
        var tampered = $"{parts[0]}.{Base64UrlEncoder.Encode(payload)}.{parts[2]}";

        var handler = new JwtSecurityTokenHandler { MapInboundClaims = false };
        var act = () => handler.ValidateToken(tampered, new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = "authentication.platform",
            ValidateAudience = true,
            ValidAudience = "authentication.api",
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(keyBytes),
            ValidateLifetime = true
        }, out _);

        act.Should().Throw<Exception>();
    }

    [Fact]
    public void Expired_token_is_rejected()
    {
        var keyBytes = System.Security.Cryptography.RandomNumberGenerator.GetBytes(32);
        var signingKey = new SymmetricSecurityKey(keyBytes);
        var handler = new JwtSecurityTokenHandler { MapInboundClaims = false };
        var jwt = new JwtSecurityToken(
            issuer: "authentication.platform",
            audience: "authentication.api",
            claims: [new Claim("sub", Guid.NewGuid().ToString())],
            notBefore: DateTime.UtcNow.AddMinutes(-30),
            expires: DateTime.UtcNow.AddMinutes(-10),
            signingCredentials: new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256));
        var token = handler.WriteToken(jwt);

        var act = () => handler.ValidateToken(token, new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = "authentication.platform",
            ValidateAudience = true,
            ValidAudience = "authentication.api",
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = signingKey,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        }, out _);

        act.Should().Throw<SecurityTokenExpiredException>();
    }

    [Fact]
    public void Wrong_audience_is_rejected()
    {
        var sut = CreateSut();
        var token = sut.CreateAccessToken(new AccessTokenClaims(
            Guid.NewGuid(), null, null, Guid.NewGuid(),
            "a@b.com", [], []), out _, out _);

        // MFA validator uses different audience — access token must not validate as MFA
        sut.TryValidateMfaChallengeToken(token, out _, out _, out _).Should().BeFalse();
    }

    [Fact]
    public void Refresh_token_hash_never_equals_plaintext()
    {
        var sut = CreateSut();
        var plain = sut.GenerateSecureToken();
        var hash = sut.HashToken(plain);
        hash.Should().NotBe(plain);
        // Opaque tokens are base64url; ensure hash is hex SHA-256 (64 chars)
        hash.Length.Should().Be(64);
        hash.Should().MatchRegex("^[a-f0-9]+$");
    }
}
