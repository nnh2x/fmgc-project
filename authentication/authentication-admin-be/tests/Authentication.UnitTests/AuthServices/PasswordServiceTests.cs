using FluentAssertions;
using Authentication.Application.Options;
using Authentication.Infrastructure.Security;
using Microsoft.Extensions.Options;

namespace Authentication.UnitTests.AuthServices;

public class PasswordServiceTests
{
    private readonly PasswordService _sut = new(Options.Create(new SecurityOptions
    {
        PasswordMinLength = 12,
        PasswordRequireDigit = true,
        PasswordRequireLowercase = true,
        PasswordRequireUppercase = true,
        PasswordRequireNonAlphanumeric = true,
        DataProtectionKey = Convert.ToBase64String(new byte[32])
    }));

    [Fact]
    public void Hash_and_verify_roundtrip_succeeds()
    {
        var hash = _sut.HashPassword("ChangeMe!12345");
        hash.Should().NotBeNullOrWhiteSpace();
        _sut.VerifyPassword(hash, "ChangeMe!12345").Should().BeTrue();
        _sut.VerifyPassword(hash, "wrong").Should().BeFalse();
    }

    [Theory]
    [InlineData("short", false)]
    [InlineData("alllowercase1!", false)]
    [InlineData("ALLUPPERCASE1!", false)]
    [InlineData("NoDigitsHere!!", false)]
    [InlineData("NoSpecialChar1", false)]
    [InlineData("ChangeMe!12345", true)]
    public void IsPasswordStrong_enforces_policy(string password, bool expected)
    {
        var ok = _sut.IsPasswordStrong(password, out var errors);
        ok.Should().Be(expected);
        if (!expected) errors.Should().NotBeEmpty();
    }
}
