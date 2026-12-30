using FmcgDms.Api.Authorization;
using FmcgDms.Application.Common.Models;
using FmcgDms.Application.DTOs;
using FmcgDms.Application.Modules.Dms.Visits;
using FmcgDms.Domain.Authorization;
using FmcgDms.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FmcgDms.Api.Controllers.Dms;

[ApiController]
[Authorize]
[Route("api/v1/dms/visits")]
public sealed class VisitsController(IVisitService service) : ControllerBase
{
    [HttpGet]
    [RequirePermission(DmsPermissionCatalog.VisitView, DmsPermissionCatalog.VisitManage, DmsPermissionCatalog.VisitCreate)]
    public async Task<ActionResult<ApiResponse<PagedResult<VisitDto>>>> Search(
        [FromQuery] Guid? distributorId, [FromQuery] Guid? outletId, [FromQuery] Guid? salesRepUserId,
        [FromQuery] VisitStatus? status, [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => Ok(ApiResponse<PagedResult<VisitDto>>.Ok(
            await service.SearchAsync(distributorId, outletId, salesRepUserId, status, page, pageSize, ct)));

    [HttpGet("{id:guid}")]
    [RequirePermission(DmsPermissionCatalog.VisitView, DmsPermissionCatalog.VisitManage)]
    public async Task<ActionResult<ApiResponse<VisitDto>>> Get(Guid id, CancellationToken ct)
        => Ok(ApiResponse<VisitDto>.Ok(await service.GetAsync(id, ct)));

    [HttpPost]
    [RequirePermission(DmsPermissionCatalog.VisitCreate, DmsPermissionCatalog.VisitManage)]
    public async Task<ActionResult<ApiResponse<VisitDto>>> Create([FromBody] CreateVisitRequest request, CancellationToken ct)
        => Ok(ApiResponse<VisitDto>.Ok(await service.CreateAsync(request, ct)));

    [HttpPost("{id:guid}/check-in")]
    [RequirePermission(DmsPermissionCatalog.VisitCreate, DmsPermissionCatalog.VisitManage)]
    public async Task<ActionResult<ApiResponse<VisitDto>>> CheckIn(Guid id, [FromBody] VisitCheckInRequest request, CancellationToken ct)
        => Ok(ApiResponse<VisitDto>.Ok(await service.CheckInAsync(id, request, ct)));

    [HttpPost("{id:guid}/complete")]
    [RequirePermission(DmsPermissionCatalog.VisitCreate, DmsPermissionCatalog.VisitManage)]
    public async Task<ActionResult<ApiResponse<VisitDto>>> Complete(Guid id, [FromBody] VisitCompleteRequest request, CancellationToken ct)
        => Ok(ApiResponse<VisitDto>.Ok(await service.CompleteAsync(id, request, ct)));

    [HttpPost("{id:guid}/cancel")]
    [RequirePermission(DmsPermissionCatalog.VisitManage)]
    public async Task<ActionResult<ApiResponse<VisitDto>>> Cancel(Guid id, CancellationToken ct)
        => Ok(ApiResponse<VisitDto>.Ok(await service.CancelAsync(id, ct)));
}
