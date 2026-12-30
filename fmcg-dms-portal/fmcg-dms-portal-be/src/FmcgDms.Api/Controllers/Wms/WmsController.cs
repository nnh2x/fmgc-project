using FmcgDms.Api.Authorization;
using FmcgDms.Application.Common.Models;
using FmcgDms.Application.Modules.Wms;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FmcgDms.Api.Controllers.Wms;

[ApiController]
[Authorize]
[Route("api/v1/wms")]
public sealed class WmsController(IWmsService svc) : ControllerBase
{
    [HttpGet("warehouses")]
    [RequirePermission("WAREHOUSE.WAREHOUSE.VIEW", "WAREHOUSE.INVENTORY.VIEW")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<WarehouseDto>>>> ListWh(CancellationToken ct)
        => Ok(ApiResponse<IReadOnlyList<WarehouseDto>>.Ok(await svc.ListWarehousesAsync(ct)));

    [HttpPost("warehouses")]
    [RequirePermission("WAREHOUSE.WAREHOUSE.MANAGE")]
    public async Task<ActionResult<ApiResponse<WarehouseDto>>> CreateWh([FromBody] CreateWarehouseRequest req, CancellationToken ct)
        => Ok(ApiResponse<WarehouseDto>.Ok(await svc.CreateWarehouseAsync(req, ct)));

    [HttpGet("locations")]
    [RequirePermission("WAREHOUSE.LOCATION.MANAGE", "WAREHOUSE.WAREHOUSE.VIEW", "WAREHOUSE.INVENTORY.VIEW")]
    public async Task<ActionResult<ApiResponse<PagedResult<LocationDto>>>> ListLoc([FromQuery] Guid? warehouseId, [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => Ok(ApiResponse<PagedResult<LocationDto>>.Ok(await svc.ListLocationsAsync(warehouseId, page, pageSize, ct)));

    [HttpPost("locations")]
    [RequirePermission("WAREHOUSE.LOCATION.MANAGE")]
    public async Task<ActionResult<ApiResponse<LocationDto>>> CreateLoc([FromBody] CreateLocationRequest req, CancellationToken ct)
        => Ok(ApiResponse<LocationDto>.Ok(await svc.CreateLocationAsync(req, ct)));

    [HttpGet("stock")]
    [RequirePermission("WAREHOUSE.INVENTORY.VIEW")]
    public async Task<ActionResult<ApiResponse<PagedResult<StockDto>>>> ListStock([FromQuery] Guid? warehouseId, [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => Ok(ApiResponse<PagedResult<StockDto>>.Ok(await svc.ListStockAsync(warehouseId, page, pageSize, ct)));

    [HttpPost("stock")]
    [RequirePermission("WAREHOUSE.INVENTORY.ADJUST")]
    public async Task<ActionResult<ApiResponse<StockDto>>> UpsertStock([FromBody] UpsertStockRequest req, CancellationToken ct)
        => Ok(ApiResponse<StockDto>.Ok(await svc.UpsertStockAsync(req, ct)));

    [HttpGet("goods-receipts")]
    [RequirePermission("WAREHOUSE.GOODS_RECEIPT.CREATE", "WAREHOUSE.GOODS_RECEIPT.CONFIRM", "WAREHOUSE.INVENTORY.VIEW")]
    public async Task<ActionResult<ApiResponse<PagedResult<ReceiptDto>>>> ListReceipts([FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => Ok(ApiResponse<PagedResult<ReceiptDto>>.Ok(await svc.ListReceiptsAsync(page, pageSize, ct)));

    [HttpPost("goods-receipts")]
    [RequirePermission("WAREHOUSE.GOODS_RECEIPT.CREATE")]
    public async Task<ActionResult<ApiResponse<ReceiptDto>>> CreateReceipt([FromBody] CreateReceiptRequest req, CancellationToken ct)
        => Ok(ApiResponse<ReceiptDto>.Ok(await svc.CreateReceiptAsync(req, ct)));

    [HttpPost("goods-receipts/{id:guid}/confirm")]
    [RequirePermission("WAREHOUSE.GOODS_RECEIPT.CONFIRM")]
    public async Task<ActionResult<ApiResponse<ReceiptDto>>> ConfirmReceipt(Guid id, CancellationToken ct)
        => Ok(ApiResponse<ReceiptDto>.Ok(await svc.ConfirmReceiptAsync(id, ct)));

    [HttpGet("transfers")]
    [RequirePermission("WAREHOUSE.TRANSFER.CREATE", "WAREHOUSE.TRANSFER.APPROVE", "WAREHOUSE.INVENTORY.VIEW")]
    public async Task<ActionResult<ApiResponse<PagedResult<TransferDto>>>> ListTransfers([FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => Ok(ApiResponse<PagedResult<TransferDto>>.Ok(await svc.ListTransfersAsync(page, pageSize, ct)));

    [HttpPost("transfers")]
    [RequirePermission("WAREHOUSE.TRANSFER.CREATE")]
    public async Task<ActionResult<ApiResponse<TransferDto>>> CreateTransfer([FromBody] CreateTransferRequest req, CancellationToken ct)
        => Ok(ApiResponse<TransferDto>.Ok(await svc.CreateTransferAsync(req, ct)));

    [HttpPost("transfers/{id:guid}/approve")]
    [RequirePermission("WAREHOUSE.TRANSFER.APPROVE")]
    public async Task<ActionResult<ApiResponse<TransferDto>>> ApproveTransfer(Guid id, CancellationToken ct)
        => Ok(ApiResponse<TransferDto>.Ok(await svc.ApproveTransferAsync(id, ct)));
}
