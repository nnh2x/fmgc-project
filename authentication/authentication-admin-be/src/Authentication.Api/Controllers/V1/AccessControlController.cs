using Authentication.Api.Authorization;
using Authentication.Api.Extensions;
using Authentication.Application.Common.Models;
using Authentication.Application.DTOs;
using Authentication.Application.Features.AccessControl;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Authentication.Api.Controllers.V1;

[ApiController]
[Authorize]
[Route("api/v1")]
public sealed class AccessControlController(IAccessControlService access) : ControllerBase
{
    // ── Data scopes ────────────────────────────────────────────────
    [HttpGet("memberships/{membershipId:guid}/scopes")]
    [RequirePermission("AUTHENTICATION.SCOPE.VIEW", "AUTHENTICATION.ADMIN.FULL")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<DataScopeDto>>>> ListScopes(Guid membershipId, CancellationToken ct)
    {
        var items = await access.ListScopesAsync(membershipId, ct);
        return Ok(ApiResponse<IReadOnlyList<DataScopeDto>>.Ok(items, traceId: HttpContext.TraceIdentifier));
    }

    [HttpPost("scopes")]
    [RequirePermission("AUTHENTICATION.SCOPE.ASSIGN", "AUTHENTICATION.ADMIN.FULL")]
    public async Task<ActionResult<ApiResponse<DataScopeDto>>> AssignScope([FromBody] AssignDataScopeRequest request, CancellationToken ct)
    {
        var item = await access.AssignScopeAsync(request, User.GetRequiredUserId(), ct);
        return Ok(ApiResponse<DataScopeDto>.Ok(item, message: "Scope assigned", traceId: HttpContext.TraceIdentifier));
    }

    [HttpDelete("scopes/{scopeId:guid}")]
    [RequirePermission("AUTHENTICATION.SCOPE.REVOKE", "AUTHENTICATION.ADMIN.FULL")]
    public async Task<ActionResult<ApiResponse<object>>> RevokeScope(Guid scopeId, CancellationToken ct)
    {
        await access.RevokeScopeAsync(scopeId, User.GetRequiredUserId(), ct);
        return Ok(ApiResponse<object>.Ok(new { }, "Scope revoked", HttpContext.TraceIdentifier));
    }

    // ── Groups ─────────────────────────────────────────────────────
    [HttpGet("tenants/{tenantId:guid}/groups")]
    [RequirePermission("AUTHENTICATION.GROUP.VIEW", "AUTHENTICATION.ADMIN.FULL")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<UserGroupDto>>>> ListGroups(Guid tenantId, CancellationToken ct)
    {
        var items = await access.ListGroupsAsync(tenantId, ct);
        return Ok(ApiResponse<IReadOnlyList<UserGroupDto>>.Ok(items, traceId: HttpContext.TraceIdentifier));
    }

    [HttpPost("groups")]
    [RequirePermission("AUTHENTICATION.GROUP.CREATE", "AUTHENTICATION.ADMIN.FULL")]
    public async Task<ActionResult<ApiResponse<UserGroupDto>>> CreateGroup([FromBody] CreateUserGroupRequest request, CancellationToken ct)
    {
        var item = await access.CreateGroupAsync(request, User.GetRequiredUserId(), ct);
        return Ok(ApiResponse<UserGroupDto>.Ok(item, message: "Group created", traceId: HttpContext.TraceIdentifier));
    }

    [HttpPut("groups/{id:guid}")]
    [RequirePermission("AUTHENTICATION.GROUP.UPDATE", "AUTHENTICATION.ADMIN.FULL")]
    public async Task<ActionResult<ApiResponse<UserGroupDto>>> UpdateGroup(Guid id, [FromBody] UpdateUserGroupRequest request, CancellationToken ct)
    {
        var item = await access.UpdateGroupAsync(id, request, User.GetRequiredUserId(), ct);
        return Ok(ApiResponse<UserGroupDto>.Ok(item, traceId: HttpContext.TraceIdentifier));
    }

    [HttpDelete("groups/{id:guid}")]
    [RequirePermission("AUTHENTICATION.GROUP.DELETE", "AUTHENTICATION.ADMIN.FULL")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteGroup(Guid id, CancellationToken ct)
    {
        await access.DeleteGroupAsync(id, User.GetRequiredUserId(), ct);
        return Ok(ApiResponse<object>.Ok(new { }, "Group deleted", HttpContext.TraceIdentifier));
    }

    [HttpPost("groups/{id:guid}/members")]
    [RequirePermission("AUTHENTICATION.GROUP.ASSIGN_MEMBER", "AUTHENTICATION.ADMIN.FULL")]
    public async Task<ActionResult<ApiResponse<object>>> AddMember(Guid id, [FromBody] AddGroupMemberRequest request, CancellationToken ct)
    {
        await access.AddGroupMemberAsync(id, request.MembershipId, User.GetRequiredUserId(), ct);
        return Ok(ApiResponse<object>.Ok(new { }, "Member added", HttpContext.TraceIdentifier));
    }

    [HttpDelete("groups/{id:guid}/members/{membershipId:guid}")]
    [RequirePermission("AUTHENTICATION.GROUP.ASSIGN_MEMBER", "AUTHENTICATION.ADMIN.FULL")]
    public async Task<ActionResult<ApiResponse<object>>> RemoveMember(Guid id, Guid membershipId, CancellationToken ct)
    {
        await access.RemoveGroupMemberAsync(id, membershipId, User.GetRequiredUserId(), ct);
        return Ok(ApiResponse<object>.Ok(new { }, "Member removed", HttpContext.TraceIdentifier));
    }

    // ── Permission overrides ───────────────────────────────────────
    [HttpGet("memberships/{membershipId:guid}/overrides")]
    [RequirePermission("AUTHENTICATION.USER.VIEW", "AUTHENTICATION.ADMIN.FULL")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<PermissionOverrideDto>>>> ListOverrides(Guid membershipId, CancellationToken ct)
    {
        var items = await access.ListOverridesAsync(membershipId, ct);
        return Ok(ApiResponse<IReadOnlyList<PermissionOverrideDto>>.Ok(items, traceId: HttpContext.TraceIdentifier));
    }

    [HttpPost("overrides")]
    [RequirePermission("AUTHENTICATION.USER.ASSIGN_ROLE", "AUTHENTICATION.ADMIN.FULL")]
    public async Task<ActionResult<ApiResponse<PermissionOverrideDto>>> CreateOverride(
        [FromBody] CreatePermissionOverrideRequest request, CancellationToken ct)
    {
        var item = await access.CreateOverrideAsync(request, User.GetRequiredUserId(), ct);
        return Ok(ApiResponse<PermissionOverrideDto>.Ok(item, message: "Override created", traceId: HttpContext.TraceIdentifier));
    }

    [HttpDelete("overrides/{id:guid}")]
    [RequirePermission("AUTHENTICATION.USER.ASSIGN_ROLE", "AUTHENTICATION.ADMIN.FULL")]
    public async Task<ActionResult<ApiResponse<object>>> RevokeOverride(Guid id, CancellationToken ct)
    {
        await access.RevokeOverrideAsync(id, User.GetRequiredUserId(), ct);
        return Ok(ApiResponse<object>.Ok(new { }, "Override revoked", HttpContext.TraceIdentifier));
    }

    // ── Organizations ──────────────────────────────────────────────
    [HttpGet("tenants/{tenantId:guid}/organizations")]
    [RequirePermission("AUTHENTICATION.ORG.VIEW", "AUTHENTICATION.ADMIN.FULL")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<OrganizationDto>>>> ListOrgs(Guid tenantId, CancellationToken ct)
    {
        var items = await access.ListOrganizationsAsync(tenantId, ct);
        return Ok(ApiResponse<IReadOnlyList<OrganizationDto>>.Ok(items, traceId: HttpContext.TraceIdentifier));
    }

    [HttpPost("organizations")]
    [RequirePermission("AUTHENTICATION.ORG.CREATE", "AUTHENTICATION.ADMIN.FULL")]
    public async Task<ActionResult<ApiResponse<OrganizationDto>>> CreateOrg([FromBody] CreateOrganizationRequest request, CancellationToken ct)
    {
        var item = await access.CreateOrganizationAsync(request, User.GetRequiredUserId(), ct);
        return Ok(ApiResponse<OrganizationDto>.Ok(item, message: "Organization created", traceId: HttpContext.TraceIdentifier));
    }

    // ── Audit ──────────────────────────────────────────────────────
    [HttpGet("audit-logs")]
    [RequirePermission("AUTHENTICATION.AUDIT.VIEW", "AUDIT.LOG.READ", "AUTHENTICATION.ADMIN.FULL")]
    public async Task<ActionResult<ApiResponse<PagedResult<AuditLogDto>>>> AuditLogs(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] Guid? tenantId = null,
        [FromQuery] string? action = null,
        CancellationToken ct = default)
    {
        tenantId ??= User.TryGetGuidClaim("tid");
        var result = await access.ListAuditLogsAsync(page, pageSize, tenantId, action, ct);
        return Ok(ApiResponse<PagedResult<AuditLogDto>>.Ok(result, traceId: HttpContext.TraceIdentifier));
    }

    // ── Effective access ───────────────────────────────────────────
    [HttpGet("memberships/{membershipId:guid}/effective-access")]
    [RequirePermission("AUTHENTICATION.USER.VIEW", "AUTHENTICATION.ADMIN.FULL")]
    public async Task<ActionResult<ApiResponse<EffectiveAccessDto>>> EffectiveAccess(Guid membershipId, CancellationToken ct)
    {
        var item = await access.GetEffectiveAccessAsync(membershipId, ct);
        return Ok(ApiResponse<EffectiveAccessDto>.Ok(item, traceId: HttpContext.TraceIdentifier));
    }
}
