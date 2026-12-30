namespace Authentication.Application.DTOs;

public sealed record DataScopeDto(
    Guid Id,
    Guid MembershipId,
    string ScopeType,
    Guid? ScopeValueId,
    string? ScopeValueCode,
    string? Label,
    DateTime? EffectiveFromUtc,
    DateTime? EffectiveToUtc,
    bool IsActive,
    bool IsCurrentlyEffective);

public sealed record AssignDataScopeRequest(
    Guid MembershipId,
    string ScopeType,
    Guid? ScopeValueId = null,
    string? ScopeValueCode = null,
    string? Label = null,
    DateTime? EffectiveFromUtc = null,
    DateTime? EffectiveToUtc = null);

public sealed record UserGroupDto(
    Guid Id,
    Guid TenantId,
    string Name,
    string? Description,
    bool IsActive,
    int MemberCount);

public sealed record CreateUserGroupRequest(Guid TenantId, string Name, string? Description = null);

public sealed record UpdateUserGroupRequest(string Name, string? Description = null);

public sealed record AddGroupMemberRequest(Guid MembershipId);

public sealed record PermissionOverrideDto(
    Guid Id,
    Guid MembershipId,
    string PermissionCode,
    string Effect,
    string? Reason,
    DateTime? EffectiveFromUtc,
    DateTime? EffectiveToUtc,
    bool IsActive,
    bool IsCurrentlyEffective);

public sealed record CreatePermissionOverrideRequest(
    Guid MembershipId,
    string PermissionCode,
    string Effect,
    string? Reason = null,
    DateTime? EffectiveFromUtc = null,
    DateTime? EffectiveToUtc = null);

public sealed record OrganizationDto(
    Guid Id,
    Guid TenantId,
    Guid? ParentId,
    string Name,
    string Code,
    bool IsActive);

public sealed record CreateOrganizationRequest(
    Guid TenantId,
    string Name,
    string Code,
    Guid? ParentId = null);

public sealed record AuditLogDto(
    Guid Id,
    string Action,
    string EntityType,
    string? EntityId,
    Guid? TenantId,
    Guid? UserId,
    DateTime OccurredAtUtc,
    string? IpAddress,
    string? NewValuesJson);

public sealed record EffectiveAccessDto(
    Guid MembershipId,
    IReadOnlyList<string> Roles,
    IReadOnlyList<string> Permissions,
    IReadOnlyList<DataScopeDto> Scopes);
