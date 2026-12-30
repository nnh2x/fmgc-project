using FmcgDms.Api.Authorization;
using FmcgDms.Application.Common.Models;
using FmcgDms.Application.DTOs;
using FmcgDms.Application.Modules.Platform.Audit;
using FmcgDms.Domain.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FmcgDms.Api.Controllers.Platform;

[ApiController]
[Authorize]
[Route("api/v1/dms/audit-logs")]
public sealed class AuditController(IAuditQueryService service) : ControllerBase
{
    [HttpGet]
    [RequirePermission(DmsPermissionCatalog.AuditView, DmsPermissionCatalog.ReportView, DmsPermissionCatalog.AdminFull)]
    public async Task<ActionResult<ApiResponse<PagedResult<AuditEntryDto>>>> Search(
        [FromQuery] string? action, [FromQuery] string? resourceType,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => Ok(ApiResponse<PagedResult<AuditEntryDto>>.Ok(await service.SearchAsync(action, resourceType, page, pageSize, ct)));
}
