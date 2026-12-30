using FluentValidation;
using Authentication.Api.Authorization;
using Authentication.Api.Extensions;
using Authentication.Application.Common.Models;
using Authentication.Application.DTOs;
using Authentication.Application.Features.Roles;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Authentication.Api.Controllers.V1;

[ApiController]
[Authorize]
[Route("api/v1")]
public sealed class RolesController(
    IRoleService roleService,
    IValidator<CreateRoleRequest> createValidator) : ControllerBase
{
    [HttpGet("roles")]
    [RequirePermission("ROLE.CATALOG.READ", "AUTHENTICATION.ROLE.VIEW", "AUTHENTICATION.ADMIN.FULL")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<RoleDto>>>> List([FromQuery] Guid? tenantId, CancellationToken ct)
    {
        tenantId ??= User.TryGetGuidClaim("tid");
        var roles = await roleService.ListAsync(tenantId, ct);
        return Ok(ApiResponse<IReadOnlyList<RoleDto>>.Ok(roles, traceId: HttpContext.TraceIdentifier));
    }

    [HttpGet("roles/{id:guid}")]
    [RequirePermission("ROLE.CATALOG.READ")]
    public async Task<ActionResult<ApiResponse<RoleDto>>> Get(Guid id, CancellationToken ct)
    {
        var role = await roleService.GetAsync(id, ct);
        return Ok(ApiResponse<RoleDto>.Ok(role, traceId: HttpContext.TraceIdentifier));
    }

    [HttpPost("roles")]
    [RequirePermission("ROLE.CATALOG.CREATE")]
    public async Task<ActionResult<ApiResponse<RoleDto>>> Create([FromBody] CreateRoleRequest request, CancellationToken ct)
    {
        await createValidator.ValidateAndThrowAsync(request, ct);
        var tenantId = request.TenantId ?? User.TryGetGuidClaim("tid");
        var created = await roleService.CreateAsync(
            request with { TenantId = tenantId },
            User.GetRequiredUserId(),
            ct);
        return Ok(ApiResponse<RoleDto>.Ok(created, traceId: HttpContext.TraceIdentifier));
    }

    [HttpPut("roles/{id:guid}")]
    [RequirePermission("ROLE.CATALOG.UPDATE")]
    public async Task<ActionResult<ApiResponse<RoleDto>>> Update(Guid id, [FromBody] UpdateRoleRequest request, CancellationToken ct)
    {
        var updated = await roleService.UpdateAsync(id, request, User.GetRequiredUserId(), ct);
        return Ok(ApiResponse<RoleDto>.Ok(updated, traceId: HttpContext.TraceIdentifier));
    }

    [HttpDelete("roles/{id:guid}")]
    [RequirePermission("ROLE.CATALOG.DELETE")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(Guid id, CancellationToken ct)
    {
        await roleService.DeleteAsync(id, User.GetRequiredUserId(), ct);
        return Ok(ApiResponse<object>.Ok(new { }, "Role deleted.", HttpContext.TraceIdentifier));
    }

    [HttpPost("roles/{id:guid}/permissions")]
    [RequirePermission("ROLE.PERMISSION.ASSIGN")]
    public async Task<ActionResult<ApiResponse<object>>> AssignPermissions(Guid id, [FromBody] AssignPermissionsRequest request, CancellationToken ct)
    {
        await roleService.AssignPermissionsAsync(id, request, User.GetRequiredUserId(), ct);
        return Ok(ApiResponse<object>.Ok(new { }, "Permissions assigned.", HttpContext.TraceIdentifier));
    }

    [HttpPost("roles/{id:guid}/clone")]
    [RequirePermission("ROLE.CATALOG.CREATE", "AUTHENTICATION.ROLE.CLONE", "AUTHENTICATION.ROLE.CREATE")]
    public async Task<ActionResult<ApiResponse<RoleDto>>> Clone(Guid id, [FromBody] CloneRoleRequest request, CancellationToken ct)
    {
        var cloned = await roleService.CloneAsync(id, request, User.GetRequiredUserId(), ct);
        return Ok(ApiResponse<RoleDto>.Ok(cloned, message: "Role cloned", traceId: HttpContext.TraceIdentifier));
    }

    [HttpGet("permissions")]
    [RequirePermission("ROLE.CATALOG.READ", "AUTHENTICATION.PERMISSION.VIEW", "AUTHENTICATION.ROLE.VIEW", "AUTHENTICATION.ADMIN.FULL")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<PermissionDto>>>> Permissions(CancellationToken ct)
    {
        var permissions = await roleService.ListPermissionsAsync(ct);
        return Ok(ApiResponse<IReadOnlyList<PermissionDto>>.Ok(permissions, traceId: HttpContext.TraceIdentifier));
    }

    [HttpPost("memberships/{membershipId:guid}/roles")]
    [RequirePermission("ROLE.MEMBER.ASSIGN")]
    public async Task<ActionResult<ApiResponse<object>>> AssignRole(Guid membershipId, [FromBody] AssignRoleRequest request, CancellationToken ct)
    {
        await roleService.AssignRoleToMemberAsync(membershipId, request.RoleId, User.GetRequiredUserId(), ct);
        return Ok(ApiResponse<object>.Ok(new { }, "Role assigned.", HttpContext.TraceIdentifier));
    }

    [HttpDelete("memberships/{membershipId:guid}/roles/{roleId:guid}")]
    [RequirePermission("ROLE.MEMBER.ASSIGN")]
    public async Task<ActionResult<ApiResponse<object>>> RemoveRole(Guid membershipId, Guid roleId, CancellationToken ct)
    {
        await roleService.RemoveRoleFromMemberAsync(membershipId, roleId, User.GetRequiredUserId(), ct);
        return Ok(ApiResponse<object>.Ok(new { }, "Role removed.", HttpContext.TraceIdentifier));
    }
}
