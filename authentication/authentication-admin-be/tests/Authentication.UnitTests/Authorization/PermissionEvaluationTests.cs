using FluentAssertions;
using Authentication.Application.Interfaces;
using Authentication.Domain.Entities;
using Authentication.Infrastructure.Persistence;
using Authentication.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace Authentication.UnitTests.Authorization;

public class PermissionEvaluationTests
{
    [Fact]
    public async Task HasPermission_returns_true_when_role_grants_permission()
    {
        var membershipId = Guid.NewGuid();
        // Use mock returning roles with permissions loaded
        var mock = new Mock<IMemberRoleRepository>();
        mock.Setup(m => m.GetByMembershipIdAsync(membershipId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateMemberRolesWithPermission(membershipId, "PROCUREMENT.PR.READ"));

        var cache = new Mock<ICacheService>();
        cache.Setup(c => c.GetAsync<List<string>>(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((List<string>?)null);
        cache.Setup(c => c.SetAsync(It.IsAny<string>(), It.IsAny<List<string>>(), It.IsAny<TimeSpan?>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        await using var db = CreateDb();
        var sut = new PermissionService(mock.Object, db, cache.Object);
        var result = await sut.HasPermissionAsync(membershipId, "PROCUREMENT.PR.READ");
        result.Should().BeTrue();
    }

    private static AuthenticationDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<AuthenticationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AuthenticationDbContext(options);
    }

    private static IReadOnlyList<MemberRole> CreateMemberRolesWithPermission(Guid membershipId, string code)
    {
        var role = Role.CreateSystem("Manager");
        var permission = Permission.Create(code, code);
        var rp = RolePermission.Create(role.Id, permission.Id);

        // Force navigation properties via EF-less approach using private setters is hard.
        // Instead return mock-like structure by creating entities and setting via EF entry isn't available.
        // Use a lightweight test double through dynamic assignment with reflection.
        typeof(RolePermission).GetProperty(nameof(RolePermission.Permission))!
            .SetValue(rp, permission);
        typeof(RolePermission).GetProperty(nameof(RolePermission.Role))!
            .SetValue(rp, role);

        var listField = typeof(Role).GetField("_rolePermissions", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        if (listField?.GetValue(role) is System.Collections.IList list)
            list.Add(rp);

        var mr = MemberRole.Create(membershipId, role.Id);
        typeof(MemberRole).GetProperty(nameof(MemberRole.Role))!
            .SetValue(mr, role);
        return [mr];
    }
}
