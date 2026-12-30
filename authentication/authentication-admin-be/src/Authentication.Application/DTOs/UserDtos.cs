namespace Authentication.Application.DTOs;

public sealed record UserRoleDto(Guid Id, string Name, bool IsSystem);

public sealed record UserListItemDto(
    Guid Id,
    string Email,
    string Status,
    bool EmailConfirmed,
    string? FirstName,
    string? LastName,
    string? DisplayName,
    string? PhoneNumber,
    string AccountType,
    bool MustChangePassword,
    DateTime? LastLoginAtUtc,
    DateTime CreatedAtUtc,
    int MembershipCount,
    IReadOnlyList<UserRoleDto> Roles,
    Guid? MembershipId = null);

public sealed record UserAccessDto(
    Guid UserId,
    string Email,
    Guid? MembershipId,
    Guid? TenantId,
    IReadOnlyList<UserRoleDto> Roles,
    IReadOnlyList<string> Permissions,
    IReadOnlyList<UserScopeItemDto>? Scopes = null);

public sealed record UserScopeItemDto(
    Guid Id,
    string ScopeType,
    string? ScopeValue,
    Guid? OrganizationId,
    DateTime? ExpiresAtUtc);

public sealed record CreateUserRequest(
    string Email,
    string? Password = null,
    string? FirstName = null,
    string? LastName = null,
    string? PhoneNumber = null,
    string? AccountType = null,
    Guid? TenantId = null,
    Guid? RoleId = null,
    IReadOnlyList<Guid>? RoleIds = null,
    bool SendInvitation = false,
    bool ForcePasswordChange = true,
    IReadOnlyList<CreateUserScopeItem>? Scopes = null);

public sealed record CreateUserScopeItem(
    string ScopeType,
    string? ScopeValue = null,
    Guid? OrganizationId = null,
    DateTime? ExpiresAtUtc = null);

public sealed record InviteUserRequest(
    string Email,
    string? FirstName = null,
    string? LastName = null,
    string? PhoneNumber = null,
    string? AccountType = null,
    Guid TenantId = default,
    IReadOnlyList<Guid>? RoleIds = null,
    IReadOnlyList<CreateUserScopeItem>? Scopes = null);

public sealed record UpdateUserStatusRequest(string Status);

public sealed record UpdateUserRequest(
    string? FirstName = null,
    string? LastName = null,
    string? DisplayName = null,
    string? PhoneNumber = null,
    string? Status = null,
    string? NewPassword = null,
    string? AccountType = null,
    bool? ForcePasswordChange = null);

/// <summary>Replace all roles of a user within a tenant membership.</summary>
public sealed record SetUserRolesRequest(
    Guid TenantId,
    IReadOnlyList<Guid> RoleIds);

public sealed record AdminResetPasswordRequest(string? NewPassword = null, bool ForceChange = true);

public sealed record MeAccessContextDto(
    Guid UserId,
    string Email,
    Guid? TenantId,
    Guid? MembershipId,
    string? AccountType,
    IReadOnlyList<string> Roles,
    IReadOnlyList<string> Permissions,
    IReadOnlyList<UserScopeItemDto> Scopes,
    bool IsSuperAdmin);
