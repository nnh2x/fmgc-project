using FmcgDms.Api.Authorization;
using FmcgDms.Application.Common.Models;
using FmcgDms.Application.DTOs;
using FmcgDms.Application.Modules.Dms.Distributors;
using FmcgDms.Domain.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FmcgDms.Api.Controllers.Dms;

[ApiController]
[Authorize]
[Route("api/v1/dms/distributors")]
public sealed class DistributorsController(IDistributorService service) : ControllerBase
{
    [HttpGet]
    [RequirePermission(DmsPermissionCatalog.DistributorView)]
    public async Task<ActionResult<ApiResponse<PagedResult<DistributorDto>>>> Search(
        [FromQuery] string? search, [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
    {
        var result = await service.SearchAsync(search, page, pageSize, ct);
        return Ok(ApiResponse<PagedResult<DistributorDto>>.Ok(result));
    }

    [HttpGet("{id:guid}")]
    [RequirePermission(DmsPermissionCatalog.DistributorView)]
    public async Task<ActionResult<ApiResponse<DistributorDto>>> Get(Guid id, CancellationToken ct)
    {
        var result = await service.GetAsync(id, ct);
        return Ok(ApiResponse<DistributorDto>.Ok(result));
    }

    [HttpPost]
    [RequirePermission(DmsPermissionCatalog.DistributorCreate)]
    public async Task<ActionResult<ApiResponse<DistributorDto>>> Create([FromBody] CreateDistributorRequest request, CancellationToken ct)
    {
        var result = await service.CreateAsync(request, ct);
        return Ok(ApiResponse<DistributorDto>.Ok(result));
    }

    [HttpPatch("{id:guid}")]
    [RequirePermission(DmsPermissionCatalog.DistributorUpdate)]
    public async Task<ActionResult<ApiResponse<DistributorDto>>> Update(Guid id, [FromBody] UpdateDistributorRequest request, CancellationToken ct)
    {
        var result = await service.UpdateAsync(id, request, ct);
        return Ok(ApiResponse<DistributorDto>.Ok(result));
    }
}
