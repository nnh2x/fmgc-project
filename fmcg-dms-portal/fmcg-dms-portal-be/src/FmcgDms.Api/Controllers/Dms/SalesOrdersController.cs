using FmcgDms.Api.Authorization;
using FmcgDms.Application.Common.Models;
using FmcgDms.Application.DTOs;
using FmcgDms.Application.Modules.Dms.SalesOrders;
using FmcgDms.Application.Modules.Oms;
using FmcgDms.Domain.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FmcgDms.Api.Controllers.Dms;

[ApiController]
[Authorize]
[Route("api/v1/dms/sales-orders")]
public sealed class SalesOrdersController(ISalesOrderService service, IOmsService oms) : ControllerBase
{
    [HttpGet]
    [RequirePermission(DmsPermissionCatalog.SalesOrderView)]
    public async Task<ActionResult<ApiResponse<PagedResult<SalesOrderDto>>>> Search(
        [FromQuery] Guid? distributorId, [FromQuery] Guid? outletId,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
    {
        var result = await service.SearchAsync(distributorId, outletId, page, pageSize, ct);
        return Ok(ApiResponse<PagedResult<SalesOrderDto>>.Ok(result));
    }

    [HttpGet("{id:guid}")]
    [RequirePermission(DmsPermissionCatalog.SalesOrderView)]
    public async Task<ActionResult<ApiResponse<SalesOrderDto>>> Get(Guid id, CancellationToken ct)
    {
        var result = await service.GetAsync(id, ct);
        return Ok(ApiResponse<SalesOrderDto>.Ok(result));
    }

    [HttpPost]
    [RequirePermission(DmsPermissionCatalog.SalesOrderCreate)]
    public async Task<ActionResult<ApiResponse<SalesOrderDto>>> Create([FromBody] CreateSalesOrderRequest request, CancellationToken ct)
    {
        var result = await service.CreateAsync(request, ct);
        return Ok(ApiResponse<SalesOrderDto>.Ok(result));
    }

    [HttpPost("{id:guid}/submit")]
    [RequirePermission(DmsPermissionCatalog.SalesOrderUpdate)]
    public async Task<ActionResult<ApiResponse<SalesOrderDto>>> Submit(Guid id, CancellationToken ct)
    {
        var result = await service.SubmitAsync(id, ct);
        return Ok(ApiResponse<SalesOrderDto>.Ok(result));
    }

    [HttpPost("{id:guid}/approve")]
    [RequirePermission(DmsPermissionCatalog.SalesOrderApprove)]
    public async Task<ActionResult<ApiResponse<SalesOrderDto>>> Approve(Guid id, CancellationToken ct)
    {
        var result = await service.ApproveAsync(id, ct);
        return Ok(ApiResponse<SalesOrderDto>.Ok(result));
    }

    [HttpPost("{id:guid}/cancel")]
    [RequirePermission(DmsPermissionCatalog.SalesOrderCancel)]
    public async Task<ActionResult<ApiResponse<SalesOrderDto>>> Cancel(Guid id, CancellationToken ct)
    {
        var result = await service.CancelAsync(id, ct);
        return Ok(ApiResponse<SalesOrderDto>.Ok(result));
    }

    [HttpPost("{id:guid}/push-to-oms")]
    [RequirePermission(DmsPermissionCatalog.SalesOrderApprove, DmsPermissionCatalog.SalesOrderView)]
    public async Task<ActionResult<ApiResponse<OrderDto>>> PushToOms(Guid id, CancellationToken ct)
    {
        // ensure approved path: try approve then push (idempotent push)
        try { await service.ApproveAsync(id, ct); } catch { /* already approved or not draft */ }
        var omsOrder = await oms.PushFromDmsAsync(new PushDmsOrderRequest(id), ct);
        return Ok(ApiResponse<OrderDto>.Ok(omsOrder));
    }
}
