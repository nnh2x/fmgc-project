using Authentication.Application.Interfaces;
using Authentication.Domain.Entities;
using Authentication.Domain.Enums;
using Authentication.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Authentication.Infrastructure.Repositories;

public sealed class UnitOfWork(AuthenticationDbContext db) : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        db.SaveChangesAsync(cancellationToken);
}

public sealed class UserRepository(AuthenticationDbContext db) : IUserRepository
{
    public Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        db.Users.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, ct);

    public Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
    {
        var normalized = email.Trim().ToUpperInvariant();
        return db.Users.FirstOrDefaultAsync(x => x.NormalizedEmail == normalized && !x.IsDeleted, ct);
    }

    public Task<User?> GetWithCredentialByEmailAsync(string email, CancellationToken ct = default)
    {
        var normalized = email.Trim().ToUpperInvariant();
        return db.Users
            .Include(x => x.Credential)
            .Include(x => x.Profile)
            .FirstOrDefaultAsync(x => x.NormalizedEmail == normalized && !x.IsDeleted, ct);
    }

    public Task<User?> GetWithDetailsAsync(Guid id, CancellationToken ct = default) =>
        db.Users
            .Include(x => x.Credential)
            .Include(x => x.Profile)
            .Include(x => x.Mfa)
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, ct);

    public async Task<(IReadOnlyList<User> Items, long Total)> ListAsync(
        int page,
        int pageSize,
        string? search,
        string? status = null,
        bool? emailConfirmed = null,
        CancellationToken ct = default)
    {
        var query = db.Users.AsNoTracking().Include(x => x.Profile).Where(x => !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            query = query.Where(x =>
                x.Email.ToLower().Contains(s) ||
                (x.Profile != null && (
                    (x.Profile.DisplayName != null && x.Profile.DisplayName.ToLower().Contains(s)) ||
                    (x.Profile.FirstName != null && x.Profile.FirstName.ToLower().Contains(s)) ||
                    (x.Profile.LastName != null && x.Profile.LastName.ToLower().Contains(s)) ||
                    (x.Profile.PhoneNumber != null && x.Profile.PhoneNumber.ToLower().Contains(s))
                )));
        }

        if (!string.IsNullOrWhiteSpace(status) &&
            Enum.TryParse<UserStatus>(status, true, out var parsedStatus))
        {
            query = query.Where(x => x.Status == parsedStatus);
        }

        if (emailConfirmed.HasValue)
        {
            query = query.Where(x => x.EmailConfirmed == emailConfirmed.Value);
        }

        var total = await query.LongCountAsync(ct);
        var items = await query
            .OrderByDescending(x => x.CreatedAtUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);
        return (items, total);
    }

    public async Task AddAsync(User user, CancellationToken ct = default) =>
        await db.Users.AddAsync(user, ct);

    public void Update(User user) => db.Users.Update(user);
}

public sealed class TenantRepository(AuthenticationDbContext db) : ITenantRepository
{
    public Task<Tenant?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        db.Tenants.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, ct);

    public Task<Tenant?> GetBySlugAsync(string slug, CancellationToken ct = default)
    {
        var s = slug.Trim().ToLowerInvariant();
        return db.Tenants.FirstOrDefaultAsync(x => x.Slug == s && !x.IsDeleted, ct);
    }

    public async Task<IReadOnlyList<Tenant>> GetByUserIdAsync(Guid userId, CancellationToken ct = default)
    {
        return await db.TenantMemberships
            .Where(m => m.UserId == userId && m.Status == MembershipStatus.Active)
            .Select(m => m.Tenant)
            .Where(t => !t.IsDeleted)
            .ToListAsync(ct);
    }

    public async Task<(IReadOnlyList<Tenant> Items, long Total)> ListAsync(int page, int pageSize, string? search, CancellationToken ct = default)
    {
        var query = db.Tenants.Where(t => !t.IsDeleted);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            query = query.Where(t => t.Name.ToLower().Contains(s) || t.Slug.Contains(s));
        }

        var total = await query.LongCountAsync(ct);
        var items = await query
            .OrderBy(t => t.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);
        return (items, total);
    }

    public async Task AddAsync(Tenant tenant, CancellationToken ct = default) =>
        await db.Tenants.AddAsync(tenant, ct);

    public void Update(Tenant tenant) => db.Tenants.Update(tenant);
}

public sealed class MembershipRepository(AuthenticationDbContext db) : IMembershipRepository
{
    public Task<TenantMembership?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        db.TenantMemberships.Include(x => x.User).ThenInclude(u => u!.Profile)
            .Include(x => x.Tenant)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

    public Task<TenantMembership?> GetAsync(Guid tenantId, Guid userId, CancellationToken ct = default) =>
        db.TenantMemberships
            .Include(x => x.Tenant)
            .FirstOrDefaultAsync(x => x.TenantId == tenantId && x.UserId == userId, ct);

    public Task<TenantMembership?> GetWithRolesAsync(Guid id, CancellationToken ct = default) =>
        db.TenantMemberships
            .Include(x => x.MemberRoles).ThenInclude(mr => mr.Role)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

    public Task<TenantMembership?> GetWithRolesByTenantUserAsync(Guid tenantId, Guid userId, CancellationToken ct = default) =>
        db.TenantMemberships
            .Include(x => x.MemberRoles).ThenInclude(mr => mr.Role)
            .ThenInclude(r => r.RolePermissions).ThenInclude(rp => rp.Permission)
            .FirstOrDefaultAsync(x => x.TenantId == tenantId && x.UserId == userId, ct);

    public async Task<IReadOnlyList<TenantMembership>> GetByUserIdAsync(Guid userId, CancellationToken ct = default) =>
        await db.TenantMemberships
            .Include(x => x.Tenant)
            .Where(x => x.UserId == userId)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<TenantMembership>> GetByTenantIdAsync(Guid tenantId, CancellationToken ct = default) =>
        await db.TenantMemberships
            .Include(x => x.User).ThenInclude(u => u!.Profile)
            .Where(x => x.TenantId == tenantId)
            .ToListAsync(ct);

    public async Task AddAsync(TenantMembership membership, CancellationToken ct = default) =>
        await db.TenantMemberships.AddAsync(membership, ct);

    public void Update(TenantMembership membership) => db.TenantMemberships.Update(membership);
}

public sealed class RoleRepository(AuthenticationDbContext db) : IRoleRepository
{
    public Task<Role?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        db.Roles.FirstOrDefaultAsync(x => x.Id == id, ct);

    public Task<Role?> GetByNameAsync(string name, Guid? tenantId, CancellationToken ct = default)
    {
        var normalized = name.Trim().ToUpperInvariant();
        return db.Roles.FirstOrDefaultAsync(
            x => x.NormalizedName == normalized && x.TenantId == tenantId, ct);
    }

    public async Task<IReadOnlyList<Role>> GetSystemRolesAsync(CancellationToken ct = default) =>
        await db.Roles.Where(x => x.Scope == RoleScope.System).OrderBy(x => x.Name).ToListAsync(ct);

    public async Task<IReadOnlyList<Role>> GetTenantRolesAsync(Guid tenantId, CancellationToken ct = default) =>
        await db.Roles.Where(x => x.TenantId == tenantId).OrderBy(x => x.Name).ToListAsync(ct);

    public Task<Role?> GetWithPermissionsAsync(Guid id, CancellationToken ct = default) =>
        db.Roles
            .Include(x => x.RolePermissions).ThenInclude(rp => rp.Permission)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task AddAsync(Role role, CancellationToken ct = default) =>
        await db.Roles.AddAsync(role, ct);

    public void Update(Role role) => db.Roles.Update(role);

    public void Remove(Role role) => db.Roles.Remove(role);
}

public sealed class PermissionRepository(AuthenticationDbContext db) : IPermissionRepository
{
    public Task<Permission?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        db.Permissions.FirstOrDefaultAsync(x => x.Id == id, ct);

    public Task<Permission?> GetByCodeAsync(string code, CancellationToken ct = default)
    {
        var c = code.Trim().ToUpperInvariant();
        return db.Permissions.FirstOrDefaultAsync(x => x.Code == c, ct);
    }

    public async Task<IReadOnlyList<Permission>> GetAllAsync(CancellationToken ct = default) =>
        await db.Permissions.OrderBy(x => x.Code).ToListAsync(ct);

    public async Task AddAsync(Permission permission, CancellationToken ct = default) =>
        await db.Permissions.AddAsync(permission, ct);

    public async Task AddRangeAsync(IEnumerable<Permission> permissions, CancellationToken ct = default) =>
        await db.Permissions.AddRangeAsync(permissions, ct);
}

public sealed class RolePermissionRepository(AuthenticationDbContext db) : IRolePermissionRepository
{
    public async Task AddAsync(RolePermission rolePermission, CancellationToken ct = default) =>
        await db.RolePermissions.AddAsync(rolePermission, ct);

    public async Task RemoveAsync(Guid roleId, Guid permissionId, CancellationToken ct = default)
    {
        var item = await db.RolePermissions.FirstOrDefaultAsync(x => x.RoleId == roleId && x.PermissionId == permissionId, ct);
        if (item is not null) db.RolePermissions.Remove(item);
    }

    public Task<bool> ExistsAsync(Guid roleId, Guid permissionId, CancellationToken ct = default) =>
        db.RolePermissions.AnyAsync(x => x.RoleId == roleId && x.PermissionId == permissionId, ct);
}

public sealed class MemberRoleRepository(AuthenticationDbContext db) : IMemberRoleRepository
{
    public async Task AddAsync(MemberRole memberRole, CancellationToken ct = default) =>
        await db.MemberRoles.AddAsync(memberRole, ct);

    public async Task RemoveAsync(Guid membershipId, Guid roleId, CancellationToken ct = default)
    {
        var item = await db.MemberRoles.FirstOrDefaultAsync(x => x.MembershipId == membershipId && x.RoleId == roleId, ct);
        if (item is not null) db.MemberRoles.Remove(item);
    }

    public Task<bool> ExistsAsync(Guid membershipId, Guid roleId, CancellationToken ct = default) =>
        db.MemberRoles.AnyAsync(x => x.MembershipId == membershipId && x.RoleId == roleId, ct);

    public async Task<IReadOnlyList<MemberRole>> GetByMembershipIdAsync(Guid membershipId, CancellationToken ct = default) =>
        await db.MemberRoles
            .Include(x => x.Role)
            .ThenInclude(r => r.RolePermissions)
            .ThenInclude(rp => rp.Permission)
            .Where(x => x.MembershipId == membershipId)
            .ToListAsync(ct);
}

public sealed class SessionRepository(AuthenticationDbContext db) : ISessionRepository
{
    public Task<UserSession?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        db.UserSessions.FirstOrDefaultAsync(x => x.Id == id, ct);

    public Task<UserSession?> GetBySessionIdAsync(string sessionId, CancellationToken ct = default) =>
        db.UserSessions.FirstOrDefaultAsync(x => x.SessionId == sessionId, ct);

    public async Task<IReadOnlyList<UserSession>> GetActiveByUserIdAsync(Guid userId, CancellationToken ct = default) =>
        await db.UserSessions
            .Where(x => x.UserId == userId && x.RevokedAtUtc == null && x.ExpiresAtUtc > DateTime.UtcNow)
            .OrderByDescending(x => x.LastActivityAtUtc)
            .ToListAsync(ct);

    public async Task AddAsync(UserSession session, CancellationToken ct = default) =>
        await db.UserSessions.AddAsync(session, ct);

    public void Update(UserSession session) => db.UserSessions.Update(session);
}

public sealed class RefreshTokenRepository(AuthenticationDbContext db) : IRefreshTokenRepository
{
    public Task<RefreshToken?> GetByHashAsync(string tokenHash, CancellationToken ct = default) =>
        db.RefreshTokens.FirstOrDefaultAsync(x => x.TokenHash == tokenHash, ct);

    public async Task AddAsync(RefreshToken token, CancellationToken ct = default) =>
        await db.RefreshTokens.AddAsync(token, ct);

    public void Update(RefreshToken token) => db.RefreshTokens.Update(token);

    public async Task RevokeFamilyAsync(Guid familyId, string reason, CancellationToken ct = default)
    {
        var tokens = await db.RefreshTokens
            .Where(x => x.FamilyId == familyId && x.RevokedAtUtc == null)
            .ToListAsync(ct);
        foreach (var t in tokens)
            t.Revoke(reason);
    }
}

public sealed class LoginAttemptRepository(AuthenticationDbContext db) : ILoginAttemptRepository
{
    public async Task AddAsync(LoginAttempt attempt, CancellationToken ct = default) =>
        await db.LoginAttempts.AddAsync(attempt, ct);

    public Task<int> CountRecentFailuresAsync(string email, TimeSpan window, CancellationToken ct = default)
    {
        var since = DateTime.UtcNow.Subtract(window);
        var normalized = email.Trim().ToLowerInvariant();
        return db.LoginAttempts.CountAsync(
            x => x.Email == normalized && !x.Succeeded && x.AttemptedAtUtc >= since, ct);
    }
}

public sealed class PasswordResetTokenRepository(AuthenticationDbContext db) : IPasswordResetTokenRepository
{
    public async Task AddAsync(PasswordResetToken token, CancellationToken ct = default) =>
        await db.PasswordResetTokens.AddAsync(token, ct);

    public Task<PasswordResetToken?> GetActiveByHashAsync(string tokenHash, CancellationToken ct = default) =>
        db.PasswordResetTokens.FirstOrDefaultAsync(
            x => x.TokenHash == tokenHash && x.UsedAtUtc == null && x.ExpiresAtUtc > DateTime.UtcNow, ct);

    public void Update(PasswordResetToken token) => db.PasswordResetTokens.Update(token);

    public async Task InvalidateAllForUserAsync(Guid userId, CancellationToken ct = default)
    {
        var tokens = await db.PasswordResetTokens
            .Where(x => x.UserId == userId && x.UsedAtUtc == null)
            .ToListAsync(ct);
        foreach (var t in tokens)
            t.MarkUsed();
    }
}

public sealed class EmailVerificationTokenRepository(AuthenticationDbContext db) : IEmailVerificationTokenRepository
{
    public async Task AddAsync(EmailVerificationToken token, CancellationToken ct = default) =>
        await db.EmailVerificationTokens.AddAsync(token, ct);

    public Task<EmailVerificationToken?> GetActiveByHashAsync(string tokenHash, CancellationToken ct = default) =>
        db.EmailVerificationTokens.FirstOrDefaultAsync(
            x => x.TokenHash == tokenHash && x.UsedAtUtc == null && x.ExpiresAtUtc > DateTime.UtcNow, ct);

    public void Update(EmailVerificationToken token) => db.EmailVerificationTokens.Update(token);
}

public sealed class InvitationRepository(AuthenticationDbContext db) : IInvitationRepository
{
    public async Task AddAsync(TenantInvitation invitation, CancellationToken ct = default) =>
        await db.TenantInvitations.AddAsync(invitation, ct);

    public Task<TenantInvitation?> GetByHashAsync(string tokenHash, CancellationToken ct = default) =>
        db.TenantInvitations
            .Include(x => x.Tenant)
            .FirstOrDefaultAsync(x => x.TokenHash == tokenHash, ct);

    public async Task<IReadOnlyList<TenantInvitation>> GetPendingByTenantAsync(Guid tenantId, CancellationToken ct = default) =>
        await db.TenantInvitations
            .Where(x => x.TenantId == tenantId && x.Status == InvitationStatus.Pending)
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToListAsync(ct);

    public void Update(TenantInvitation invitation) => db.TenantInvitations.Update(invitation);
}

public sealed class UserMfaRepository(AuthenticationDbContext db) : IUserMfaRepository
{
    public Task<UserMfa?> GetByUserIdAsync(Guid userId, CancellationToken ct = default) =>
        db.UserMfas.Include(x => x.RecoveryCodes).FirstOrDefaultAsync(x => x.UserId == userId, ct);

    public async Task AddAsync(UserMfa mfa, CancellationToken ct = default) =>
        await db.UserMfas.AddAsync(mfa, ct);

    public void Update(UserMfa mfa) => db.UserMfas.Update(mfa);
}

public sealed class AuditLogRepository(AuthenticationDbContext db) : IAuditLogRepository
{
    public async Task AddAsync(AuditLog log, CancellationToken ct = default) =>
        await db.AuditLogs.AddAsync(log, ct);
}

public sealed class SecurityEventRepository(AuthenticationDbContext db) : ISecurityEventRepository
{
    public async Task AddAsync(SecurityEvent securityEvent, CancellationToken ct = default) =>
        await db.SecurityEvents.AddAsync(securityEvent, ct);
}

public sealed class CredentialRepository(AuthenticationDbContext db) : ICredentialRepository
{
    public async Task AddAsync(UserCredential credential, CancellationToken ct = default) =>
        await db.UserCredentials.AddAsync(credential, ct);

    public void Update(UserCredential credential) => db.UserCredentials.Update(credential);
}

public sealed class UserProfileRepository(AuthenticationDbContext db) : IUserProfileRepository
{
    public async Task AddAsync(UserProfile profile, CancellationToken ct = default) =>
        await db.UserProfiles.AddAsync(profile, ct);

    public void Update(UserProfile profile) => db.UserProfiles.Update(profile);
}

public sealed class TenantSettingsRepository(AuthenticationDbContext db) : ITenantSettingsRepository
{
    public async Task AddAsync(TenantSettings settings, CancellationToken ct = default) =>
        await db.TenantSettings.AddAsync(settings, ct);

    public Task<TenantSettings?> GetByTenantIdAsync(Guid tenantId, CancellationToken ct = default) =>
        db.TenantSettings.FirstOrDefaultAsync(x => x.TenantId == tenantId, ct);

    public void Update(TenantSettings settings) => db.TenantSettings.Update(settings);
}
