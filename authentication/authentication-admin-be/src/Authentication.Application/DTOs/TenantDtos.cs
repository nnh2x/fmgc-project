namespace Authentication.Application.DTOs;

public sealed record CreateTenantRequest(string Name, string Slug);

public sealed record UpdateTenantRequest(string Name, string? Status = null);

public sealed record TenantDto(
    Guid Id,
    string Name,
    string Slug,
    string Status,
    DateTime CreatedAtUtc);

public sealed record MemberDto(
    Guid MembershipId,
    Guid UserId,
    string Email,
    string? DisplayName,
    string Status,
    bool IsDefault,
    IReadOnlyList<string> Roles,
    DateTime? JoinedAtUtc);

public sealed record InviteMemberRequest(
    string Email,
    Guid? RoleId = null);

public sealed record AcceptInvitationRequest(
    string Token,
    string? Password = null,
    string? FirstName = null,
    string? LastName = null);

public sealed record InvitationDto(
    Guid Id,
    string Email,
    string Status,
    DateTime ExpiresAtUtc,
    Guid? RoleId,
    DateTime CreatedAtUtc);
