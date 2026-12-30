using FluentAssertions;
using FmcgDms.Application.Authorization;
using FmcgDms.Application.Interfaces;
using FmcgDms.Domain.Exceptions;
using Moq;

namespace FmcgDms.UnitTests.Authorization;

public class AuthorizationGuardTests
{
    [Fact]
    public void RequirePermission_denies_when_missing()
    {
        var user = new Mock<ICurrentUser>();
        user.SetupGet(x => x.IsAuthenticated).Returns(true);
        user.SetupGet(x => x.IsSuperAdmin).Returns(false);
        user.Setup(x => x.HasAnyPermission(It.IsAny<string[]>())).Returns(false);
        var tenant = new Mock<ITenantContext>();
        var guard = new AuthorizationGuard(user.Object, tenant.Object);

        var act = () => guard.RequirePermission("DMS.OUTLET.VIEW");
        act.Should().Throw<ForbiddenException>();
    }

    [Fact]
    public void RequirePermission_allows_super_admin()
    {
        var user = new Mock<ICurrentUser>();
        user.SetupGet(x => x.IsAuthenticated).Returns(true);
        user.SetupGet(x => x.IsSuperAdmin).Returns(true);
        var tenant = new Mock<ITenantContext>();
        var guard = new AuthorizationGuard(user.Object, tenant.Object);
        guard.Invoking(g => g.RequirePermission("DMS.OUTLET.VIEW")).Should().NotThrow();
    }
}
