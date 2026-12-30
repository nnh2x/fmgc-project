using System.Security.Cryptography;
using Authentication.Application.Common.Exceptions;
using Authentication.Application.Common.Models;
using Authentication.Application.DTOs;
using Authentication.Application.Features.AccessControl;
using Authentication.Application.Interfaces;
using Authentication.Domain.Entities;
using Authentication.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace Authentication.Application.Features.Users;

public interface IUserAdminService
{
    Task<PagedResult<UserListItemDto>> ListAsync(
        int page,
        int pageSize,
        string? search = null,
        string? status = null,
        bool? emailConfirmed = null,
        Guid? tenantId = null,
        string? accountType = null,
        CancellationToken ct = default);

    Task<UserListItemDto> GetAsync(Guid id, Guid? tenantId = null, CancellationToken ct = default);

    Task<UserAccessDto> GetAccessAsync(Guid id, Guid tenantId, CancellationToken ct = default);

    Task<UserListItemDto> CreateAsync(CreateUserRequest request, Guid actorUserId, CancellationToken ct = default);

    Task<UserListItemDto> InviteAsync(InviteUserRequest request, Guid actorUserId, CancellationToken ct = default);

    Task<UserListItemDto> UpdateAsync(Guid id, UpdateUserRequest request, Guid actorUserId, CancellationToken ct = default);

    Task<UserListItemDto> UpdateStatusAsync(Guid id, UpdateUserStatusRequest request, Guid actorUserId, CancellationToken ct = default);

    Task<UserAccessDto> SetRolesAsync(Guid id, SetUserRolesRequest request, Guid actorUserId, CancellationToken ct = default);

    Task UnlockAsync(Guid id, Guid actorUserId, CancellationToken ct = default);

    Task ForcePasswordChangeAsync(Guid id, Guid actorUserId, CancellationToken ct = default);

    Task AdminResetPasswordAsync(Guid id, AdminResetPasswordRequest request, Guid actorUserId, CancellationToken ct = default);

    Task<MeAccessContextDto> GetMeAccessContextAsync(Guid userId, Guid? tenantId, Guid? membershipId, CancellationToken ct = default);
}

public sealed class UserAdminService : IUserAdminService
{
    private static readonly HashSet<string> PrivilegedRoleNames = new(StringComparer.OrdinalIgnoreCase)
    {
        "Super Admin", "System Admin", "Security Admin"
    };

    private readonly IUserRepository _users;
    private readonly ICredentialRepository _credentials;
    private readonly IUserProfileRepository _profiles;
    private readonly IMembershipRepository _memberships;
    private readonly IMemberRoleRepository _memberRoles;
    private readonly ITenantRepository _tenants;
    private readonly IRoleRepository _roles;
    private readonly IPasswordService _passwordService;
    private readonly IAuditLogRepository _auditLogs;
    private readonly ICacheService _cache;
    private readonly IUnitOfWork _uow;
    private readonly IAccessControlService _accessControl;
    private readonly IEmailSender _emailSender;
    private readonly ILogger<UserAdminService> _logger;

    public UserAdminService(
        IUserRepository users,
        ICredentialRepository credentials,
        IUserProfileRepository profiles,
        IMembershipRepository memberships,
        IMemberRoleRepository memberRoles,
        ITenantRepository tenants,
        IRoleRepository roles,
        IPasswordService passwordService,
        IAuditLogRepository auditLogs,
        ICacheService cache,
        IUnitOfWork uow,
        IAccessControlService accessControl,
        IEmailSender emailSender,
        ILogger<UserAdminService> logger)
    {
        _users = users;
        _credentials = credentials;
        _profiles = profiles;
        _memberships = memberships;
        _memberRoles = memberRoles;
        _tenants = tenants;
        _roles = roles;
        _passwordService = passwordService;
        _auditLogs = auditLogs;
        _cache = cache;
        _uow = uow;
        _accessControl = accessControl;
        _emailSender = emailSender;
        _logger = logger;
    }

    public async Task<PagedResult<UserListItemDto>> ListAsync(
        int page,
        int pageSize,
        string? search = null,
        string? status = null,
        bool? emailConfirmed = null,
        Guid? tenantId = null,
        string? accountType = null,
        CancellationToken ct = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var (items, total) = await _users.ListAsync(page, pageSize, search, status, emailConfirmed, ct);
        var dtos = new List<UserListItemDto>();
        foreach (var u in items)
        {
            if (!string.IsNullOrWhiteSpace(accountType) &&
                !u.AccountType.ToString().Equals(accountType, StringComparison.OrdinalIgnoreCase))
                continue;
            dtos.Add(await MapAsync(u, tenantId, ct));
        }

        return new PagedResult<UserListItemDto>
        {
            Items = dtos,
            Page = page,
            PageSize = pageSize,
            TotalCount = string.IsNullOrWhiteSpace(accountType) ? total : dtos.Count
        };
    }

    public async Task<UserListItemDto> GetAsync(Guid id, Guid? tenantId = null, CancellationToken ct = default)
    {
        var user = await _users.GetWithDetailsAsync(id, ct)
            ?? throw new AppException("not_found", "User not found.", 404);
        return await MapAsync(user, tenantId, ct);
    }

    public async Task<UserAccessDto> GetAccessAsync(Guid id, Guid tenantId, CancellationToken ct = default)
    {
        var user = await _users.GetByIdAsync(id, ct)
            ?? throw new AppException("not_found", "User not found.", 404);

        var membership = await _memberships.GetWithRolesByTenantUserAsync(tenantId, id, ct);
        if (membership is null)
        {
            return new UserAccessDto(
                user.Id, user.Email, null, tenantId,
                Array.Empty<UserRoleDto>(), Array.Empty<string>(), Array.Empty<UserScopeItemDto>());
        }

        var roles = membership.MemberRoles
            .Where(mr => mr.Role is not null)
            .Select(mr => new UserRoleDto(mr.Role!.Id, mr.Role.Name, mr.Role.IsSystem))
            .OrderBy(r => r.Name)
            .ToList();

        var permissions = membership.MemberRoles
            .SelectMany(mr => mr.Role?.RolePermissions ?? [])
            .Select(rp => rp.Permission?.Code)
            .Where(c => !string.IsNullOrWhiteSpace(c))
            .Cast<string>()
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(c => c)
            .ToList();

        var scopes = await _accessControl.ListScopesAsync(membership.Id, ct);
        var scopeItems = scopes.Select(s => new UserScopeItemDto(
            s.Id, s.ScopeType, s.ScopeValueCode ?? s.ScopeValueId?.ToString(), s.ScopeValueId, s.EffectiveToUtc)).ToList();

        return new UserAccessDto(user.Id, user.Email, membership.Id, tenantId, roles, permissions, scopeItems);
    }

    public async Task<UserListItemDto> CreateAsync(CreateUserRequest request, Guid actorUserId, CancellationToken ct = default)
    {
        var sendInvite = request.SendInvitation || string.IsNullOrWhiteSpace(request.Password);
        string password;
        if (sendInvite)
        {
            password = GenerateTempPassword();
        }
        else
        {
            if (!_passwordService.IsPasswordStrong(request.Password!, out var errors))
                throw new ValidationAppException(new Dictionary<string, string[]> { ["password"] = errors.ToArray() });
            password = request.Password!;
        }

        var existing = await _users.GetByEmailAsync(request.Email, ct);
        if (existing is not null)
            throw new AppException("conflict", "Email already registered.", 409);

        var roleIds = ResolveRoleIds(request.RoleId, request.RoleIds);
        if (request.TenantId.HasValue && roleIds.Count == 0)
            throw new AppException("validation_failed", "At least one role is required when assigning a tenant.", 400);

        await EnsureActorCanAssignRolesAsync(actorUserId, request.TenantId, roleIds, ct);

        var user = User.Create(request.Email, actorUserId);
        if (request.ForcePasswordChange || sendInvite)
            user.RequirePasswordChange(true, actorUserId);

        if (!string.IsNullOrWhiteSpace(request.AccountType) &&
            Enum.TryParse<AccountType>(request.AccountType, true, out var accountType))
            user.SetAccountType(accountType, actorUserId);

        if (sendInvite)
            user.Activate(actorUserId); // pending email confirm until invite accepted — still allow admin path
        else
        {
            user.Activate(actorUserId);
            user.ConfirmEmail();
        }

        await _users.AddAsync(user, ct);
        await _credentials.AddAsync(UserCredential.Create(user.Id, _passwordService.HashPassword(password)), ct);

        var profile = UserProfile.Create(user.Id, request.FirstName, request.LastName);
        if (!string.IsNullOrWhiteSpace(request.PhoneNumber))
            profile.Update(request.FirstName, request.LastName, null, request.PhoneNumber, null, null, null, actorUserId);
        await _profiles.AddAsync(profile, ct);
        await _uow.SaveChangesAsync(ct);

        Guid? membershipId = null;
        if (request.TenantId.HasValue)
        {
            membershipId = await EnsureMembershipWithRolesAsync(
                user.Id, request.TenantId.Value, roleIds, actorUserId, createIfMissing: true, ct);

            if (request.Scopes is { Count: > 0 } && membershipId.HasValue)
            {
                foreach (var s in request.Scopes)
                {
                    await _accessControl.AssignScopeAsync(new AssignDataScopeRequest(
                        MembershipId: membershipId.Value,
                        ScopeType: s.ScopeType,
                        ScopeValueId: s.OrganizationId,
                        ScopeValueCode: s.ScopeValue,
                        EffectiveToUtc: s.ExpiresAtUtc), actorUserId, ct);
                }
            }
        }

        await _auditLogs.AddAsync(AuditLog.Create(
            sendInvite ? "user.invite" : "user.create",
            "User",
            user.Id.ToString(),
            tenantId: request.TenantId,
            userId: actorUserId,
            newValuesJson: $"{{\"email\":\"{user.Email}\",\"accountType\":\"{user.AccountType}\",\"roleCount\":{roleIds.Count},\"invite\":{sendInvite.ToString().ToLowerInvariant()}}}"), ct);
        await _uow.SaveChangesAsync(ct);

        if (sendInvite)
        {
            await _emailSender.SendAsync(
                user.Email,
                "Invitation to FMCG platform",
                $"You have been invited. Temporary password: {password}. Please sign in and change your password.",
                ct);
        }

        _logger.LogInformation("User {Email} created by {Actor} (invite={Invite})", user.Email, actorUserId, sendInvite);
        var details = await _users.GetWithDetailsAsync(user.Id, ct) ?? user;
        return await MapAsync(details, request.TenantId, ct);
    }

    public Task<UserListItemDto> InviteAsync(InviteUserRequest request, Guid actorUserId, CancellationToken ct = default)
    {
        if (request.TenantId == Guid.Empty)
            throw new AppException("validation_failed", "TenantId is required for invitation.", 400);

        return CreateAsync(new CreateUserRequest(
            request.Email,
            Password: null,
            FirstName: request.FirstName,
            LastName: request.LastName,
            PhoneNumber: request.PhoneNumber,
            AccountType: request.AccountType,
            TenantId: request.TenantId,
            RoleIds: request.RoleIds,
            SendInvitation: true,
            ForcePasswordChange: true,
            Scopes: request.Scopes), actorUserId, ct);
    }

    public async Task<UserListItemDto> UpdateAsync(Guid id, UpdateUserRequest request, Guid actorUserId, CancellationToken ct = default)
    {
        var user = await _users.GetWithDetailsAsync(id, ct)
            ?? throw new AppException("not_found", "User not found.", 404);

        if (user.Profile is null)
        {
            var profile = UserProfile.Create(user.Id, request.FirstName, request.LastName, request.DisplayName);
            if (!string.IsNullOrWhiteSpace(request.PhoneNumber))
                profile.Update(request.FirstName, request.LastName, request.DisplayName, request.PhoneNumber, null, null, null, actorUserId);
            await _profiles.AddAsync(profile, ct);
            await _uow.SaveChangesAsync(ct);
            user = await _users.GetWithDetailsAsync(id, ct) ?? user;
        }
        else
        {
            user.Profile.Update(
                request.FirstName,
                request.LastName,
                request.DisplayName,
                request.PhoneNumber,
                avatarUrl: null,
                timeZone: null,
                locale: null,
                actorId: actorUserId);
            _profiles.Update(user.Profile);
        }

        if (!string.IsNullOrWhiteSpace(request.AccountType) &&
            Enum.TryParse<AccountType>(request.AccountType, true, out var accountType))
        {
            user.SetAccountType(accountType, actorUserId);
            _users.Update(user);
        }

        if (request.ForcePasswordChange.HasValue)
        {
            user.RequirePasswordChange(request.ForcePasswordChange.Value, actorUserId);
            _users.Update(user);
        }

        if (!string.IsNullOrWhiteSpace(request.Status) &&
            Enum.TryParse<UserStatus>(request.Status, true, out var status))
        {
            ApplyStatus(user, status, actorUserId);
            _users.Update(user);
        }

        if (!string.IsNullOrWhiteSpace(request.NewPassword))
        {
            if (!_passwordService.IsPasswordStrong(request.NewPassword, out var pwdErrors))
                throw new ValidationAppException(new Dictionary<string, string[]> { ["newPassword"] = pwdErrors.ToArray() });

            if (user.Credential is null)
                throw new AppException("invalid_state", "Credentials not found.", 400);

            user.Credential.UpdatePassword(_passwordService.HashPassword(request.NewPassword));
            _credentials.Update(user.Credential);
        }

        await _auditLogs.AddAsync(AuditLog.Create(
            "user.update",
            "User",
            user.Id.ToString(),
            userId: actorUserId,
            newValuesJson: System.Text.Json.JsonSerializer.Serialize(new
            {
                request.FirstName,
                request.LastName,
                request.DisplayName,
                request.PhoneNumber,
                request.Status,
                request.AccountType,
                request.ForcePasswordChange,
                passwordChanged = !string.IsNullOrWhiteSpace(request.NewPassword)
            })), ct);

        await _uow.SaveChangesAsync(ct);

        var details = await _users.GetWithDetailsAsync(user.Id, ct) ?? user;
        return await MapAsync(details, null, ct);
    }

    public async Task<UserListItemDto> UpdateStatusAsync(Guid id, UpdateUserStatusRequest request, Guid actorUserId, CancellationToken ct = default)
    {
        var user = await _users.GetWithDetailsAsync(id, ct)
            ?? throw new AppException("not_found", "User not found.", 404);

        if (!Enum.TryParse<UserStatus>(request.Status, true, out var status))
            throw new AppException("validation_failed", "Invalid status.", 400);

        ApplyStatus(user, status, actorUserId);
        _users.Update(user);
        await _auditLogs.AddAsync(AuditLog.Create(
            "user.status.update",
            "User",
            user.Id.ToString(),
            userId: actorUserId,
            newValuesJson: $"{{\"status\":\"{status}\"}}"), ct);
        await _uow.SaveChangesAsync(ct);

        return await MapAsync(user, null, ct);
    }

    public async Task<UserAccessDto> SetRolesAsync(Guid id, SetUserRolesRequest request, Guid actorUserId, CancellationToken ct = default)
    {
        _ = await _users.GetByIdAsync(id, ct)
            ?? throw new AppException("not_found", "User not found.", 404);

        var roleIds = (request.RoleIds ?? Array.Empty<Guid>())
            .Where(x => x != Guid.Empty)
            .Distinct()
            .ToList();

        if (roleIds.Count == 0)
            throw new AppException("validation_failed", "At least one role is required.", 400);

        if (id == actorUserId)
            throw new AppException("forbidden", "Cannot change your own roles (self-escalation denied).", 403);

        await EnsureActorCanAssignRolesAsync(actorUserId, request.TenantId, roleIds, ct);

        await EnsureMembershipWithRolesAsync(
            id, request.TenantId, roleIds, actorUserId, createIfMissing: true, ct);

        await _auditLogs.AddAsync(AuditLog.Create(
            "user.roles.set",
            "User",
            id.ToString(),
            tenantId: request.TenantId,
            userId: actorUserId,
            newValuesJson: System.Text.Json.JsonSerializer.Serialize(roleIds)), ct);
        await _uow.SaveChangesAsync(ct);

        return await GetAccessAsync(id, request.TenantId, ct);
    }

    public async Task UnlockAsync(Guid id, Guid actorUserId, CancellationToken ct = default)
    {
        var user = await _users.GetByIdAsync(id, ct)
            ?? throw new AppException("not_found", "User not found.", 404);
        user.Unlock(actorUserId);
        _users.Update(user);
        await _auditLogs.AddAsync(AuditLog.Create("user.unlock", "User", id.ToString(), userId: actorUserId), ct);
        await _uow.SaveChangesAsync(ct);
    }

    public async Task ForcePasswordChangeAsync(Guid id, Guid actorUserId, CancellationToken ct = default)
    {
        var user = await _users.GetByIdAsync(id, ct)
            ?? throw new AppException("not_found", "User not found.", 404);
        user.RequirePasswordChange(true, actorUserId);
        _users.Update(user);
        await _auditLogs.AddAsync(AuditLog.Create("user.force_password_change", "User", id.ToString(), userId: actorUserId), ct);
        await _uow.SaveChangesAsync(ct);
    }

    public async Task AdminResetPasswordAsync(Guid id, AdminResetPasswordRequest request, Guid actorUserId, CancellationToken ct = default)
    {
        var user = await _users.GetWithDetailsAsync(id, ct)
            ?? throw new AppException("not_found", "User not found.", 404);

        var pwd = string.IsNullOrWhiteSpace(request.NewPassword) ? GenerateTempPassword() : request.NewPassword!;
        if (!_passwordService.IsPasswordStrong(pwd, out var errors))
            throw new ValidationAppException(new Dictionary<string, string[]> { ["newPassword"] = errors.ToArray() });

        if (user.Credential is null)
            throw new AppException("invalid_state", "Credentials not found.", 400);

        user.Credential.UpdatePassword(_passwordService.HashPassword(pwd));
        _credentials.Update(user.Credential);
        if (request.ForceChange)
        {
            user.RequirePasswordChange(true, actorUserId);
            _users.Update(user);
        }

        await _auditLogs.AddAsync(AuditLog.Create("user.reset_password", "User", id.ToString(), userId: actorUserId), ct);
        await _uow.SaveChangesAsync(ct);

        if (string.IsNullOrWhiteSpace(request.NewPassword))
        {
            await _emailSender.SendAsync(
                user.Email,
                "Password reset",
                $"Your password was reset by an administrator. Temporary password: {pwd}",
                ct);
        }
    }

    public async Task<MeAccessContextDto> GetMeAccessContextAsync(
        Guid userId, Guid? tenantId, Guid? membershipId, CancellationToken ct = default)
    {
        var user = await _users.GetByIdAsync(userId, ct)
            ?? throw new AppException("not_found", "User not found.", 404);

        IReadOnlyList<string> roles = Array.Empty<string>();
        IReadOnlyList<string> permissions = Array.Empty<string>();
        IReadOnlyList<UserScopeItemDto> scopes = Array.Empty<UserScopeItemDto>();
        Guid? mid = membershipId;

        if (tenantId.HasValue)
        {
            var access = await GetAccessAsync(userId, tenantId.Value, ct);
            roles = access.Roles.Select(r => r.Name).ToList();
            permissions = access.Permissions;
            scopes = access.Scopes ?? Array.Empty<UserScopeItemDto>();
            mid = access.MembershipId ?? mid;
        }

        var isSuper = roles.Any(r => r.Equals("Super Admin", StringComparison.OrdinalIgnoreCase))
                      || permissions.Contains("AUTHENTICATION.ADMIN.FULL", StringComparer.OrdinalIgnoreCase);

        return new MeAccessContextDto(
            user.Id, user.Email, tenantId, mid, user.AccountType.ToString(),
            roles.ToList(), permissions.ToList(), scopes.ToList(), isSuper);
    }

    private async Task EnsureActorCanAssignRolesAsync(
        Guid actorUserId, Guid? tenantId, IReadOnlyList<Guid> roleIds, CancellationToken ct)
    {
        if (roleIds.Count == 0) return;

        var actorMembership = tenantId.HasValue
            ? await _memberships.GetWithRolesByTenantUserAsync(tenantId.Value, actorUserId, ct)
            : null;

        var actorRoleNames = actorMembership?.MemberRoles
            .Where(mr => mr.Role is not null)
            .Select(mr => mr.Role!.Name)
            .ToHashSet(StringComparer.OrdinalIgnoreCase)
            ?? new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        var actorIsSuper = actorRoleNames.Contains("Super Admin");

        foreach (var roleId in roleIds)
        {
            var role = await _roles.GetByIdAsync(roleId, ct)
                ?? throw new AppException("not_found", $"Role {roleId} not found.", 404);

            if (PrivilegedRoleNames.Contains(role.Name) && !actorIsSuper)
                throw new AppException("forbidden",
                    $"Cannot assign privileged role '{role.Name}' — requires Super Admin.", 403);
        }
    }

    private async Task<Guid> EnsureMembershipWithRolesAsync(
        Guid userId,
        Guid tenantId,
        IReadOnlyList<Guid> roleIds,
        Guid actorUserId,
        bool createIfMissing,
        CancellationToken ct)
    {
        var tenant = await _tenants.GetByIdAsync(tenantId, ct)
            ?? throw new AppException("not_found", "Tenant not found.", 404);
        if (!tenant.IsOperational())
            throw new AppException("tenant_unavailable", "Tenant is not available.", 403);

        var membership = await _memberships.GetWithRolesByTenantUserAsync(tenantId, userId, ct);
        if (membership is null)
        {
            if (!createIfMissing)
                throw new AppException("not_found", "User is not a member of this tenant.", 404);

            membership = TenantMembership.Create(tenantId, userId);
            await _memberships.AddAsync(membership, ct);
            await _uow.SaveChangesAsync(ct);
            membership = await _memberships.GetWithRolesByTenantUserAsync(tenantId, userId, ct)
                ?? membership;
        }

        var validatedRoles = new List<Role>();
        foreach (var roleId in roleIds)
        {
            var role = await _roles.GetByIdAsync(roleId, ct)
                ?? throw new AppException("not_found", $"Role {roleId} not found.", 404);
            if (role.TenantId is not null && role.TenantId != tenantId)
                throw new AppException("forbidden", $"Role '{role.Name}' does not belong to tenant.", 403);
            validatedRoles.Add(role);
        }

        var desired = validatedRoles.Select(r => r.Id).ToHashSet();
        var current = membership.MemberRoles.Select(mr => mr.RoleId).ToHashSet();

        foreach (var roleId in desired.Except(current))
            await _memberRoles.AddAsync(MemberRole.Create(membership.Id, roleId, actorUserId), ct);

        foreach (var roleId in current.Except(desired))
            await _memberRoles.RemoveAsync(membership.Id, roleId, ct);

        await _uow.SaveChangesAsync(ct);
        await _cache.RemoveAsync($"perms:{membership.Id}", ct);
        await _cache.RemoveAsync($"roles:{membership.Id}", ct);
        return membership.Id;
    }

    private static List<Guid> ResolveRoleIds(Guid? roleId, IReadOnlyList<Guid>? roleIds)
    {
        var ids = new List<Guid>();
        if (roleIds is { Count: > 0 })
            ids.AddRange(roleIds.Where(x => x != Guid.Empty));
        if (roleId.HasValue && roleId.Value != Guid.Empty)
            ids.Add(roleId.Value);
        return ids.Distinct().ToList();
    }

    private static void ApplyStatus(User user, UserStatus status, Guid actorUserId)
    {
        switch (status)
        {
            case UserStatus.Active: user.Activate(actorUserId); break;
            case UserStatus.Inactive: user.Deactivate(actorUserId); break;
            case UserStatus.Suspended: user.Suspend(actorUserId); break;
            default:
                throw new AppException("validation_failed", "Status transition not supported.", 400);
        }
    }

    private static string GenerateTempPassword()
    {
        // Meets typical complexity: upper, lower, digit, symbol, length 16
        const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnopqrstuvwxyz23456789!@#$%";
        var bytes = RandomNumberGenerator.GetBytes(16);
        var s = new char[16];
        for (var i = 0; i < 16; i++)
            s[i] = chars[bytes[i] % chars.Length];
        return new string(s) + "Aa1!";
    }

    private async Task<UserListItemDto> MapAsync(User u, Guid? tenantId, CancellationToken ct)
    {
        var memberships = await _memberships.GetByUserIdAsync(u.Id, ct);
        Guid? membershipId = null;
        var roles = new List<UserRoleDto>();

        if (tenantId.HasValue)
        {
            var membership = await _memberships.GetWithRolesByTenantUserAsync(tenantId.Value, u.Id, ct);
            if (membership is not null)
            {
                membershipId = membership.Id;
                roles = membership.MemberRoles
                    .Where(mr => mr.Role is not null)
                    .Select(mr => new UserRoleDto(mr.Role!.Id, mr.Role.Name, mr.Role.IsSystem))
                    .OrderBy(r => r.Name)
                    .ToList();
            }
        }

        return new UserListItemDto(
            u.Id,
            u.Email,
            u.Status.ToString(),
            u.EmailConfirmed,
            u.Profile?.FirstName,
            u.Profile?.LastName,
            u.Profile?.DisplayName,
            u.Profile?.PhoneNumber,
            u.AccountType.ToString(),
            u.MustChangePassword,
            u.LastLoginAtUtc,
            u.CreatedAtUtc,
            memberships.Count,
            roles,
            membershipId);
    }
}
