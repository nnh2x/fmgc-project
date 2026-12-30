using Authentication.Domain.Entities;

namespace Authentication.Application.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task<User?> GetWithCredentialByEmailAsync(string email, CancellationToken ct = default);
    Task<User?> GetWithDetailsAsync(Guid id, CancellationToken ct = default);
    Task<(IReadOnlyList<User> Items, long Total)> ListAsync(
        int page,
        int pageSize,
        string? search,
        string? status = null,
        bool? emailConfirmed = null,
        CancellationToken ct = default);
    Task AddAsync(User user, CancellationToken ct = default);
    void Update(User user);
}

public interface ITenantRepository
{
    Task<Tenant?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Tenant?> GetBySlugAsync(string slug, CancellationToken ct = default);
    Task<IReadOnlyList<Tenant>> GetByUserIdAsync(Guid userId, CancellationToken ct = default);
    Task<(IReadOnlyList<Tenant> Items, long Total)> ListAsync(int page, int pageSize, string? search, CancellationToken ct = default);
    Task AddAsync(Tenant tenant, CancellationToken ct = default);
    void Update(Tenant tenant);
}

public interface IMembershipRepository
{
    Task<TenantMembership?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<TenantMembership?> GetAsync(Guid tenantId, Guid userId, CancellationToken ct = default);
    Task<TenantMembership?> GetWithRolesAsync(Guid id, CancellationToken ct = default);
    Task<TenantMembership?> GetWithRolesByTenantUserAsync(Guid tenantId, Guid userId, CancellationToken ct = default);
    Task<IReadOnlyList<TenantMembership>> GetByUserIdAsync(Guid userId, CancellationToken ct = default);
    Task<IReadOnlyList<TenantMembership>> GetByTenantIdAsync(Guid tenantId, CancellationToken ct = default);
    Task AddAsync(TenantMembership membership, CancellationToken ct = default);
    void Update(TenantMembership membership);
}

public interface IRoleRepository
{
    Task<Role?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Role?> GetByNameAsync(string name, Guid? tenantId, CancellationToken ct = default);
    Task<IReadOnlyList<Role>> GetSystemRolesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Role>> GetTenantRolesAsync(Guid tenantId, CancellationToken ct = default);
    Task<Role?> GetWithPermissionsAsync(Guid id, CancellationToken ct = default);
    Task AddAsync(Role role, CancellationToken ct = default);
    void Update(Role role);
    void Remove(Role role);
}

public interface IPermissionRepository
{
    Task<Permission?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Permission?> GetByCodeAsync(string code, CancellationToken ct = default);
    Task<IReadOnlyList<Permission>> GetAllAsync(CancellationToken ct = default);
    Task AddAsync(Permission permission, CancellationToken ct = default);
    Task AddRangeAsync(IEnumerable<Permission> permissions, CancellationToken ct = default);
}

public interface IRolePermissionRepository
{
    Task AddAsync(RolePermission rolePermission, CancellationToken ct = default);
    Task RemoveAsync(Guid roleId, Guid permissionId, CancellationToken ct = default);
    Task<bool> ExistsAsync(Guid roleId, Guid permissionId, CancellationToken ct = default);
}

public interface IMemberRoleRepository
{
    Task AddAsync(MemberRole memberRole, CancellationToken ct = default);
    Task RemoveAsync(Guid membershipId, Guid roleId, CancellationToken ct = default);
    Task<bool> ExistsAsync(Guid membershipId, Guid roleId, CancellationToken ct = default);
    Task<IReadOnlyList<MemberRole>> GetByMembershipIdAsync(Guid membershipId, CancellationToken ct = default);
}

public interface ISessionRepository
{
    Task<UserSession?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<UserSession?> GetBySessionIdAsync(string sessionId, CancellationToken ct = default);
    Task<IReadOnlyList<UserSession>> GetActiveByUserIdAsync(Guid userId, CancellationToken ct = default);
    Task AddAsync(UserSession session, CancellationToken ct = default);
    void Update(UserSession session);
}

public interface IRefreshTokenRepository
{
    Task<RefreshToken?> GetByHashAsync(string tokenHash, CancellationToken ct = default);
    Task AddAsync(RefreshToken token, CancellationToken ct = default);
    void Update(RefreshToken token);
    Task RevokeFamilyAsync(Guid familyId, string reason, CancellationToken ct = default);
}

public interface ILoginAttemptRepository
{
    Task AddAsync(LoginAttempt attempt, CancellationToken ct = default);
    Task<int> CountRecentFailuresAsync(string email, TimeSpan window, CancellationToken ct = default);
}

public interface IPasswordResetTokenRepository
{
    Task AddAsync(PasswordResetToken token, CancellationToken ct = default);
    Task<PasswordResetToken?> GetActiveByHashAsync(string tokenHash, CancellationToken ct = default);
    void Update(PasswordResetToken token);
    Task InvalidateAllForUserAsync(Guid userId, CancellationToken ct = default);
}

public interface IEmailVerificationTokenRepository
{
    Task AddAsync(EmailVerificationToken token, CancellationToken ct = default);
    Task<EmailVerificationToken?> GetActiveByHashAsync(string tokenHash, CancellationToken ct = default);
    void Update(EmailVerificationToken token);
}

public interface IInvitationRepository
{
    Task AddAsync(TenantInvitation invitation, CancellationToken ct = default);
    Task<TenantInvitation?> GetByHashAsync(string tokenHash, CancellationToken ct = default);
    Task<IReadOnlyList<TenantInvitation>> GetPendingByTenantAsync(Guid tenantId, CancellationToken ct = default);
    void Update(TenantInvitation invitation);
}

public interface IUserMfaRepository
{
    Task<UserMfa?> GetByUserIdAsync(Guid userId, CancellationToken ct = default);
    Task AddAsync(UserMfa mfa, CancellationToken ct = default);
    void Update(UserMfa mfa);
}

public interface IAuditLogRepository
{
    Task AddAsync(AuditLog log, CancellationToken ct = default);
}

public interface ISecurityEventRepository
{
    Task AddAsync(SecurityEvent securityEvent, CancellationToken ct = default);
}

public interface ICredentialRepository
{
    Task AddAsync(UserCredential credential, CancellationToken ct = default);
    void Update(UserCredential credential);
}

public interface IUserProfileRepository
{
    Task AddAsync(UserProfile profile, CancellationToken ct = default);
    void Update(UserProfile profile);
}

public interface ITenantSettingsRepository
{
    Task AddAsync(TenantSettings settings, CancellationToken ct = default);
    Task<TenantSettings?> GetByTenantIdAsync(Guid tenantId, CancellationToken ct = default);
    void Update(TenantSettings settings);
}
