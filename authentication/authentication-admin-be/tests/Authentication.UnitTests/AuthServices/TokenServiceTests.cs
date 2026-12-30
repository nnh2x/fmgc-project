using FluentAssertions;
using Authentication.Application.Interfaces;
using Authentication.Application.Options;
using Authentication.Infrastructure.Security;
using Microsoft.Extensions.Options;

namespace Authentication.UnitTests.AuthServices;

public class TokenServiceTests
{
    private readonly TokenService _sut;

    public TokenServiceTests()
    {
        var key = Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(32));
        _sut = new TokenService(Options.Create(new JwtOptions
        {
            Issuer = "test",
            Audience = "test-api",
            SigningKey = key,
            AccessTokenMinutes = 15,
            MfaChallengeMinutes = 5
        }));
    }

    [Fact]
    public void CreateAccessToken_contains_expected_claims_shape()
    {
        var token = _sut.CreateAccessToken(new AccessTokenClaims(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            "user@example.com",
            ["Tenant Admin"],
            ["USER.PROFILE.READ", "ROLE.CATALOG.READ"],
            TenantSlug: "acme-corp"), out var jti, out var exp);

        token.Should().NotBeNullOrWhiteSpace();
        jti.Should().NotBeNullOrWhiteSpace();
        exp.Should().BeAfter(DateTime.UtcNow);
    }

    [Fact]
    public void CreateAccessToken_rejects_partial_tenant_context()
    {
        var act = () => _sut.CreateAccessToken(new AccessTokenClaims(
            Guid.NewGuid(),
            Guid.NewGuid(),
            MembershipId: null,
            SessionId: Guid.NewGuid(),
            Email: "user@example.com",
            Roles: [],
            Permissions: []), out _, out _);

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*tid and mid*");
    }

    [Fact]
    public void Mfa_challenge_token_roundtrip_validates()
    {
        var userId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();
        var membershipId = Guid.NewGuid();
        var token = _sut.CreateMfaChallengeToken(userId, tenantId, membershipId, out _);

        var ok = _sut.TryValidateMfaChallengeToken(token, out var uid, out var tid, out var mid);
        ok.Should().BeTrue();
        uid.Should().Be(userId);
        tid.Should().Be(tenantId);
        mid.Should().Be(membershipId);
    }

    [Fact]
    public void HashToken_is_deterministic_and_not_plaintext()
    {
        var plain = _sut.GenerateSecureToken();
        var hash1 = _sut.HashToken(plain);
        var hash2 = _sut.HashToken(plain);
        hash1.Should().Be(hash2);
        hash1.Should().NotBe(plain);
        hash1.Length.Should().Be(64);
    }

    [Fact]
    public void Invalid_mfa_token_fails_validation()
    {
        _sut.TryValidateMfaChallengeToken("not-a-jwt", out _, out _, out _).Should().BeFalse();
    }
}
