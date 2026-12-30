using FmcgDms.Api.Authorization;
using FmcgDms.Application.Common.Models;
using FmcgDms.Application.DTOs;
using FmcgDms.Application.Modules.Platform.Scopes;
using FmcgDms.Domain.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FmcgDms.Api.Controllers.Platform;

[ApiController]
[Authorize]
[Route("api/v1/dms/scopes")]
public sealed class ScopesController(IUserScopeService service) : ControllerBase
{
    [HttpGet("users/{userId:guid}")]
    [RequirePermission(DmsPermissionCatalog.DistributorManage, "AUTHENTICATION.SCOPE.VIEW", DmsPermissionCatalog.AdminFull)]
    public async Task<ActionResult<ApiResponse<PagedResult<UserScopeDto>>>> ListForUser(
        Guid userId, [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => Ok(ApiResponse<PagedResult<UserScopeDto>>.Ok(await service.ListForUserAsync(userId, page, pageSize, ct)));

    [HttpPost]
    [RequirePermission(DmsPermissionCatalog.DistributorManage, "AUTHENTICATION.SCOPE.ASSIGN", DmsPermissionCatalog.AdminFull)]
    public async Task<ActionResult<ApiResponse<UserScopeDto>>> Assign([FromBody] AssignUserScopeRequest request, CancellationToken ct)
        => Ok(ApiResponse<UserScopeDto>.Ok(await service.AssignAsync(request, ct)));

    [HttpPost("{id:guid}/deactivate")]
    [RequirePermission(DmsPermissionCatalog.DistributorManage, "AUTHENTICATION.SCOPE.ASSIGN", DmsPermissionCatalog.AdminFull)]
    public async Task<ActionResult<ApiResponse<object>>> Deactivate(Guid id, CancellationToken ct)
    {
        await service.DeactivateAsync(id, ct);
        return Ok(ApiResponse<object>.Ok(new { deactivated = true }));
    }
}
