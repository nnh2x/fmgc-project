using FmcgDms.Api.Authorization;
using FmcgDms.Application.Common.Models;
using FmcgDms.Application.DTOs;
using FmcgDms.Application.Modules.Dms.Inventory;
using FmcgDms.Domain.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FmcgDms.Api.Controllers.Dms;

[ApiController]
[Authorize]
[Route("api/v1/dms/inventory")]
public sealed class InventoryController(IInventoryService service) : ControllerBase
{
    [HttpGet]
    [RequirePermission(DmsPermissionCatalog.InventoryView)]
    public async Task<ActionResult<ApiResponse<PagedResult<InventoryBalanceDto>>>> Search(
        [FromQuery] Guid? distributorId, [FromQuery] string? search,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => Ok(ApiResponse<PagedResult<InventoryBalanceDto>>.Ok(await service.SearchAsync(distributorId, search, page, pageSize, ct)));

    [HttpPost]
    [RequirePermission(DmsPermissionCatalog.InventoryAdjust)]
    public async Task<ActionResult<ApiResponse<InventoryBalanceDto>>> Upsert([FromBody] UpsertInventoryRequest request, CancellationToken ct)
        => Ok(ApiResponse<InventoryBalanceDto>.Ok(await service.UpsertAsync(request, ct)));

    [HttpPost("{id:guid}/adjust")]
    [RequirePermission(DmsPermissionCatalog.InventoryAdjust)]
    public async Task<ActionResult<ApiResponse<InventoryBalanceDto>>> Adjust(Guid id, [FromBody] AdjustInventoryRequest request, CancellationToken ct)
        => Ok(ApiResponse<InventoryBalanceDto>.Ok(await service.AdjustAsync(id, request, ct)));
}
