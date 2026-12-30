using Authentication.Application.Common.Models;
using Authentication.Application.DTOs;

namespace Authentication.Application.Features.AccessControl;

public interface IAccessControlService
{
    Task<IReadOnlyList<DataScopeDto>> ListScopesAsync(Guid membershipId, CancellationToken ct = default);
    Task<DataScopeDto> AssignScopeAsync(AssignDataScopeRequest request, Guid actorUserId, CancellationToken ct = default);
    Task RevokeScopeAsync(Guid scopeId, Guid actorUserId, CancellationToken ct = default);

    Task<IReadOnlyList<UserGroupDto>> ListGroupsAsync(Guid tenantId, CancellationToken ct = default);
    Task<UserGroupDto> CreateGroupAsync(CreateUserGroupRequest request, Guid actorUserId, CancellationToken ct = default);
    Task<UserGroupDto> UpdateGroupAsync(Guid id, UpdateUserGroupRequest request, Guid actorUserId, CancellationToken ct = default);
    Task DeleteGroupAsync(Guid id, Guid actorUserId, CancellationToken ct = default);
    Task AddGroupMemberAsync(Guid groupId, Guid membershipId, Guid actorUserId, CancellationToken ct = default);
    Task RemoveGroupMemberAsync(Guid groupId, Guid membershipId, Guid actorUserId, CancellationToken ct = default);

    Task<IReadOnlyList<PermissionOverrideDto>> ListOverridesAsync(Guid membershipId, CancellationToken ct = default);
    Task<PermissionOverrideDto> CreateOverrideAsync(CreatePermissionOverrideRequest request, Guid actorUserId, CancellationToken ct = default);
    Task RevokeOverrideAsync(Guid overrideId, Guid actorUserId, CancellationToken ct = default);

    Task<IReadOnlyList<OrganizationDto>> ListOrganizationsAsync(Guid tenantId, CancellationToken ct = default);
    Task<OrganizationDto> CreateOrganizationAsync(CreateOrganizationRequest request, Guid actorUserId, CancellationToken ct = default);

    Task<PagedResult<AuditLogDto>> ListAuditLogsAsync(
        int page,
        int pageSize,
        Guid? tenantId = null,
        string? action = null,
        CancellationToken ct = default);

    Task<EffectiveAccessDto> GetEffectiveAccessAsync(Guid membershipId, CancellationToken ct = default);
}
