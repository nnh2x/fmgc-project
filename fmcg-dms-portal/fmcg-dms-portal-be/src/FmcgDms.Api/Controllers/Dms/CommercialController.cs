using FmcgDms.Api.Authorization;
using FmcgDms.Application.Common.Models;
using FmcgDms.Application.Modules.Dms.Commercial;
using FmcgDms.Domain.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FmcgDms.Api.Controllers.Dms;

[ApiController]
[Authorize]
[Route("api/v1/dms")]
public sealed class CommercialController(ICommercialService service) : ControllerBase
{
    [HttpGet("sell-transactions")]
    [RequirePermission(DmsPermissionCatalog.ReportView, DmsPermissionCatalog.SalesOrderView, "DMS.SELL_IN.VIEW", "DMS.SELL_OUT.VIEW")]
    public async Task<ActionResult<ApiResponse<PagedResult<SellTxnDto>>>> ListSell(
        [FromQuery] string? direction, [FromQuery] Guid? distributorId,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => Ok(ApiResponse<PagedResult<SellTxnDto>>.Ok(await service.ListSellAsync(direction, distributorId, page, pageSize, ct)));

    [HttpPost("sell-transactions")]
    [RequirePermission(DmsPermissionCatalog.SalesOrderCreate, "DMS.SELL_IN.VIEW", "DMS.SELL_OUT.VIEW")]
    public async Task<ActionResult<ApiResponse<SellTxnDto>>> CreateSell([FromBody] CreateSellTxnRequest request, CancellationToken ct)
        => Ok(ApiResponse<SellTxnDto>.Ok(await service.CreateSellAsync(request, ct)));

    [HttpGet("targets")]
    [RequirePermission("DMS.TARGET.VIEW", "DMS.TARGET.MANAGE", DmsPermissionCatalog.ReportView)]
    public async Task<ActionResult<ApiResponse<PagedResult<SalesTargetDto>>>> ListTargets(
        [FromQuery] string? period, [FromQuery] Guid? distributorId,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => Ok(ApiResponse<PagedResult<SalesTargetDto>>.Ok(await service.ListTargetsAsync(period, distributorId, page, pageSize, ct)));

    [HttpPost("targets")]
    [RequirePermission("DMS.TARGET.MANAGE")]
    public async Task<ActionResult<ApiResponse<SalesTargetDto>>> CreateTarget([FromBody] CreateSalesTargetRequest request, CancellationToken ct)
        => Ok(ApiResponse<SalesTargetDto>.Ok(await service.CreateTargetAsync(request, ct)));

    [HttpPost("targets/{id:guid}/actual")]
    [RequirePermission("DMS.TARGET.MANAGE")]
    public async Task<ActionResult<ApiResponse<SalesTargetDto>>> SetActual(Guid id, [FromBody] SetActualRequest request, CancellationToken ct)
        => Ok(ApiResponse<SalesTargetDto>.Ok(await service.SetTargetActualAsync(id, request, ct)));

    [HttpGet("credit")]
    [RequirePermission("DMS.CREDIT.VIEW", "DMS.CREDIT.MANAGE")]
    public async Task<ActionResult<ApiResponse<PagedResult<CreditLimitDto>>>> ListCredits(
        [FromQuery] Guid? distributorId, [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => Ok(ApiResponse<PagedResult<CreditLimitDto>>.Ok(await service.ListCreditsAsync(distributorId, page, pageSize, ct)));

    [HttpGet("credit/{distributorId:guid}")]
    [RequirePermission("DMS.CREDIT.VIEW", "DMS.CREDIT.MANAGE")]
    public async Task<ActionResult<ApiResponse<CreditLimitDto?>>> GetCredit(Guid distributorId, CancellationToken ct)
        => Ok(ApiResponse<CreditLimitDto?>.Ok(await service.GetCreditAsync(distributorId, ct)));

    [HttpPost("credit")]
    [RequirePermission("DMS.CREDIT.MANAGE")]
    public async Task<ActionResult<ApiResponse<CreditLimitDto>>> UpsertCredit([FromBody] UpsertCreditRequest request, CancellationToken ct)
        => Ok(ApiResponse<CreditLimitDto>.Ok(await service.UpsertCreditAsync(request, ct)));

    [HttpGet("returns")]
    [RequirePermission("DMS.RETURN.MANAGE", DmsPermissionCatalog.SalesOrderView)]
    public async Task<ActionResult<ApiResponse<PagedResult<ReturnDto>>>> ListReturns(
        [FromQuery] Guid? distributorId, [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => Ok(ApiResponse<PagedResult<ReturnDto>>.Ok(await service.ListReturnsAsync(distributorId, page, pageSize, ct)));

    [HttpPost("returns")]
    [RequirePermission("DMS.RETURN.MANAGE")]
    public async Task<ActionResult<ApiResponse<ReturnDto>>> CreateReturn([FromBody] CreateReturnRequest request, CancellationToken ct)
        => Ok(ApiResponse<ReturnDto>.Ok(await service.CreateReturnAsync(request, ct)));

    [HttpPost("returns/{id:guid}/submit")]
    [RequirePermission("DMS.RETURN.MANAGE")]
    public async Task<ActionResult<ApiResponse<ReturnDto>>> SubmitReturn(Guid id, CancellationToken ct)
        => Ok(ApiResponse<ReturnDto>.Ok(await service.SubmitReturnAsync(id, ct)));

    [HttpPost("returns/{id:guid}/approve")]
    [RequirePermission("DMS.RETURN.MANAGE", DmsPermissionCatalog.SalesOrderApprove)]
    public async Task<ActionResult<ApiResponse<ReturnDto>>> ApproveReturn(Guid id, CancellationToken ct)
        => Ok(ApiResponse<ReturnDto>.Ok(await service.ApproveReturnAsync(id, ct)));
}
