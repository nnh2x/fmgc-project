using Authentication.Api.Authorization;
using Authentication.Api.Extensions;
using Authentication.Application.Common.Models;
using Authentication.Application.DTOs;
using Authentication.Application.Features.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Authentication.Api.Controllers.V1;

[ApiController]
[Authorize]
[Route("api/v1/users")]
public sealed class UsersController(IUserAdminService userAdminService) : ControllerBase
{
    [HttpGet]
    [RequirePermission("AUTHENTICATION.USER.VIEW", "AUTHENTICATION.ADMIN.FULL", "TENANT.MEMBER.READ", "IAM.USER.VIEW")]
    public async Task<ActionResult<ApiResponse<PagedResult<UserListItemDto>>>> List(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? search = null,
        [FromQuery] string? status = null,
        [FromQuery] bool? emailConfirmed = null,
        [FromQuery] Guid? tenantId = null,
        [FromQuery] string? accountType = null,
        CancellationToken ct = default)
    {
        tenantId ??= User.TryGetGuidClaim("tid");
        var result = await userAdminService.ListAsync(page, pageSize, search, status, emailConfirmed, tenantId, accountType, ct);
        return Ok(ApiResponse<PagedResult<UserListItemDto>>.Ok(result, traceId: HttpContext.TraceIdentifier));
    }

    [HttpGet("me/access-context")]
    public async Task<ActionResult<ApiResponse<MeAccessContextDto>>> MeAccessContext(CancellationToken ct)
    {
        var dto = await userAdminService.GetMeAccessContextAsync(
            User.GetRequiredUserId(),
            User.TryGetGuidClaim("tid"),
            User.TryGetGuidClaim("mid"),
            ct);
        return Ok(ApiResponse<MeAccessContextDto>.Ok(dto, traceId: HttpContext.TraceIdentifier));
    }

    [HttpGet("{id:guid}")]
    [RequirePermission("AUTHENTICATION.USER.VIEW", "AUTHENTICATION.ADMIN.FULL", "TENANT.MEMBER.READ", "IAM.USER.VIEW")]
    public async Task<ActionResult<ApiResponse<UserListItemDto>>> Get(
        Guid id,
        [FromQuery] Guid? tenantId = null,
        CancellationToken ct = default)
    {
        tenantId ??= User.TryGetGuidClaim("tid");
        var user = await userAdminService.GetAsync(id, tenantId, ct);
        return Ok(ApiResponse<UserListItemDto>.Ok(user, traceId: HttpContext.TraceIdentifier));
    }

    [HttpGet("{id:guid}/access")]
    [RequirePermission("AUTHENTICATION.USER.VIEW", "AUTHENTICATION.ADMIN.FULL", "TENANT.MEMBER.READ", "IAM.USER.VIEW")]
    public async Task<ActionResult<ApiResponse<UserAccessDto>>> GetAccess(
        Guid id,
        [FromQuery] Guid? tenantId = null,
        CancellationToken ct = default)
    {
        tenantId ??= User.TryGetGuidClaim("tid");
        if (!tenantId.HasValue)
            return BadRequest(ApiResponse<UserAccessDto>.Fail("tenantId is required.", traceId: HttpContext.TraceIdentifier));
        var access = await userAdminService.GetAccessAsync(id, tenantId.Value, ct);
        return Ok(ApiResponse<UserAccessDto>.Ok(access, traceId: HttpContext.TraceIdentifier));
    }

    [HttpPost]
    [RequirePermission("AUTHENTICATION.USER.CREATE", "AUTHENTICATION.ADMIN.FULL", "TENANT.MEMBER.INVITE", "IAM.USER.CREATE", "IAM.USER.INVITE")]
    public async Task<ActionResult<ApiResponse<UserListItemDto>>> Create([FromBody] CreateUserRequest request, CancellationToken ct)
    {
        var user = await userAdminService.CreateAsync(request, User.GetRequiredUserId(), ct);
        return CreatedAtAction(nameof(Get), new { id = user.Id }, ApiResponse<UserListItemDto>.Ok(user, traceId: HttpContext.TraceIdentifier));
    }

    [HttpPost("invite")]
    [RequirePermission("AUTHENTICATION.USER.INVITE", "AUTHENTICATION.USER.CREATE", "AUTHENTICATION.ADMIN.FULL", "IAM.USER.INVITE")]
    public async Task<ActionResult<ApiResponse<UserListItemDto>>> Invite([FromBody] InviteUserRequest request, CancellationToken ct)
    {
        var user = await userAdminService.InviteAsync(request, User.GetRequiredUserId(), ct);
        return Ok(ApiResponse<UserListItemDto>.Ok(user, message: "Invitation sent", traceId: HttpContext.TraceIdentifier));
    }

    [HttpPut("{id:guid}")]
    [RequirePermission("AUTHENTICATION.USER.UPDATE", "AUTHENTICATION.ADMIN.FULL", "TENANT.MEMBER.UPDATE", "IAM.USER.UPDATE")]
    public async Task<ActionResult<ApiResponse<UserListItemDto>>> Update(
        Guid id,
        [FromBody] UpdateUserRequest request,
        CancellationToken ct)
    {
        var user = await userAdminService.UpdateAsync(id, request, User.GetRequiredUserId(), ct);
        return Ok(ApiResponse<UserListItemDto>.Ok(user, traceId: HttpContext.TraceIdentifier));
    }

    [HttpPut("{id:guid}/roles")]
    [RequirePermission("AUTHENTICATION.USER.ASSIGN_ROLE", "AUTHENTICATION.ADMIN.FULL", "ROLE.MEMBER.ASSIGN", "IAM.USER.ASSIGN_ROLE")]
    public async Task<ActionResult<ApiResponse<UserAccessDto>>> SetRoles(
        Guid id,
        [FromBody] SetUserRolesRequest request,
        CancellationToken ct)
    {
        var access = await userAdminService.SetRolesAsync(id, request, User.GetRequiredUserId(), ct);
        return Ok(ApiResponse<UserAccessDto>.Ok(access, message: "Cập nhật phân quyền thành công", traceId: HttpContext.TraceIdentifier));
    }

    [HttpPatch("{id:guid}/status")]
    [RequirePermission("AUTHENTICATION.USER.SUSPEND", "AUTHENTICATION.USER.UPDATE", "AUTHENTICATION.ADMIN.FULL", "TENANT.MEMBER.SUSPEND", "IAM.USER.SUSPEND", "IAM.USER.ACTIVATE", "IAM.USER.DEACTIVATE")]
    public async Task<ActionResult<ApiResponse<UserListItemDto>>> UpdateStatus(
        Guid id,
        [FromBody] UpdateUserStatusRequest request,
        CancellationToken ct)
    {
        var user = await userAdminService.UpdateStatusAsync(id, request, User.GetRequiredUserId(), ct);
        return Ok(ApiResponse<UserListItemDto>.Ok(user, traceId: HttpContext.TraceIdentifier));
    }

    [HttpPost("{id:guid}/unlock")]
    [RequirePermission("AUTHENTICATION.USER.UNLOCK", "AUTHENTICATION.ADMIN.FULL", "IAM.USER.UNLOCK")]
    public async Task<ActionResult<ApiResponse<object>>> Unlock(Guid id, CancellationToken ct)
    {
        await userAdminService.UnlockAsync(id, User.GetRequiredUserId(), ct);
        return Ok(ApiResponse<object>.Ok(new { unlocked = true }, traceId: HttpContext.TraceIdentifier));
    }

    [HttpPost("{id:guid}/force-password-change")]
    [RequirePermission("AUTHENTICATION.USER.RESET_PASSWORD", "AUTHENTICATION.ADMIN.FULL", "IAM.USER.FORCE_PASSWORD_CHANGE")]
    public async Task<ActionResult<ApiResponse<object>>> ForcePasswordChange(Guid id, CancellationToken ct)
    {
        await userAdminService.ForcePasswordChangeAsync(id, User.GetRequiredUserId(), ct);
        return Ok(ApiResponse<object>.Ok(new { forcePasswordChange = true }, traceId: HttpContext.TraceIdentifier));
    }

    [HttpPost("{id:guid}/reset-password")]
    [RequirePermission("AUTHENTICATION.USER.RESET_PASSWORD", "AUTHENTICATION.ADMIN.FULL", "IAM.USER.RESET_PASSWORD")]
    public async Task<ActionResult<ApiResponse<object>>> ResetPassword(
        Guid id, [FromBody] AdminResetPasswordRequest request, CancellationToken ct)
    {
        await userAdminService.AdminResetPasswordAsync(id, request, User.GetRequiredUserId(), ct);
        return Ok(ApiResponse<object>.Ok(new { reset = true }, message: "Password reset", traceId: HttpContext.TraceIdentifier));
    }
}
