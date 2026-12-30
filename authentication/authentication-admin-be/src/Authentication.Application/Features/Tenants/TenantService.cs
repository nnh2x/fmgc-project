using Authentication.Application.Common.Exceptions;
using Authentication.Application.Common.Models;
using Authentication.Application.DTOs;
using Authentication.Application.Interfaces;
using Authentication.Application.Options;
using Authentication.Domain.Entities;
using Authentication.Domain.Enums;
using Microsoft.Extensions.Options;

namespace Authentication.Application.Features.Tenants;

public interface ITenantService
{
    Task<TenantDto> CreateAsync(CreateTenantRequest request, Guid actorUserId, CancellationToken ct = default);
    Task<TenantDto> GetAsync(Guid id, CancellationToken ct = default);
    Task<TenantDto> UpdateAsync(Guid id, UpdateTenantRequest request, Guid actorUserId, CancellationToken ct = default);
    Task<PagedResult<TenantDto>> ListAsync(int page, int pageSize, string? search, CancellationToken ct = default);
    Task<IReadOnlyList<MemberDto>> GetMembersAsync(Guid tenantId, CancellationToken ct = default);
    Task<InvitationDto> InviteAsync(Guid tenantId, InviteMemberRequest request, Guid actorUserId, CancellationToken ct = default);
    Task AcceptInvitationAsync(AcceptInvitationRequest request, Guid? existingUserId, string? ipAddress, CancellationToken ct = default);
    Task RemoveMemberAsync(Guid tenantId, Guid membershipId, Guid actorUserId, CancellationToken ct = default);
    Task SuspendMemberAsync(Guid tenantId, Guid membershipId, Guid actorUserId, CancellationToken ct = default);
}

public sealed class TenantService : ITenantService
{
    private readonly ITenantRepository _tenants;
    private readonly ITenantSettingsRepository _settings;
    private readonly IMembershipRepository _memberships;
    private readonly IUserRepository _users;
    private readonly ICredentialRepository _credentials;
    private readonly IUserProfileRepository _profiles;
    private readonly IInvitationRepository _invitations;
    private readonly IRoleRepository _roles;
    private readonly IMemberRoleRepository _memberRoles;
    private readonly IPermissionService _permissions;
    private readonly ITokenService _tokenService;
    private readonly IPasswordService _passwordService;
    private readonly IEmailSender _emailSender;
    private readonly IAuditLogRepository _auditLogs;
    private readonly IUnitOfWork _uow;
    private readonly SecurityOptions _security;

    public TenantService(
        ITenantRepository tenants,
        ITenantSettingsRepository settings,
        IMembershipRepository memberships,
        IUserRepository users,
        ICredentialRepository credentials,
        IUserProfileRepository profiles,
        IInvitationRepository invitations,
        IRoleRepository roles,
        IMemberRoleRepository memberRoles,
        IPermissionService permissions,
        ITokenService tokenService,
        IPasswordService passwordService,
        IEmailSender emailSender,
        IAuditLogRepository auditLogs,
        IUnitOfWork uow,
        IOptions<SecurityOptions> security)
    {
        _tenants = tenants;
        _settings = settings;
        _memberships = memberships;
        _users = users;
        _credentials = credentials;
        _profiles = profiles;
        _invitations = invitations;
        _roles = roles;
        _memberRoles = memberRoles;
        _permissions = permissions;
        _tokenService = tokenService;
        _passwordService = passwordService;
        _emailSender = emailSender;
        _auditLogs = auditLogs;
        _uow = uow;
        _security = security.Value;
    }

    public async Task<TenantDto> CreateAsync(CreateTenantRequest request, Guid actorUserId, CancellationToken ct = default)
    {
        var existing = await _tenants.GetBySlugAsync(request.Slug, ct);
        if (existing is not null)
            throw new AppException("conflict", "Tenant slug already exists.", 409);

        var tenant = Tenant.Create(request.Name, request.Slug, actorUserId);
        await _tenants.AddAsync(tenant, ct);
        await _settings.AddAsync(TenantSettings.CreateDefault(tenant.Id), ct);

        var membership = TenantMembership.Create(tenant.Id, actorUserId, isDefault: false);
        await _memberships.AddAsync(membership, ct);

        var ownerRole = await _roles.GetByNameAsync("Tenant Owner", null, ct);
        if (ownerRole is not null)
            await _memberRoles.AddAsync(MemberRole.Create(membership.Id, ownerRole.Id, actorUserId), ct);

        await _auditLogs.AddAsync(AuditLog.Create(
            "tenant.create",
            "Tenant",
            tenant.Id.ToString(),
            tenantId: tenant.Id,
            userId: actorUserId), ct);

        await _uow.SaveChangesAsync(ct);
        return Map(tenant);
    }

    public async Task<TenantDto> GetAsync(Guid id, CancellationToken ct = default)
    {
        var tenant = await _tenants.GetByIdAsync(id, ct)
            ?? throw new AppException("not_found", "Tenant not found.", 404);
        return Map(tenant);
    }

    public async Task<TenantDto> UpdateAsync(Guid id, UpdateTenantRequest request, Guid actorUserId, CancellationToken ct = default)
    {
        var tenant = await _tenants.GetByIdAsync(id, ct)
            ?? throw new AppException("not_found", "Tenant not found.", 404);

        tenant.Update(request.Name, actorId: actorUserId);

        if (!string.IsNullOrWhiteSpace(request.Status) &&
            Enum.TryParse<TenantStatus>(request.Status, true, out var status))
        {
            switch (status)
            {
                case TenantStatus.Active: tenant.Activate(actorUserId); break;
                case TenantStatus.Inactive: tenant.Deactivate(actorUserId); break;
                case TenantStatus.Suspended: tenant.Suspend(actorUserId); break;
            }
        }

        _tenants.Update(tenant);
        await _auditLogs.AddAsync(AuditLog.Create(
            "tenant.update",
            "Tenant",
            tenant.Id.ToString(),
            tenantId: tenant.Id,
            userId: actorUserId), ct);
        await _uow.SaveChangesAsync(ct);
        return Map(tenant);
    }

    public async Task<PagedResult<TenantDto>> ListAsync(int page, int pageSize, string? search, CancellationToken ct = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var (items, total) = await _tenants.ListAsync(page, pageSize, search, ct);
        return new PagedResult<TenantDto>
        {
            Items = items.Select(Map).ToList(),
            Page = page,
            PageSize = pageSize,
            TotalCount = total
        };
    }

    public async Task<IReadOnlyList<MemberDto>> GetMembersAsync(Guid tenantId, CancellationToken ct = default)
    {
        _ = await _tenants.GetByIdAsync(tenantId, ct)
            ?? throw new AppException("not_found", "Tenant not found.", 404);

        var memberships = await _memberships.GetByTenantIdAsync(tenantId, ct);
        var result = new List<MemberDto>();
        foreach (var m in memberships)
        {
            var user = m.User ?? await _users.GetWithDetailsAsync(m.UserId, ct);
            var roles = await _permissions.GetRoleNamesAsync(m.Id, ct);
            result.Add(new MemberDto(
                m.Id,
                m.UserId,
                user?.Email ?? string.Empty,
                user?.Profile?.DisplayName,
                m.Status.ToString(),
                m.IsDefault,
                roles.ToList(),
                m.JoinedAtUtc));
        }

        return result;
    }

    public async Task<InvitationDto> InviteAsync(Guid tenantId, InviteMemberRequest request, Guid actorUserId, CancellationToken ct = default)
    {
        var tenant = await _tenants.GetByIdAsync(tenantId, ct)
            ?? throw new AppException("not_found", "Tenant not found.", 404);

        var email = request.Email.Trim().ToLowerInvariant();
        var existingUser = await _users.GetByEmailAsync(email, ct);
        if (existingUser is not null)
        {
            var existingMembership = await _memberships.GetAsync(tenantId, existingUser.Id, ct);
            if (existingMembership is not null && existingMembership.Status != MembershipStatus.Inactive)
                throw new AppException("conflict", "User is already a member of this tenant.", 409);
        }

        if (request.RoleId.HasValue)
        {
            var role = await _roles.GetByIdAsync(request.RoleId.Value, ct)
                ?? throw new AppException("not_found", "Role not found.", 404);
            if (role.TenantId is not null && role.TenantId != tenantId)
                throw new AppException("forbidden", "Role does not belong to this tenant.", 403);
        }

        var plain = _tokenService.GenerateSecureToken(32);
        var invitation = TenantInvitation.Create(
            tenantId,
            email,
            _tokenService.HashToken(plain),
            actorUserId,
            DateTime.UtcNow.AddDays(_security.InvitationTokenDays),
            request.RoleId);

        await _invitations.AddAsync(invitation, ct);
        await _auditLogs.AddAsync(AuditLog.Create(
            "tenant.invite",
            "TenantInvitation",
            invitation.Id.ToString(),
            tenantId: tenantId,
            userId: actorUserId,
            newValuesJson: $"{{\"email\":\"{email}\"}}"), ct);
        await _uow.SaveChangesAsync(ct);

        await _emailSender.SendAsync(
            email,
            $"Invitation to {tenant.Name}",
            $"You have been invited to join {tenant.Name}. Invitation token: {plain}",
            ct);

        return new InvitationDto(
            invitation.Id,
            invitation.Email,
            invitation.Status.ToString(),
            invitation.ExpiresAtUtc,
            invitation.RoleId,
            invitation.CreatedAtUtc);
    }

    public async Task AcceptInvitationAsync(AcceptInvitationRequest request, Guid? existingUserId, string? ipAddress, CancellationToken ct = default)
    {
        var hash = _tokenService.HashToken(request.Token);
        var invitation = await _invitations.GetByHashAsync(hash, ct)
            ?? throw new AppException("invalid_token", "Invalid or expired invitation.", 400);

        invitation.EnsurePending();

        User user;
        if (existingUserId.HasValue)
        {
            user = await _users.GetByIdAsync(existingUserId.Value, ct)
                ?? throw new AppException("not_found", "User not found.", 404);
            if (!string.Equals(user.Email, invitation.Email, StringComparison.OrdinalIgnoreCase))
                throw new AppException("forbidden", "Invitation email does not match the signed-in user.", 403);
        }
        else
        {
            var existing = await _users.GetByEmailAsync(invitation.Email, ct);
            if (existing is not null)
            {
                user = existing;
            }
            else
            {
                if (string.IsNullOrWhiteSpace(request.Password))
                    throw new AppException("password_required", "Password is required to create an account.", 400);

                if (!_passwordService.IsPasswordStrong(request.Password, out var errors))
                    throw new ValidationAppException(new Dictionary<string, string[]> { ["password"] = errors.ToArray() });

                user = User.Create(invitation.Email);
                user.Activate();
                user.ConfirmEmail();
                await _users.AddAsync(user, ct);
                await _credentials.AddAsync(UserCredential.Create(user.Id, _passwordService.HashPassword(request.Password)), ct);
                await _profiles.AddAsync(UserProfile.Create(user.Id, request.FirstName, request.LastName), ct);
                await _uow.SaveChangesAsync(ct);
            }
        }

        var membership = await _memberships.GetAsync(invitation.TenantId, user.Id, ct);
        if (membership is null)
        {
            membership = TenantMembership.Create(invitation.TenantId, user.Id);
            await _memberships.AddAsync(membership, ct);
            await _uow.SaveChangesAsync(ct);
        }
        else
        {
            membership.Activate(user.Id);
            _memberships.Update(membership);
        }

        if (invitation.RoleId.HasValue)
        {
            var exists = await _memberRoles.ExistsAsync(membership.Id, invitation.RoleId.Value, ct);
            if (!exists)
                await _memberRoles.AddAsync(MemberRole.Create(membership.Id, invitation.RoleId.Value, user.Id), ct);
        }

        invitation.Accept(user.Id);
        _invitations.Update(invitation);

        await _auditLogs.AddAsync(AuditLog.Create(
            "tenant.invite.accept",
            "TenantInvitation",
            invitation.Id.ToString(),
            tenantId: invitation.TenantId,
            userId: user.Id,
            membershipId: membership.Id,
            ipAddress: ipAddress), ct);

        await _uow.SaveChangesAsync(ct);
    }

    public async Task RemoveMemberAsync(Guid tenantId, Guid membershipId, Guid actorUserId, CancellationToken ct = default)
    {
        var membership = await _memberships.GetByIdAsync(membershipId, ct)
            ?? throw new AppException("not_found", "Membership not found.", 404);

        if (membership.TenantId != tenantId)
            throw new AppException("not_found", "Membership not found.", 404);

        membership.Deactivate(actorUserId);
        _memberships.Update(membership);

        await _auditLogs.AddAsync(AuditLog.Create(
            "tenant.member.remove",
            "TenantMembership",
            membershipId.ToString(),
            tenantId: tenantId,
            userId: actorUserId,
            membershipId: membershipId), ct);

        await _uow.SaveChangesAsync(ct);
    }

    public async Task SuspendMemberAsync(Guid tenantId, Guid membershipId, Guid actorUserId, CancellationToken ct = default)
    {
        var membership = await _memberships.GetByIdAsync(membershipId, ct)
            ?? throw new AppException("not_found", "Membership not found.", 404);

        if (membership.TenantId != tenantId)
            throw new AppException("not_found", "Membership not found.", 404);

        membership.Suspend(actorUserId);
        _memberships.Update(membership);

        await _auditLogs.AddAsync(AuditLog.Create(
            "tenant.member.suspend",
            "TenantMembership",
            membershipId.ToString(),
            tenantId: tenantId,
            userId: actorUserId,
            membershipId: membershipId), ct);

        await _uow.SaveChangesAsync(ct);
    }

    private static TenantDto Map(Tenant t) => new(
        t.Id,
        t.Name,
        t.Slug,
        t.Status.ToString(),
        t.CreatedAtUtc);
}
