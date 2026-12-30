using FmcgDms.Api.Authorization;
using FmcgDms.Application.Common.Models;
using FmcgDms.Application.DTOs;
using FmcgDms.Application.Modules.Dms.Routes;
using FmcgDms.Domain.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FmcgDms.Api.Controllers.Dms;

[ApiController]
[Authorize]
[Route("api/v1/dms/routes")]
public sealed class RoutesController(ISalesRouteService service) : ControllerBase
{
    [HttpGet]
    [RequirePermission(DmsPermissionCatalog.RouteView, DmsPermissionCatalog.RouteManage)]
    public async Task<ActionResult<ApiResponse<PagedResult<SalesRouteDto>>>> Search(
        [FromQuery] Guid? distributorId, [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => Ok(ApiResponse<PagedResult<SalesRouteDto>>.Ok(await service.SearchAsync(distributorId, page, pageSize, ct)));

    [HttpGet("{id:guid}")]
    [RequirePermission(DmsPermissionCatalog.RouteView, DmsPermissionCatalog.RouteManage)]
    public async Task<ActionResult<ApiResponse<SalesRouteDto>>> Get(Guid id, CancellationToken ct)
        => Ok(ApiResponse<SalesRouteDto>.Ok(await service.GetAsync(id, ct)));

    [HttpPost]
    [RequirePermission(DmsPermissionCatalog.RouteManage)]
    public async Task<ActionResult<ApiResponse<SalesRouteDto>>> Create([FromBody] CreateSalesRouteRequest request, CancellationToken ct)
        => Ok(ApiResponse<SalesRouteDto>.Ok(await service.CreateAsync(request, ct)));

    [HttpPatch("{id:guid}")]
    [RequirePermission(DmsPermissionCatalog.RouteManage)]
    public async Task<ActionResult<ApiResponse<SalesRouteDto>>> Update(Guid id, [FromBody] UpdateSalesRouteRequest request, CancellationToken ct)
        => Ok(ApiResponse<SalesRouteDto>.Ok(await service.UpdateAsync(id, request, ct)));
}
