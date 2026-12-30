using FluentAssertions;
using Authentication.Domain.Entities;
using Authentication.Domain.Enums;
using Authentication.Domain.Exceptions;

namespace Authentication.UnitTests.Domain;

public class UserTests
{
    [Fact]
    public void Lockout_after_max_failures()
    {
        var user = User.Create("a@b.com");
        user.Activate();

        for (var i = 0; i < 5; i++)
            user.RecordFailedLogin(5, TimeSpan.FromMinutes(15));

        user.Status.Should().Be(UserStatus.Locked);
        user.IsLockedOut().Should().BeTrue();
        user.CanAuthenticate().Should().BeFalse();
    }

    [Fact]
    public void Successful_login_resets_failures()
    {
        var user = User.Create("a@b.com");
        user.Activate();
        user.RecordFailedLogin(5, TimeSpan.FromMinutes(15));
        user.RecordSuccessfulLogin();
        user.AccessFailedCount.Should().Be(0);
        user.CanAuthenticate().Should().BeTrue();
    }
}

public class PermissionTests
{
    [Fact]
    public void Permission_code_must_have_three_parts()
    {
        var act = () => Permission.Create("INVALID", "x");
        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Permission_normalizes_code()
    {
        var p = Permission.Create("user.profile.read", "Read profile");
        p.Code.Should().Be("USER.PROFILE.READ");
        p.Module.Should().Be("USER");
    }
}

public class RefreshTokenTests
{
    [Fact]
    public void Consume_marks_token_inactive()
    {
        var token = RefreshToken.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "hash",
            Guid.NewGuid(),
            DateTime.UtcNow.AddDays(1));

        token.IsActive().Should().BeTrue();
        token.Consume(Guid.NewGuid());
        token.IsActive().Should().BeFalse();
        token.IsConsumed.Should().BeTrue();
    }
}
