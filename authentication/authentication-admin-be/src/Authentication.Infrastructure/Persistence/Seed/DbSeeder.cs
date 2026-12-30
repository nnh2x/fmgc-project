using Authentication.Application.Interfaces;
using Authentication.Domain.Authorization;
using Authentication.Domain.Entities;
using Authentication.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Authentication.Infrastructure.Persistence.Seed;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services, CancellationToken ct = default)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AuthenticationDbContext>();
        var passwordService = scope.ServiceProvider.GetRequiredService<IPasswordService>();
        var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DbSeeder");

        await db.Database.MigrateAsync(ct);

        await SeedPermissionsAsync(db, logger, ct);
        await SeedSystemRolesAsync(db, logger, ct);
        await RetireDemoRolesAsync(db, logger, ct);

        var seedBootstrap = config.GetValue("Seed:BootstrapAdmin", true);
        if (seedBootstrap)
            await SeedBootstrapAdminAsync(db, passwordService, config, logger, ct);
    }

    private static async Task SeedPermissionsAsync(AuthenticationDbContext db, ILogger logger, CancellationToken ct)
    {
        var existing = await db.Permissions.ToDictionaryAsync(p => p.Code, p => p, StringComparer.OrdinalIgnoreCase, ct);
        var added = 0;
        var updated = 0;

        foreach (var def in PermissionCatalog.All)
        {
            if (existing.TryGetValue(def.Code, out var perm))
            {
                if (!string.Equals(perm.Name, def.Name, StringComparison.Ordinal) ||
                    !string.Equals(perm.Description ?? "", def.Description ?? "", StringComparison.Ordinal) ||
                    !perm.IsActive)
                {
                    perm.UpdateMetadata(def.Name, def.Description);
                    if (!perm.IsActive) perm.SetActive(true);
                    updated++;
                }
            }
            else
            {
                db.Permissions.Add(Permission.Create(def.Code, def.Name, def.Description, isSystem: true));
                added++;
            }
        }

        if (added > 0 || updated > 0)
        {
            await db.SaveChangesAsync(ct);
            logger.LogInformation("Permissions catalog: +{Added} ~{Updated} (total definitions {Total})",
                added, updated, PermissionCatalog.All.Count);
        }
    }

    private static async Task SeedSystemRolesAsync(AuthenticationDbContext db, ILogger logger, CancellationToken ct)
    {
        var permissions = await db.Permissions
            .Where(p => p.IsActive)
            .ToDictionaryAsync(p => p.Code, p => p, StringComparer.OrdinalIgnoreCase, ct);
        var allCodes = permissions.Keys.ToList();

        foreach (var roleDef in RoleCatalog.SystemRoles)
        {
            var normalized = roleDef.Name.Trim().ToUpperInvariant();
            var role = await db.Roles.FirstOrDefaultAsync(
                r => r.Scope == RoleScope.System && r.NormalizedName == normalized, ct);

            if (role is null)
            {
                role = Role.CreateSystem(roleDef.Name, roleDef.Description, roleDef.IsDefault);
                db.Roles.Add(role);
                await db.SaveChangesAsync(ct);
                logger.LogInformation("Created system role {Role}", roleDef.Name);
            }
            else
            {
                role.UpdateDescription(roleDef.Description);
                if (role.IsDefault != roleDef.IsDefault)
                    role.SetDefault(roleDef.IsDefault);
                if (!role.IsActive)
                    role.SetActive(true);
            }

            var desiredCodes = roleDef.ResolvePermissions(allCodes)
                .Where(c => permissions.ContainsKey(c))
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            var existingLinks = await db.RolePermissions
                .Where(rp => rp.RoleId == role.Id)
                .ToListAsync(ct);
            var existingPermIds = existingLinks.Select(x => x.PermissionId).ToHashSet();

            foreach (var code in desiredCodes)
            {
                var perm = permissions[code];
                if (!existingPermIds.Contains(perm.Id))
                    db.RolePermissions.Add(RolePermission.Create(role.Id, perm.Id));
            }

            // Super Admin & catalog-driven roles: prune stale links not in desired set
            foreach (var link in existingLinks)
            {
                var code = permissions.Values.FirstOrDefault(p => p.Id == link.PermissionId)?.Code;
                if (code is null || !desiredCodes.Contains(code))
                    db.RolePermissions.Remove(link);
            }
        }

        // Ensure only one default system role
        var defaults = await db.Roles
            .Where(r => r.Scope == RoleScope.System && r.IsDefault)
            .ToListAsync(ct);
        if (defaults.Count > 1)
        {
            var keep = defaults.FirstOrDefault(r => r.NormalizedName == "MOBILE FIELD") ?? defaults[0];
            foreach (var r in defaults.Where(r => r.Id != keep.Id))
                r.SetDefault(false);
        }

        await db.SaveChangesAsync(ct);
        logger.LogInformation("System roles synchronized ({Count})", RoleCatalog.SystemRoles.Count);
    }

    private static async Task RetireDemoRolesAsync(AuthenticationDbContext db, ILogger logger, CancellationToken ct)
    {
        var tenantAdmin = await db.Roles.FirstOrDefaultAsync(
            r => r.Scope == RoleScope.System && r.NormalizedName == "TENANT ADMIN", ct);
        var mobileField = await db.Roles.FirstOrDefaultAsync(
            r => r.Scope == RoleScope.System && r.NormalizedName == "MOBILE FIELD", ct);
        var readOnly = await db.Roles.FirstOrDefaultAsync(
            r => r.Scope == RoleScope.System && r.NormalizedName == "READ ONLY", ct);

        foreach (var demoName in RoleCatalog.RetiredDemoRoles)
        {
            var normalized = demoName.Trim().ToUpperInvariant();
            var demo = await db.Roles.FirstOrDefaultAsync(
                r => r.Scope == RoleScope.System && r.NormalizedName == normalized, ct);
            if (demo is null) continue;

            var replacement = normalized switch
            {
                "TENANT OWNER" => tenantAdmin,
                "MANAGER" => tenantAdmin,
                "EMPLOYEE" => mobileField,
                "VIEWER" => readOnly,
                _ => readOnly ?? mobileField ?? tenantAdmin
            };

            var memberRoles = await db.MemberRoles.Where(mr => mr.RoleId == demo.Id).ToListAsync(ct);
            foreach (var mr in memberRoles)
            {
                if (replacement is not null &&
                    !await db.MemberRoles.AnyAsync(x => x.MembershipId == mr.MembershipId && x.RoleId == replacement.Id, ct))
                {
                    db.MemberRoles.Add(MemberRole.Create(mr.MembershipId, replacement.Id, mr.AssignedBy));
                }
                db.MemberRoles.Remove(mr);
            }

            var rps = await db.RolePermissions.Where(rp => rp.RoleId == demo.Id).ToListAsync(ct);
            db.RolePermissions.RemoveRange(rps);
            db.Roles.Remove(demo);
            logger.LogInformation("Retired demo role {Role} → {Replacement}", demoName, replacement?.Name ?? "(none)");
        }

        await db.SaveChangesAsync(ct);
    }

    private static async Task SeedBootstrapAdminAsync(
        AuthenticationDbContext db,
        IPasswordService passwordService,
        IConfiguration config,
        ILogger logger,
        CancellationToken ct)
    {
        if (await db.Users.AnyAsync(ct))
            return;

        var email = config["Seed:AdminEmail"] ?? "admin@authentication.local";
        var password = config["Seed:AdminPassword"] ?? "ChangeMe!12345";
        var tenantName = config["Seed:TenantName"] ?? "Platform";
        var tenantSlug = config["Seed:TenantSlug"] ?? "platform";

        var admin = User.Create(email);
        admin.Activate();
        admin.ConfirmEmail();
        admin.SetAccountType(AccountType.Admin);
        db.Users.Add(admin);
        await db.SaveChangesAsync(ct);

        db.UserCredentials.Add(UserCredential.Create(admin.Id, passwordService.HashPassword(password)));
        db.UserProfiles.Add(UserProfile.Create(admin.Id, "Platform", "Admin", "Platform Admin"));

        var tenant = Tenant.Create(tenantName, tenantSlug, admin.Id);
        db.Tenants.Add(tenant);
        await db.SaveChangesAsync(ct);

        db.TenantSettings.Add(TenantSettings.CreateDefault(tenant.Id));

        var membership = TenantMembership.Create(tenant.Id, admin.Id, isDefault: true);
        db.TenantMemberships.Add(membership);
        await db.SaveChangesAsync(ct);

        // Default tenant scope
        db.UserDataScopes.Add(UserDataScope.Create(
            membership.Id,
            DataScopeType.Tenant,
            label: "Full tenant",
            grantedBy: admin.Id));

        var superAdmin = await db.Roles.FirstAsync(r => r.NormalizedName == "SUPER ADMIN", ct);
        var tenantAdmin = await db.Roles.FirstAsync(r => r.NormalizedName == "TENANT ADMIN", ct);
        db.MemberRoles.Add(MemberRole.Create(membership.Id, superAdmin.Id, admin.Id));
        db.MemberRoles.Add(MemberRole.Create(membership.Id, tenantAdmin.Id, admin.Id));

        await db.SaveChangesAsync(ct);
        logger.LogInformation(
            "Bootstrap admin {Email} / (configured password) tenant '{Slug}' — change password immediately",
            email, tenantSlug);
    }
}
