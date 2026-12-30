using FmcgDms.Api.Authorization;
using FmcgDms.Application.Common.Models;
using FmcgDms.Application.DTOs;
using FmcgDms.Application.Modules.Dms.Outlets;
using FmcgDms.Domain.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FmcgDms.Api.Controllers.Dms;

[ApiController]
[Authorize]
[Route("api/v1/dms/outlets")]
public sealed class OutletsController(IOutletService service) : ControllerBase
{
    [HttpGet]
    [RequirePermission(DmsPermissionCatalog.OutletView)]
    public async Task<ActionResult<ApiResponse<PagedResult<OutletDto>>>> Search(
        [FromQuery] Guid? distributorId, [FromQuery] string? search,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
    {
        var result = await service.SearchAsync(distributorId, search, page, pageSize, ct);
        return Ok(ApiResponse<PagedResult<OutletDto>>.Ok(result));
    }

    [HttpGet("{id:guid}")]
    [RequirePermission(DmsPermissionCatalog.OutletView)]
    public async Task<ActionResult<ApiResponse<OutletDto>>> Get(Guid id, CancellationToken ct)
    {
        var result = await service.GetAsync(id, ct);
        return Ok(ApiResponse<OutletDto>.Ok(result));
    }

    [HttpPost]
    [RequirePermission(DmsPermissionCatalog.OutletCreate)]
    public async Task<ActionResult<ApiResponse<OutletDto>>> Create([FromBody] CreateOutletRequest request, CancellationToken ct)
    {
        var result = await service.CreateAsync(request, ct);
        return Ok(ApiResponse<OutletDto>.Ok(result));
    }

    [HttpPatch("{id:guid}")]
    [RequirePermission(DmsPermissionCatalog.OutletUpdate)]
    public async Task<ActionResult<ApiResponse<OutletDto>>> Update(Guid id, [FromBody] UpdateOutletRequest request, CancellationToken ct)
    {
        var result = await service.UpdateAsync(id, request, ct);
        return Ok(ApiResponse<OutletDto>.Ok(result));
    }
}
