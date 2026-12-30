namespace Authentication.Application.DTOs;

public sealed record CreateRoleRequest(
    string Name,
    string? Description = null,
    Guid? TenantId = null);

public sealed record UpdateRoleRequest(
    string Name,
    string? Description = null);

public sealed record CloneRoleRequest(
    string? Name = null,
    Guid? TenantId = null);

public sealed record RoleDto(
    Guid Id,
    string Name,
    string? Description,
    string Scope,
    Guid? TenantId,
    bool IsSystem,
    bool IsDefault,
    bool IsActive,
    IReadOnlyList<string> Permissions);

public sealed record PermissionDto(
    Guid Id,
    string Code,
    string Name,
    string? Description,
    string Module,
    string Resource,
    string Action,
    bool IsSystem,
    bool IsActive);

public sealed record AssignPermissionsRequest(IReadOnlyList<string> PermissionCodes);

public sealed record AssignRoleRequest(Guid RoleId);

public sealed record SessionDto(
    Guid Id,
    string SessionId,
    Guid? TenantId,
    string? DeviceName,
    string? IpAddress,
    DateTime LastActivityAtUtc,
    DateTime ExpiresAtUtc,
    bool IsCurrent);
