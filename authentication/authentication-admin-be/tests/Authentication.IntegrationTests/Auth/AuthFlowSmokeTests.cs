using FluentAssertions;
using Authentication.Application.Interfaces;
using Authentication.Application.Options;
using Authentication.Domain.Entities;
using Authentication.Infrastructure.Cache;
using Authentication.Infrastructure.Persistence;
using Authentication.Infrastructure.Persistence.Seed;
using Authentication.Infrastructure.Repositories;
using Authentication.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace Authentication.IntegrationTests.Auth;

/// <summary>
/// In-memory EF smoke tests for core auth persistence paths.
/// Full HTTP + Testcontainers coverage can extend this fixture.
/// </summary>
public class AuthFlowSmokeTests
{
    private static AuthenticationDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<AuthenticationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AuthenticationDbContext(options);
    }

    [Fact]
    public async Task User_credential_and_membership_persist()
    {
        await using var db = CreateDb();
        var passwords = new PasswordService(Options.Create(new SecurityOptions
        {
            PasswordMinLength = 12,
            DataProtectionKey = Convert.ToBase64String(new byte[32])
        }));

        var user = User.Create("smoke@test.local");
        user.Activate();
        user.ConfirmEmail();
        db.Users.Add(user);
        await db.SaveChangesAsync();

        db.UserCredentials.Add(UserCredential.Create(user.Id, passwords.HashPassword("ChangeMe!12345")));
        var tenant = Tenant.Create("Smoke", "smoke");
        db.Tenants.Add(tenant);
        await db.SaveChangesAsync();

        var membership = TenantMembership.Create(tenant.Id, user.Id, isDefault: true);
        db.TenantMemberships.Add(membership);
        await db.SaveChangesAsync();

        var loaded = await db.Users.Include(u => u.Credential).FirstAsync(u => u.Email == "smoke@test.local");
        passwords.VerifyPassword(loaded.Credential!.PasswordHash, "ChangeMe!12345").Should().BeTrue();

        var m = await db.TenantMemberships.SingleAsync(x => x.UserId == user.Id);
        m.IsActive().Should().BeTrue();
        m.TenantId.Should().Be(tenant.Id);
    }

    [Fact]
    public async Task Refresh_token_reuse_revokes_family()
    {
        await using var db = CreateDb();
        var tokens = new TokenService(Options.Create(new JwtOptions
        {
            Issuer = "t",
            Audience = "a",
            SigningKey = Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(32))
        }));

        var user = User.Create("rt@test.local");
        user.Activate();
        db.Users.Add(user);
        await db.SaveChangesAsync();

        var session = UserSession.Create(user.Id, "sess", DateTime.UtcNow.AddDays(1));
        db.UserSessions.Add(session);
        await db.SaveChangesAsync();

        var family = Guid.NewGuid();
        var plain1 = tokens.GenerateSecureToken();
        var rt1 = RefreshToken.Create(user.Id, session.Id, tokens.HashToken(plain1), family, DateTime.UtcNow.AddDays(1));
        db.RefreshTokens.Add(rt1);
        await db.SaveChangesAsync();

        // rotate
        var plain2 = tokens.GenerateSecureToken();
        var rt2 = RefreshToken.Create(user.Id, session.Id, tokens.HashToken(plain2), family, DateTime.UtcNow.AddDays(1));
        rt1.Consume(rt2.Id);
        db.RefreshTokens.Add(rt2);
        await db.SaveChangesAsync();

        // reuse rt1
        var repo = new RefreshTokenRepository(db);
        await repo.RevokeFamilyAsync(family, "reuse", CancellationToken.None);
        await db.SaveChangesAsync();

        var all = await db.RefreshTokens.Where(t => t.FamilyId == family).ToListAsync();
        all.Should().OnlyContain(t => t.IsRevoked || t.IsConsumed);
    }

    [Fact]
    public async Task Permission_service_resolves_from_member_roles()
    {
        await using var db = CreateDb();
        var permission = Permission.Create("USER.PROFILE.READ", "Read");
        db.Permissions.Add(permission);
        var role = Role.CreateSystem("Viewer");
        db.Roles.Add(role);
        await db.SaveChangesAsync();
        db.RolePermissions.Add(RolePermission.Create(role.Id, permission.Id));

        var user = User.Create("perm@test.local");
        user.Activate();
        db.Users.Add(user);
        var tenant = Tenant.Create("T", "t");
        db.Tenants.Add(tenant);
        await db.SaveChangesAsync();
        var membership = TenantMembership.Create(tenant.Id, user.Id);
        db.TenantMemberships.Add(membership);
        await db.SaveChangesAsync();
        db.MemberRoles.Add(MemberRole.Create(membership.Id, role.Id));
        await db.SaveChangesAsync();

        var cache = new MemoryCacheService();
        var service = new PermissionService(new MemberRoleRepository(db), db, cache);
        var perms = await service.GetEffectivePermissionsAsync(membership.Id);
        perms.Should().Contain("USER.PROFILE.READ");
        (await service.HasPermissionAsync(membership.Id, "USER.PROFILE.READ")).Should().BeTrue();
        (await service.HasPermissionAsync(membership.Id, "ROLE.CATALOG.DELETE")).Should().BeFalse();
    }
}
