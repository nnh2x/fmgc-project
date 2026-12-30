using Authentication.Application.Common.Exceptions;
using Authentication.Application.DTOs;
using Authentication.Application.Interfaces;
using Authentication.Application.Options;
using Authentication.Domain.Entities;
using Authentication.Domain.Enums;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Authentication.Application.Features.Authentication;

public interface IAuthService
{
    Task<LoginResponse> LoginAsync(LoginRequest request, string? ipAddress, string? userAgent, CancellationToken ct = default);
    /// <summary>
    /// Tenant-bound login for other services. TenantId or TenantSlug is mandatory;
    /// tokens are always issued for that tenant only (no default/auto-pick).
    /// </summary>
    Task<TenantLoginResponse> TenantLoginAsync(TenantLoginRequest request, string? ipAddress, string? userAgent, CancellationToken ct = default);
    Task<LoginResponse> VerifyMfaAsync(MfaVerifyRequest request, string? ipAddress, string? userAgent, CancellationToken ct = default);
    Task<TenantLoginResponse> TenantVerifyMfaAsync(TenantMfaVerifyRequest request, string? ipAddress, string? userAgent, CancellationToken ct = default);
    Task<AuthTokensDto> RefreshAsync(string refreshToken, string? ipAddress, string? userAgent, CancellationToken ct = default);
    Task LogoutAsync(Guid userId, string? refreshToken, string? sessionId, bool allDevices, CancellationToken ct = default);
    Task<UserMeDto> GetMeAsync(Guid userId, Guid? tenantId, Guid? membershipId, CancellationToken ct = default);
    Task<AuthTokensDto> SwitchTenantAsync(Guid userId, Guid sessionEntityId, string sessionId, SwitchTenantRequest request, string? ipAddress, CancellationToken ct = default);
    Task ChangePasswordAsync(Guid userId, ChangePasswordRequest request, CancellationToken ct = default);
    Task ForgotPasswordAsync(ForgotPasswordRequest request, string? ipAddress, CancellationToken ct = default);
    Task ResetPasswordAsync(ResetPasswordRequest request, string? ipAddress, CancellationToken ct = default);
    Task<LoginResponse> RegisterAsync(RegisterRequest request, string? ipAddress, string? userAgent, CancellationToken ct = default);
    Task<IReadOnlyList<TenantSummaryDto>> GetUserTenantsAsync(Guid userId, CancellationToken ct = default);
}

public sealed class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly ICredentialRepository _credentials;
    private readonly IUserProfileRepository _profiles;
    private readonly ITenantRepository _tenants;
    private readonly ITenantSettingsRepository _tenantSettings;
    private readonly IMembershipRepository _memberships;
    private readonly IRoleRepository _roles;
    private readonly IMemberRoleRepository _memberRoles;
    private readonly ISessionRepository _sessions;
    private readonly IRefreshTokenRepository _refreshTokens;
    private readonly ILoginAttemptRepository _loginAttempts;
    private readonly IPasswordResetTokenRepository _passwordResetTokens;
    private readonly IUserMfaRepository _userMfa;
    private readonly ISecurityEventRepository _securityEvents;
    private readonly IAuditLogRepository _auditLogs;
    private readonly IPasswordService _passwordService;
    private readonly ITokenService _tokenService;
    private readonly IPermissionService _permissionService;
    private readonly IMfaService _mfaService;
    private readonly IEmailSender _emailSender;
    private readonly IUnitOfWork _uow;
    private readonly JwtOptions _jwtOptions;
    private readonly SecurityOptions _securityOptions;
    private readonly ILogger<AuthService> _logger;

    private const string GenericAuthFailure = "Invalid email or password.";

    public AuthService(
        IUserRepository users,
        ICredentialRepository credentials,
        IUserProfileRepository profiles,
        ITenantRepository tenants,
        ITenantSettingsRepository tenantSettings,
        IMembershipRepository memberships,
        IRoleRepository roles,
        IMemberRoleRepository memberRoles,
        ISessionRepository sessions,
        IRefreshTokenRepository refreshTokens,
        ILoginAttemptRepository loginAttempts,
        IPasswordResetTokenRepository passwordResetTokens,
        IUserMfaRepository userMfa,
        ISecurityEventRepository securityEvents,
        IAuditLogRepository auditLogs,
        IPasswordService passwordService,
        ITokenService tokenService,
        IPermissionService permissionService,
        IMfaService mfaService,
        IEmailSender emailSender,
        IUnitOfWork uow,
        IOptions<JwtOptions> jwtOptions,
        IOptions<SecurityOptions> securityOptions,
        ILogger<AuthService> logger)
    {
        _users = users;
        _credentials = credentials;
        _profiles = profiles;
        _tenants = tenants;
        _tenantSettings = tenantSettings;
        _memberships = memberships;
        _roles = roles;
        _memberRoles = memberRoles;
        _sessions = sessions;
        _refreshTokens = refreshTokens;
        _loginAttempts = loginAttempts;
        _passwordResetTokens = passwordResetTokens;
        _userMfa = userMfa;
        _securityEvents = securityEvents;
        _auditLogs = auditLogs;
        _passwordService = passwordService;
        _tokenService = tokenService;
        _permissionService = permissionService;
        _mfaService = mfaService;
        _emailSender = emailSender;
        _uow = uow;
        _jwtOptions = jwtOptions.Value;
        _securityOptions = securityOptions.Value;
        _logger = logger;
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request, string? ipAddress, string? userAgent, CancellationToken ct = default)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await AuthenticateCredentialsAsync(email, request.Password, requestedTenantId: request.TenantId, ipAddress, userAgent, ct);

        var memberships = await _memberships.GetByUserIdAsync(user.Id, ct);
        var activeMemberships = memberships.Where(m => m.IsActive()).ToList();

        TenantMembership? selectedMembership = null;
        Tenant? selectedTenant = null;
        if (request.TenantId.HasValue)
        {
            (selectedTenant, selectedMembership) = await ResolveRequiredTenantMembershipAsync(
                user.Id, email, request.TenantId, tenantSlug: null, ipAddress, userAgent, ct);
        }
        else if (activeMemberships.Count == 1)
        {
            selectedMembership = activeMemberships[0];
            selectedTenant = selectedMembership.Tenant ?? await _tenants.GetByIdAsync(selectedMembership.TenantId, ct);
        }
        else if (activeMemberships.Count > 1)
        {
            selectedMembership = activeMemberships.FirstOrDefault(m => m.IsDefault) ?? activeMemberships[0];
            selectedTenant = selectedMembership.Tenant ?? await _tenants.GetByIdAsync(selectedMembership.TenantId, ct);
        }

        EnsureMembershipTenantIntegrity(selectedMembership, selectedTenant);

        var mfa = await _userMfa.GetByUserIdAsync(user.Id, ct);
        if (mfa is { IsEnabled: true })
        {
            var mfaToken = _tokenService.CreateMfaChallengeToken(
                user.Id,
                selectedMembership?.TenantId,
                selectedMembership?.Id,
                out _);

            await _securityEvents.AddAsync(SecurityEvent.Create(
                SecurityEventType.LoginSuccess,
                "Credentials valid; MFA challenge issued.",
                userId: user.Id,
                tenantId: selectedMembership?.TenantId,
                ipAddress: ipAddress,
                userAgent: userAgent), ct);
            await _uow.SaveChangesAsync(ct);

            return new LoginResponse(
                RequiresMfa: true,
                MfaToken: mfaToken,
                Tokens: null,
                User: null,
                Tenants: await MapTenantsAsync(activeMemberships, ct),
                SelectedTenantId: selectedMembership?.TenantId);
        }

        user.RecordSuccessfulLogin();
        _users.Update(user);

        var tokens = await IssueTokensAsync(
            user, selectedMembership, selectedTenant?.Slug, request.DeviceName, request.DeviceFingerprint, ipAddress, userAgent, ct);

        await _loginAttempts.AddAsync(LoginAttempt.Success(email, user.Id, selectedMembership?.TenantId, ipAddress, userAgent), ct);
        await _securityEvents.AddAsync(SecurityEvent.Create(
            SecurityEventType.LoginSuccess,
            "User logged in successfully.",
            userId: user.Id,
            tenantId: selectedMembership?.TenantId,
            ipAddress: ipAddress,
            userAgent: userAgent), ct);
        await _uow.SaveChangesAsync(ct);

        var me = await GetMeAsync(user.Id, selectedMembership?.TenantId, selectedMembership?.Id, ct);
        return new LoginResponse(false, null, tokens, me, await MapTenantsAsync(activeMemberships, ct), selectedMembership?.TenantId);
    }

    public async Task<TenantLoginResponse> TenantLoginAsync(
        TenantLoginRequest request,
        string? ipAddress,
        string? userAgent,
        CancellationToken ct = default)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var clientTag = string.IsNullOrWhiteSpace(request.ClientId) ? null : request.ClientId.Trim();

        // 1) Authenticate identity (password) without guessing tenant
        var user = await AuthenticateCredentialsAsync(
            email, request.Password, requestedTenantId: request.TenantId, ipAddress, userAgent, ct);

        // 2) Resolve EXACTLY one tenant (id XOR slug) then bind membership for that tenant only
        var (tenant, membership) = await ResolveRequiredTenantMembershipAsync(
            user.Id, email, request.TenantId, request.TenantSlug, ipAddress, userAgent, ct);

        EnsureMembershipTenantIntegrity(membership, tenant);

        var mfa = await _userMfa.GetByUserIdAsync(user.Id, ct);
        if (mfa is { IsEnabled: true })
        {
            // MFA challenge is locked to the same tid+mid pair
            var mfaToken = _tokenService.CreateMfaChallengeToken(user.Id, tenant.Id, membership.Id, out _);

            await _securityEvents.AddAsync(SecurityEvent.Create(
                SecurityEventType.LoginSuccess,
                BuildClientMessage(clientTag, "Credentials valid; tenant-bound MFA challenge issued."),
                userId: user.Id,
                tenantId: tenant.Id,
                ipAddress: ipAddress,
                userAgent: userAgent), ct);
            await _uow.SaveChangesAsync(ct);

            return new TenantLoginResponse(
                RequiresMfa: true,
                MfaToken: mfaToken,
                Tokens: null,
                User: null,
                Tenant: await BuildTenantBoundContextAsync(tenant, membership, ct));
        }

        user.RecordSuccessfulLogin();
        _users.Update(user);

        var tokens = await IssueTokensAsync(
            user, membership, tenant.Slug, request.DeviceName, request.DeviceFingerprint, ipAddress, userAgent, ct);

        await _loginAttempts.AddAsync(LoginAttempt.Success(email, user.Id, tenant.Id, ipAddress, userAgent), ct);
        await _securityEvents.AddAsync(SecurityEvent.Create(
            SecurityEventType.LoginSuccess,
            BuildClientMessage(clientTag, $"Tenant login success for slug={tenant.Slug}."),
            userId: user.Id,
            tenantId: tenant.Id,
            ipAddress: ipAddress,
            userAgent: userAgent), ct);
        await _auditLogs.AddAsync(AuditLog.Create(
            "auth.tenant_login",
            "Tenant",
            tenant.Id.ToString(),
            tenantId: tenant.Id,
            userId: user.Id,
            membershipId: membership.Id,
            ipAddress: ipAddress,
            newValuesJson: clientTag is null ? null : $"{{\"clientId\":\"{clientTag}\"}}"), ct);
        await _uow.SaveChangesAsync(ct);

        var me = await GetMeAsync(user.Id, tenant.Id, membership.Id, ct);
        return new TenantLoginResponse(
            false,
            null,
            tokens,
            me,
            await BuildTenantBoundContextAsync(tenant, membership, ct));
    }

    public async Task<LoginResponse> VerifyMfaAsync(MfaVerifyRequest request, string? ipAddress, string? userAgent, CancellationToken ct = default)
    {
        var (user, membership, tenant) = await CompleteMfaAsync(
            request.MfaToken, request.Code, requireTenantBound: false, ipAddress, userAgent, ct);

        var tokens = await IssueTokensAsync(
            user, membership, tenant?.Slug, request.DeviceName, request.DeviceFingerprint, ipAddress, userAgent, ct);

        await _securityEvents.AddAsync(SecurityEvent.Create(
            SecurityEventType.MfaChallengeSuccess,
            "MFA verified; session issued.",
            userId: user.Id,
            tenantId: membership?.TenantId,
            ipAddress: ipAddress,
            userAgent: userAgent), ct);
        await _uow.SaveChangesAsync(ct);

        var memberships = (await _memberships.GetByUserIdAsync(user.Id, ct)).Where(m => m.IsActive()).ToList();
        var me = await GetMeAsync(user.Id, membership?.TenantId, membership?.Id, ct);
        return new LoginResponse(false, null, tokens, me, await MapTenantsAsync(memberships, ct), membership?.TenantId);
    }

    public async Task<TenantLoginResponse> TenantVerifyMfaAsync(
        TenantMfaVerifyRequest request,
        string? ipAddress,
        string? userAgent,
        CancellationToken ct = default)
    {
        var clientTag = string.IsNullOrWhiteSpace(request.ClientId) ? null : request.ClientId.Trim();
        var (user, membership, tenant) = await CompleteMfaAsync(
            request.MfaToken, request.Code, requireTenantBound: true, ipAddress, userAgent, ct);

        // requireTenantBound already ensured membership + tenant are non-null and consistent
        var tokens = await IssueTokensAsync(
            user, membership, tenant!.Slug, request.DeviceName, request.DeviceFingerprint, ipAddress, userAgent, ct);

        await _securityEvents.AddAsync(SecurityEvent.Create(
            SecurityEventType.MfaChallengeSuccess,
            BuildClientMessage(clientTag, $"Tenant MFA verified for slug={tenant.Slug}."),
            userId: user.Id,
            tenantId: tenant.Id,
            ipAddress: ipAddress,
            userAgent: userAgent), ct);
        await _uow.SaveChangesAsync(ct);

        var me = await GetMeAsync(user.Id, tenant.Id, membership!.Id, ct);
        return new TenantLoginResponse(
            false,
            null,
            tokens,
            me,
            await BuildTenantBoundContextAsync(tenant, membership, ct));
    }

    public async Task<AuthTokensDto> RefreshAsync(string refreshToken, string? ipAddress, string? userAgent, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
            throw new AuthenticationFailedException("Invalid refresh token.");

        var hash = _tokenService.HashToken(refreshToken);
        var existing = await _refreshTokens.GetByHashAsync(hash, ct);
        if (existing is null)
            throw new AuthenticationFailedException("Invalid refresh token.");

        // Reuse detection: consumed or revoked token presented again
        if (existing.IsConsumed || existing.IsRevoked)
        {
            await _refreshTokens.RevokeFamilyAsync(existing.FamilyId, "refresh_token_reuse_detected", ct);
            var session = await _sessions.GetByIdAsync(existing.SessionId, ct);
            session?.Revoke("refresh_token_reuse_detected");
            if (session is not null) _sessions.Update(session);

            await _securityEvents.AddAsync(SecurityEvent.Create(
                SecurityEventType.RefreshTokenReuseDetected,
                "Refresh token reuse detected. Token family revoked.",
                severity: "Critical",
                userId: existing.UserId,
                tenantId: existing.TenantId,
                ipAddress: ipAddress,
                userAgent: userAgent), ct);
            await _uow.SaveChangesAsync(ct);
            throw new AuthenticationFailedException("Invalid refresh token.");
        }

        if (existing.IsExpired)
            throw new AuthenticationFailedException("Invalid refresh token.");

        var user = await _users.GetByIdAsync(existing.UserId, ct);
        if (user is null || !user.CanAuthenticate())
            throw new AuthenticationFailedException("Invalid refresh token.");

        var sessionEntity = await _sessions.GetByIdAsync(existing.SessionId, ct);
        if (sessionEntity is null || !sessionEntity.IsActive())
            throw new AuthenticationFailedException("Invalid refresh token.");

        TenantMembership? membership = null;
        if (existing.MembershipId.HasValue)
            membership = await _memberships.GetByIdAsync(existing.MembershipId.Value, ct);

        if (membership is not null && !membership.IsActive())
            throw new AuthenticationFailedException("Invalid refresh token.");

        // Prevent tenant mix-up on refresh: stored tid/mid on token family must stay consistent
        if (existing.TenantId.HasValue || existing.MembershipId.HasValue)
        {
            if (membership is null
                || !existing.TenantId.HasValue
                || !existing.MembershipId.HasValue
                || membership.Id != existing.MembershipId.Value
                || membership.TenantId != existing.TenantId.Value
                || membership.UserId != existing.UserId)
            {
                await _refreshTokens.RevokeFamilyAsync(existing.FamilyId, "tenant_context_mismatch", ct);
                await _uow.SaveChangesAsync(ct);
                throw new AuthenticationFailedException("Invalid refresh token.");
            }
        }

        string? tenantSlug = null;
        if (membership is not null)
        {
            var tenant = await _tenants.GetByIdAsync(membership.TenantId, ct);
            if (tenant is null || !tenant.IsOperational())
                throw new AuthenticationFailedException("Invalid refresh token.");
            tenantSlug = tenant.Slug;
        }

        // Rotate — preserve the same tenant/membership binding
        var boundTenantId = membership?.TenantId ?? existing.TenantId;
        var boundMembershipId = membership?.Id ?? existing.MembershipId;
        var newPlain = _tokenService.GenerateSecureToken();
        var newHash = _tokenService.HashToken(newPlain);
        var newToken = RefreshToken.Create(
            existing.UserId,
            existing.SessionId,
            newHash,
            existing.FamilyId,
            DateTime.UtcNow.AddDays(_jwtOptions.RefreshTokenDays),
            boundTenantId,
            boundMembershipId,
            ipAddress);

        existing.Consume(newToken.Id);
        _refreshTokens.Update(existing);
        await _refreshTokens.AddAsync(newToken, ct);

        sessionEntity.Touch();
        _sessions.Update(sessionEntity);

        var roles = membership is null
            ? Array.Empty<string>()
            : await _permissionService.GetRoleNamesAsync(membership.Id, ct);
        var permissions = membership is null
            ? Array.Empty<string>()
            : await _permissionService.GetEffectivePermissionsAsync(membership.Id, ct);

        var accessToken = _tokenService.CreateAccessToken(new AccessTokenClaims(
            user.Id,
            boundTenantId,
            boundMembershipId,
            sessionEntity.Id,
            user.Email,
            roles,
            permissions,
            TenantSlug: tenantSlug), out _, out var accessExpires);

        await _securityEvents.AddAsync(SecurityEvent.Create(
            SecurityEventType.TokenRefresh,
            "Access token refreshed.",
            userId: user.Id,
            tenantId: membership?.TenantId,
            sessionId: sessionEntity.Id,
            ipAddress: ipAddress,
            userAgent: userAgent), ct);
        await _uow.SaveChangesAsync(ct);

        return new AuthTokensDto(
            accessToken,
            newPlain,
            accessExpires,
            newToken.ExpiresAtUtc,
            "Bearer",
            sessionEntity.SessionId);
    }

    public async Task LogoutAsync(Guid userId, string? refreshToken, string? sessionId, bool allDevices, CancellationToken ct = default)
    {
        if (allDevices)
        {
            var sessions = await _sessions.GetActiveByUserIdAsync(userId, ct);
            foreach (var s in sessions)
            {
                s.Revoke("logout_all");
                _sessions.Update(s);
            }

            await _securityEvents.AddAsync(SecurityEvent.Create(
                SecurityEventType.LogoutAll,
                "User logged out from all devices.",
                userId: userId), ct);
        }
        else
        {
            UserSession? session = null;
            if (!string.IsNullOrEmpty(sessionId))
                session = await _sessions.GetBySessionIdAsync(sessionId, ct);

            if (session is null && !string.IsNullOrEmpty(refreshToken))
            {
                var hash = _tokenService.HashToken(refreshToken);
                var rt = await _refreshTokens.GetByHashAsync(hash, ct);
                if (rt is not null)
                    session = await _sessions.GetByIdAsync(rt.SessionId, ct);
            }

            if (session is not null && session.UserId == userId)
            {
                session.Revoke("logout");
                _sessions.Update(session);

                if (!string.IsNullOrEmpty(refreshToken))
                {
                    var hash = _tokenService.HashToken(refreshToken);
                    var rt = await _refreshTokens.GetByHashAsync(hash, ct);
                    if (rt is not null && rt.IsActive())
                    {
                        rt.Revoke("logout");
                        _refreshTokens.Update(rt);
                    }
                }
            }

            await _securityEvents.AddAsync(SecurityEvent.Create(
                SecurityEventType.Logout,
                "User logged out.",
                userId: userId,
                sessionId: session?.Id), ct);
        }

        await _uow.SaveChangesAsync(ct);
    }

    public async Task<UserMeDto> GetMeAsync(Guid userId, Guid? tenantId, Guid? membershipId, CancellationToken ct = default)
    {
        var user = await _users.GetWithDetailsAsync(userId, ct)
            ?? throw new AppException("not_found", "User not found.", 404);

        IReadOnlyCollection<string> roles = [];
        IReadOnlyCollection<string> permissions = [];
        Guid? mid = membershipId;

        if (mid is null && tenantId.HasValue)
        {
            var m = await _memberships.GetAsync(tenantId.Value, userId, ct);
            mid = m?.Id;
        }

        if (mid.HasValue)
        {
            roles = await _permissionService.GetRoleNamesAsync(mid.Value, ct);
            permissions = await _permissionService.GetEffectivePermissionsAsync(mid.Value, ct);
        }

        var mfa = await _userMfa.GetByUserIdAsync(userId, ct);

        return new UserMeDto(
            user.Id,
            user.Email,
            user.EmailConfirmed,
            user.Status.ToString(),
            user.Profile?.FirstName,
            user.Profile?.LastName,
            user.Profile?.DisplayName,
            tenantId,
            mid,
            roles.ToList(),
            permissions.ToList(),
            mfa?.IsEnabled == true);
    }

    public async Task<AuthTokensDto> SwitchTenantAsync(
        Guid userId,
        Guid sessionEntityId,
        string sessionId,
        SwitchTenantRequest request,
        string? ipAddress,
        CancellationToken ct = default)
    {
        var membership = await _memberships.GetAsync(request.TenantId, userId, ct)
            ?? throw new AppException("forbidden", "You are not a member of this tenant.", 403);

        membership.EnsureActive();

        var tenant = await _tenants.GetByIdAsync(request.TenantId, ct)
            ?? throw new AppException("tenant_unavailable", "Tenant is not available.", 403);

        if (!tenant.IsOperational())
            throw new AppException("tenant_unavailable", "Tenant is not available.", 403);

        var user = await _users.GetByIdAsync(userId, ct)
            ?? throw new AppException("not_found", "User not found.", 404);

        var session = await _sessions.GetByIdAsync(sessionEntityId, ct)
            ?? await _sessions.GetBySessionIdAsync(sessionId, ct)
            ?? throw new AuthenticationFailedException("Session not found.");

        if (session.UserId != userId || !session.IsActive())
            throw new AuthenticationFailedException("Session not found.");

        session.SwitchTenant(tenant.Id, membership.Id);
        _sessions.Update(session);

        // Rotate refresh token bound to new tenant context
        var plainRefresh = _tokenService.GenerateSecureToken();
        var refreshHash = _tokenService.HashToken(plainRefresh);
        var familyId = Guid.NewGuid();
        var refreshEntity = RefreshToken.Create(
            userId,
            session.Id,
            refreshHash,
            familyId,
            DateTime.UtcNow.AddDays(_jwtOptions.RefreshTokenDays),
            tenant.Id,
            membership.Id,
            ipAddress);
        await _refreshTokens.AddAsync(refreshEntity, ct);

        var roles = await _permissionService.GetRoleNamesAsync(membership.Id, ct);
        var permissions = await _permissionService.GetEffectivePermissionsAsync(membership.Id, ct);

        var accessToken = _tokenService.CreateAccessToken(new AccessTokenClaims(
            user.Id,
            tenant.Id,
            membership.Id,
            session.Id,
            user.Email,
            roles,
            permissions,
            TenantSlug: tenant.Slug), out _, out var accessExpires);

        await _securityEvents.AddAsync(SecurityEvent.Create(
            SecurityEventType.TenantSwitched,
            $"Switched to tenant {tenant.Slug}.",
            userId: userId,
            tenantId: tenant.Id,
            sessionId: session.Id,
            ipAddress: ipAddress), ct);

        await _auditLogs.AddAsync(AuditLog.Create(
            "tenant.switch",
            "Tenant",
            tenant.Id.ToString(),
            tenantId: tenant.Id,
            userId: userId,
            membershipId: membership.Id,
            ipAddress: ipAddress), ct);

        await _uow.SaveChangesAsync(ct);

        return new AuthTokensDto(
            accessToken,
            plainRefresh,
            accessExpires,
            refreshEntity.ExpiresAtUtc,
            "Bearer",
            session.SessionId);
    }

    public async Task ChangePasswordAsync(Guid userId, ChangePasswordRequest request, CancellationToken ct = default)
    {
        var user = await _users.GetWithDetailsAsync(userId, ct)
            ?? throw new AppException("not_found", "User not found.", 404);

        if (user.Credential is null)
            throw new AppException("invalid_state", "Credentials not found.", 400);

        if (!_passwordService.VerifyPassword(user.Credential.PasswordHash, request.CurrentPassword))
            throw new AuthenticationFailedException("Current password is incorrect.");

        if (!_passwordService.IsPasswordStrong(request.NewPassword, out var errors))
            throw new ValidationAppException(new Dictionary<string, string[]>
            {
                ["newPassword"] = errors.ToArray()
            });

        user.Credential.UpdatePassword(_passwordService.HashPassword(request.NewPassword));
        _credentials.Update(user.Credential);

        // Revoke all sessions after password change
        var sessions = await _sessions.GetActiveByUserIdAsync(userId, ct);
        foreach (var s in sessions)
        {
            s.Revoke("password_changed");
            _sessions.Update(s);
        }

        await _securityEvents.AddAsync(SecurityEvent.Create(
            SecurityEventType.PasswordChanged,
            "Password changed; all sessions revoked.",
            userId: userId), ct);

        await _uow.SaveChangesAsync(ct);
    }

    public async Task ForgotPasswordAsync(ForgotPasswordRequest request, string? ipAddress, CancellationToken ct = default)
    {
        // Always return success to prevent enumeration
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await _users.GetByEmailAsync(email, ct);

        if (user is not null && !user.IsDeleted)
        {
            await _passwordResetTokens.InvalidateAllForUserAsync(user.Id, ct);
            var plain = _tokenService.GenerateSecureToken(32);
            var hash = _tokenService.HashToken(plain);
            var token = PasswordResetToken.Create(
                user.Id,
                hash,
                DateTime.UtcNow.AddHours(_securityOptions.PasswordResetTokenHours),
                ipAddress);
            await _passwordResetTokens.AddAsync(token, ct);

            await _securityEvents.AddAsync(SecurityEvent.Create(
                SecurityEventType.PasswordResetRequested,
                "Password reset requested.",
                userId: user.Id,
                ipAddress: ipAddress), ct);

            await _uow.SaveChangesAsync(ct);

            // In production integrate real email template + frontend URL
            await _emailSender.SendAsync(
                user.Email,
                "Password reset",
                $"Your password reset token is: {plain} (expires in {_securityOptions.PasswordResetTokenHours} hour(s)).",
                ct);
        }
        else
        {
            // Constant-time-ish delay could be added; log only
            _logger.LogInformation("Password reset requested for unknown email domain hash");
        }
    }

    public async Task ResetPasswordAsync(ResetPasswordRequest request, string? ipAddress, CancellationToken ct = default)
    {
        var hash = _tokenService.HashToken(request.Token);
        var token = await _passwordResetTokens.GetActiveByHashAsync(hash, ct)
            ?? throw new AppException("invalid_token", "Invalid or expired reset token.", 400);

        if (!_passwordService.IsPasswordStrong(request.NewPassword, out var errors))
            throw new ValidationAppException(new Dictionary<string, string[]>
            {
                ["newPassword"] = errors.ToArray()
            });

        var user = await _users.GetWithDetailsAsync(token.UserId, ct)
            ?? throw new AppException("invalid_token", "Invalid or expired reset token.", 400);

        if (user.Credential is null)
            throw new AppException("invalid_state", "Credentials not found.", 400);

        user.Credential.UpdatePassword(_passwordService.HashPassword(request.NewPassword));
        _credentials.Update(user.Credential);
        token.MarkUsed();
        _passwordResetTokens.Update(token);

        var sessions = await _sessions.GetActiveByUserIdAsync(user.Id, ct);
        foreach (var s in sessions)
        {
            s.Revoke("password_reset");
            _sessions.Update(s);
        }

        await _securityEvents.AddAsync(SecurityEvent.Create(
            SecurityEventType.PasswordResetCompleted,
            "Password reset completed; sessions revoked.",
            userId: user.Id,
            ipAddress: ipAddress), ct);

        await _uow.SaveChangesAsync(ct);
    }

    public async Task<LoginResponse> RegisterAsync(RegisterRequest request, string? ipAddress, string? userAgent, CancellationToken ct = default)
    {
        if (!_passwordService.IsPasswordStrong(request.Password, out var errors))
            throw new ValidationAppException(new Dictionary<string, string[]>
            {
                ["password"] = errors.ToArray()
            });

        var existing = await _users.GetByEmailAsync(request.Email, ct);
        if (existing is not null)
            throw new AppException("conflict", "Unable to register with the provided email.", 409);

        var user = User.Create(request.Email);
        user.Activate();
        user.ConfirmEmail(); // simplify for bootstrap; production should verify email
        await _users.AddAsync(user, ct);

        var credential = UserCredential.Create(user.Id, _passwordService.HashPassword(request.Password));
        await _credentials.AddAsync(credential, ct);

        var profile = UserProfile.Create(user.Id, request.FirstName, request.LastName);
        await _profiles.AddAsync(profile, ct);

        TenantMembership? membership = null;
        if (!string.IsNullOrWhiteSpace(request.TenantName))
        {
            var slug = request.TenantName.Trim().ToLowerInvariant().Replace(' ', '-');
            var tenant = Tenant.Create(request.TenantName, slug, user.Id);
            await _tenants.AddAsync(tenant, ct);
            await _tenantSettings.AddAsync(TenantSettings.CreateDefault(tenant.Id), ct);

            membership = TenantMembership.Create(tenant.Id, user.Id, isDefault: true);
            await _memberships.AddAsync(membership, ct);

            var ownerRole = await _roles.GetByNameAsync("Tenant Owner", null, ct)
                ?? await _roles.GetByNameAsync("Tenant Owner", tenant.Id, ct);
            if (ownerRole is not null)
                await _memberRoles.AddAsync(MemberRole.Create(membership.Id, ownerRole.Id, user.Id), ct);
        }

        await _uow.SaveChangesAsync(ct);

        // Reload membership id after save
        if (membership is not null)
            membership = await _memberships.GetAsync(membership.TenantId, user.Id, ct);

        string? tenantSlug = null;
        if (membership is not null)
        {
            var t = await _tenants.GetByIdAsync(membership.TenantId, ct);
            tenantSlug = t?.Slug;
        }

        var tokens = await IssueTokensAsync(user, membership, tenantSlug, null, null, ipAddress, userAgent, ct);
        await _uow.SaveChangesAsync(ct);

        var me = await GetMeAsync(user.Id, membership?.TenantId, membership?.Id, ct);
        var memberships = (await _memberships.GetByUserIdAsync(user.Id, ct)).Where(m => m.IsActive()).ToList();
        return new LoginResponse(false, null, tokens, me, await MapTenantsAsync(memberships, ct), membership?.TenantId);
    }

    public async Task<IReadOnlyList<TenantSummaryDto>> GetUserTenantsAsync(Guid userId, CancellationToken ct = default)
    {
        var memberships = (await _memberships.GetByUserIdAsync(userId, ct)).Where(m => m.IsActive()).ToList();
        return await MapTenantsAsync(memberships, ct);
    }

    private async Task<User> AuthenticateCredentialsAsync(
        string email,
        string password,
        Guid? requestedTenantId,
        string? ipAddress,
        string? userAgent,
        CancellationToken ct)
    {
        var user = await _users.GetWithCredentialByEmailAsync(email, ct);

        if (user is null || user.Credential is null || user.IsDeleted)
        {
            await RecordFailedLoginAsync(email, null, requestedTenantId, "user_not_found", ipAddress, userAgent, ct);
            throw new AuthenticationFailedException(GenericAuthFailure);
        }

        if (!user.CanAuthenticate())
        {
            await RecordFailedLoginAsync(email, user.Id, requestedTenantId, "account_not_allowed", ipAddress, userAgent, ct);
            throw new AuthenticationFailedException(GenericAuthFailure);
        }

        if (!_passwordService.VerifyPassword(user.Credential.PasswordHash, password))
        {
            user.RecordFailedLogin(
                _securityOptions.MaxFailedLoginAttempts,
                TimeSpan.FromMinutes(_securityOptions.LockoutDurationMinutes));
            _users.Update(user);
            await RecordFailedLoginAsync(email, user.Id, requestedTenantId, "invalid_password", ipAddress, userAgent, ct);
            await _uow.SaveChangesAsync(ct);
            throw new AuthenticationFailedException(GenericAuthFailure);
        }

        if (user.Credential.IsPasswordExpired() || user.Credential.MustChangePassword)
            throw new AppException("password_change_required", "Password change is required before login.", 403);

        return user;
    }

    /// <summary>
    /// Resolves tenant by id XOR slug, then loads membership for (tenantId, userId) only.
    /// Never falls back to another tenant — critical for multi-tenant service callers.
    /// </summary>
    private async Task<(Tenant Tenant, TenantMembership Membership)> ResolveRequiredTenantMembershipAsync(
        Guid userId,
        string email,
        Guid? tenantId,
        string? tenantSlug,
        string? ipAddress,
        string? userAgent,
        CancellationToken ct)
    {
        Tenant? tenant;
        if (tenantId.HasValue)
        {
            tenant = await _tenants.GetByIdAsync(tenantId.Value, ct);
        }
        else
        {
            var slug = tenantSlug!.Trim().ToLowerInvariant();
            tenant = await _tenants.GetBySlugAsync(slug, ct);
        }

        if (tenant is null || tenant.IsDeleted)
        {
            await RecordFailedLoginAsync(email, userId, tenantId, "tenant_not_found", ipAddress, userAgent, ct);
            await _uow.SaveChangesAsync(ct);
            // Same generic message as bad password to reduce tenant enumeration when possible
            throw new AuthenticationFailedException(GenericAuthFailure);
        }

        if (!tenant.IsOperational())
            throw new AppException("tenant_unavailable", "Tenant is not available.", 403);

        // Composite key lookup — never pick membership by user alone
        var membership = await _memberships.GetAsync(tenant.Id, userId, ct);
        if (membership is null || !membership.IsActive())
        {
            await RecordFailedLoginAsync(email, userId, tenant.Id, "invalid_tenant_membership", ipAddress, userAgent, ct);
            await _uow.SaveChangesAsync(ct);
            throw new AuthenticationFailedException(GenericAuthFailure);
        }

        if (membership.TenantId != tenant.Id || membership.UserId != userId)
        {
            // Defense in depth if repository ever misbehaves
            await RecordFailedLoginAsync(email, userId, tenant.Id, "tenant_membership_integrity", ipAddress, userAgent, ct);
            await _uow.SaveChangesAsync(ct);
            throw new AuthenticationFailedException(GenericAuthFailure);
        }

        return (tenant, membership);
    }

    private static void EnsureMembershipTenantIntegrity(TenantMembership? membership, Tenant? tenant)
    {
        if (membership is null)
            return;
        if (tenant is null || membership.TenantId != tenant.Id)
            throw new AppException("tenant_context_mismatch", "Tenant membership context is invalid.", 403);
    }

    private async Task<(User User, TenantMembership? Membership, Tenant? Tenant)> CompleteMfaAsync(
        string mfaToken,
        string code,
        bool requireTenantBound,
        string? ipAddress,
        string? userAgent,
        CancellationToken ct)
    {
        if (!_tokenService.TryValidateMfaChallengeToken(mfaToken, out var userId, out var tenantId, out var membershipId))
            throw new AuthenticationFailedException("Invalid or expired MFA challenge.");

        if (requireTenantBound && (!tenantId.HasValue || !membershipId.HasValue))
            throw new AuthenticationFailedException("Invalid or expired MFA challenge.");

        var user = await _users.GetWithDetailsAsync(userId, ct)
            ?? throw new AuthenticationFailedException("Invalid or expired MFA challenge.");

        var mfa = await _userMfa.GetByUserIdAsync(userId, ct);
        if (mfa is null || !mfa.IsEnabled || string.IsNullOrEmpty(mfa.SecretEncrypted))
            throw new AppException("mfa_not_configured", "MFA is not configured.", 400);

        var secret = _mfaService.DecryptSecret(mfa.SecretEncrypted);
        var valid = _mfaService.VerifyTotp(secret, code);

        if (!valid)
        {
            await _securityEvents.AddAsync(SecurityEvent.Create(
                SecurityEventType.MfaChallengeFailure,
                "Invalid MFA code.",
                severity: "Warning",
                userId: userId,
                tenantId: tenantId,
                ipAddress: ipAddress,
                userAgent: userAgent), ct);
            await _uow.SaveChangesAsync(ct);
            throw new AuthenticationFailedException("Invalid MFA code.");
        }

        mfa.RecordVerification();
        _userMfa.Update(mfa);

        TenantMembership? membership = null;
        Tenant? tenant = null;

        if (membershipId.HasValue)
        {
            membership = await _memberships.GetByIdAsync(membershipId.Value, ct);
            if (membership is null
                || membership.UserId != userId
                || (tenantId.HasValue && membership.TenantId != tenantId.Value))
            {
                throw new AuthenticationFailedException("Invalid or expired MFA challenge.");
            }
        }
        else if (tenantId.HasValue)
        {
            membership = await _memberships.GetAsync(tenantId.Value, userId, ct);
        }

        if (membership is not null)
        {
            if (!membership.IsActive())
                throw new AppException("membership_inactive", "Membership is not active.", 403);

            tenant = await _tenants.GetByIdAsync(membership.TenantId, ct);
            if (tenant is null || !tenant.IsOperational())
                throw new AppException("tenant_unavailable", "Tenant is not available.", 403);

            EnsureMembershipTenantIntegrity(membership, tenant);
        }
        else if (requireTenantBound)
        {
            throw new AuthenticationFailedException("Invalid or expired MFA challenge.");
        }

        user.RecordSuccessfulLogin();
        _users.Update(user);
        return (user, membership, tenant);
    }

    private async Task<TenantBoundContextDto> BuildTenantBoundContextAsync(
        Tenant tenant,
        TenantMembership membership,
        CancellationToken ct)
    {
        var roles = await _permissionService.GetRoleNamesAsync(membership.Id, ct);
        var permissions = await _permissionService.GetEffectivePermissionsAsync(membership.Id, ct);
        return new TenantBoundContextDto(
            tenant.Id,
            tenant.Slug,
            tenant.Name,
            membership.Id,
            roles.ToList(),
            permissions.ToList());
    }

    private static string BuildClientMessage(string? clientId, string message) =>
        clientId is null ? message : $"[{clientId}] {message}";

    private async Task<AuthTokensDto> IssueTokensAsync(
        User user,
        TenantMembership? membership,
        string? tenantSlug,
        string? deviceName,
        string? deviceFingerprint,
        string? ipAddress,
        string? userAgent,
        CancellationToken ct)
    {
        // Always pair tid + mid (or neither) on session / refresh / access token
        Guid? tenantId = membership?.TenantId;
        Guid? membershipId = membership?.Id;
        if (tenantId.HasValue != membershipId.HasValue)
            throw new InvalidOperationException("Cannot issue tokens with partial tenant context.");

        var sessionKey = _tokenService.GenerateSecureToken(32);
        var session = UserSession.Create(
            user.Id,
            sessionKey,
            DateTime.UtcNow.AddDays(_securityOptions.SessionDays),
            tenantId,
            membershipId,
            deviceName,
            deviceFingerprint,
            ipAddress,
            userAgent);
        await _sessions.AddAsync(session, ct);
        await _uow.SaveChangesAsync(ct); // need session.Id

        var plainRefresh = _tokenService.GenerateSecureToken();
        var refreshHash = _tokenService.HashToken(plainRefresh);
        var refresh = RefreshToken.Create(
            user.Id,
            session.Id,
            refreshHash,
            Guid.NewGuid(),
            DateTime.UtcNow.AddDays(_jwtOptions.RefreshTokenDays),
            tenantId,
            membershipId,
            ipAddress);
        await _refreshTokens.AddAsync(refresh, ct);

        IReadOnlyCollection<string> roles = [];
        IReadOnlyCollection<string> permissions = [];
        if (membership is not null)
        {
            roles = await _permissionService.GetRoleNamesAsync(membership.Id, ct);
            permissions = await _permissionService.GetEffectivePermissionsAsync(membership.Id, ct);
        }

        var accessToken = _tokenService.CreateAccessToken(new AccessTokenClaims(
            user.Id,
            tenantId,
            membershipId,
            session.Id,
            user.Email,
            roles,
            permissions,
            TenantSlug: tenantId.HasValue ? tenantSlug : null), out _, out var accessExpires);

        return new AuthTokensDto(
            accessToken,
            plainRefresh,
            accessExpires,
            refresh.ExpiresAtUtc,
            "Bearer",
            session.SessionId);
    }

    private async Task RecordFailedLoginAsync(
        string email,
        Guid? userId,
        Guid? tenantId,
        string reason,
        string? ip,
        string? ua,
        CancellationToken ct)
    {
        await _loginAttempts.AddAsync(LoginAttempt.Failure(email, reason, userId, tenantId, ip, ua), ct);
        await _securityEvents.AddAsync(SecurityEvent.Create(
            SecurityEventType.LoginFailure,
            $"Login failed: {reason}",
            severity: "Warning",
            userId: userId,
            tenantId: tenantId,
            ipAddress: ip,
            userAgent: ua), ct);
    }

    private async Task<IReadOnlyList<TenantSummaryDto>> MapTenantsAsync(
        IReadOnlyList<TenantMembership> memberships,
        CancellationToken ct)
    {
        var result = new List<TenantSummaryDto>();
        foreach (var m in memberships)
        {
            var tenant = m.Tenant ?? await _tenants.GetByIdAsync(m.TenantId, ct);
            if (tenant is null || tenant.IsDeleted) continue;

            var roles = await _permissionService.GetRoleNamesAsync(m.Id, ct);
            result.Add(new TenantSummaryDto(
                tenant.Id,
                tenant.Name,
                tenant.Slug,
                m.Id,
                m.Status.ToString(),
                m.IsDefault,
                roles.ToList()));
        }

        return result;
    }
}
