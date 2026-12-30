using FmcgDms.Api.Authorization;
using FmcgDms.Application.Common.Models;
using FmcgDms.Application.Modules.Oms;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FmcgDms.Api.Controllers.Oms;

[ApiController]
[Authorize]
[Route("api/v1/oms")]
public sealed class OmsController(IOmsService svc) : ControllerBase
{
    [HttpGet("orders")]
    [RequirePermission("OMS.ORDER.VIEW")]
    public async Task<ActionResult<ApiResponse<PagedResult<OrderDto>>>> ListOrders([FromQuery] string? status, [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => Ok(ApiResponse<PagedResult<OrderDto>>.Ok(await svc.ListOrdersAsync(status, page, pageSize, ct)));

    [HttpGet("orders/{id:guid}")]
    [RequirePermission("OMS.ORDER.VIEW")]
    public async Task<ActionResult<ApiResponse<OrderDto>>> GetOrder(Guid id, CancellationToken ct)
        => Ok(ApiResponse<OrderDto>.Ok(await svc.GetOrderAsync(id, ct)));

    [HttpPost("orders")]
    [RequirePermission("OMS.ORDER.CREATE")]
    public async Task<ActionResult<ApiResponse<OrderDto>>> CreateOrder([FromBody] CreateOrderRequest req, CancellationToken ct)
        => Ok(ApiResponse<OrderDto>.Ok(await svc.CreateOrderAsync(req, ct)));

    [HttpPost("orders/{id:guid}/submit")]
    [RequirePermission("OMS.ORDER.UPDATE")]
    public async Task<ActionResult<ApiResponse<OrderDto>>> Submit(Guid id, CancellationToken ct)
        => Ok(ApiResponse<OrderDto>.Ok(await svc.SubmitOrderAsync(id, ct)));

    [HttpPost("orders/{id:guid}/confirm")]
    [RequirePermission("OMS.ORDER.APPROVE")]
    public async Task<ActionResult<ApiResponse<OrderDto>>> Confirm(Guid id, CancellationToken ct)
        => Ok(ApiResponse<OrderDto>.Ok(await svc.ConfirmOrderAsync(id, ct)));

    [HttpPost("orders/{id:guid}/allocate")]
    [RequirePermission("OMS.ORDER.ALLOCATE")]
    public async Task<ActionResult<ApiResponse<OrderDto>>> Allocate(Guid id, [FromBody] AllocateRequest req, CancellationToken ct)
        => Ok(ApiResponse<OrderDto>.Ok(await svc.AllocateOrderAsync(id, req, ct)));

    [HttpPost("orders/{id:guid}/cancel")]
    [RequirePermission("OMS.ORDER.CANCEL")]
    public async Task<ActionResult<ApiResponse<OrderDto>>> Cancel(Guid id, CancellationToken ct)
        => Ok(ApiResponse<OrderDto>.Ok(await svc.CancelOrderAsync(id, ct)));

    [HttpPost("orders/{id:guid}/hold")]
    [RequirePermission("OMS.ORDER.UPDATE", "OMS.ORDER.APPROVE")]
    public async Task<ActionResult<ApiResponse<OrderDto>>> Hold(Guid id, [FromBody] HoldRequest req, CancellationToken ct)
        => Ok(ApiResponse<OrderDto>.Ok(await svc.HoldOrderAsync(id, req, ct)));

    [HttpPost("orders/{id:guid}/unhold")]
    [RequirePermission("OMS.ORDER.UPDATE", "OMS.ORDER.APPROVE")]
    public async Task<ActionResult<ApiResponse<OrderDto>>> Unhold(Guid id, CancellationToken ct)
        => Ok(ApiResponse<OrderDto>.Ok(await svc.UnholdOrderAsync(id, ct)));

    [HttpGet("orders/{id:guid}/detail")]
    [RequirePermission("OMS.ORDER.VIEW")]
    public async Task<ActionResult<ApiResponse<OrderDetailDto>>> Detail(Guid id, CancellationToken ct)
        => Ok(ApiResponse<OrderDetailDto>.Ok(await svc.GetOrderDetailAsync(id, ct)));

    [HttpPost("orders/{id:guid}/apply-promo")]
    [RequirePermission("OMS.ORDER.UPDATE", "OMS.ORDER.CREATE")]
    public async Task<ActionResult<ApiResponse<OrderDto>>> ApplyPromo(Guid id, [FromBody] ApplyPromoRequest req, CancellationToken ct)
        => Ok(ApiResponse<OrderDto>.Ok(await svc.ApplyPromoAsync(id, req, ct)));

    [HttpPost("orders/push-from-dms")]
    [RequirePermission("OMS.ORDER.CREATE")]
    public async Task<ActionResult<ApiResponse<OrderDto>>> PushFromDms([FromBody] PushDmsOrderRequest req, CancellationToken ct)
        => Ok(ApiResponse<OrderDto>.Ok(await svc.PushFromDmsAsync(req, ct)));

    [HttpGet("fulfillments")]
    [RequirePermission("OMS.FULFILLMENT.MANAGE", "OMS.FULFILLMENT.VIEW", "OMS.ORDER.VIEW", "OMS.PICKING.EXECUTE", "OMS.PACKING.EXECUTE")]
    public async Task<ActionResult<ApiResponse<PagedResult<FulfillmentDto>>>> ListFulfillments([FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => Ok(ApiResponse<PagedResult<FulfillmentDto>>.Ok(await svc.ListFulfillmentsAsync(page, pageSize, ct)));

    [HttpPost("fulfillments")]
    [RequirePermission("OMS.FULFILLMENT.MANAGE")]
    public async Task<ActionResult<ApiResponse<FulfillmentDto>>> CreateFulfillment([FromBody] CreateFulfillmentRequest req, CancellationToken ct)
        => Ok(ApiResponse<FulfillmentDto>.Ok(await svc.CreateFulfillmentAsync(req, ct)));

    [HttpPost("fulfillments/{id:guid}/start-picking")]
    [RequirePermission("OMS.PICKING.EXECUTE")]
    public async Task<ActionResult<ApiResponse<FulfillmentDto>>> StartPick(Guid id, CancellationToken ct)
        => Ok(ApiResponse<FulfillmentDto>.Ok(await svc.StartPickingAsync(id, ct)));

    [HttpPost("fulfillments/{id:guid}/complete-picking")]
    [RequirePermission("OMS.PICKING.EXECUTE")]
    public async Task<ActionResult<ApiResponse<FulfillmentDto>>> CompletePick(Guid id, CancellationToken ct)
        => Ok(ApiResponse<FulfillmentDto>.Ok(await svc.CompletePickingAsync(id, ct)));

    [HttpPost("fulfillments/{id:guid}/start-packing")]
    [RequirePermission("OMS.PACKING.EXECUTE")]
    public async Task<ActionResult<ApiResponse<FulfillmentDto>>> StartPack(Guid id, CancellationToken ct)
        => Ok(ApiResponse<FulfillmentDto>.Ok(await svc.StartPackingAsync(id, ct)));

    [HttpPost("fulfillments/{id:guid}/complete-packing")]
    [RequirePermission("OMS.PACKING.EXECUTE")]
    public async Task<ActionResult<ApiResponse<FulfillmentDto>>> CompletePack(Guid id, CancellationToken ct)
        => Ok(ApiResponse<FulfillmentDto>.Ok(await svc.CompletePackingAsync(id, ct)));

    [HttpGet("shipments")]
    [RequirePermission("OMS.SHIPPING.MANAGE", "OMS.ORDER.VIEW")]
    public async Task<ActionResult<ApiResponse<PagedResult<ShipmentDto>>>> ListShipments([FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => Ok(ApiResponse<PagedResult<ShipmentDto>>.Ok(await svc.ListShipmentsAsync(page, pageSize, ct)));

    [HttpPost("shipments")]
    [RequirePermission("OMS.SHIPPING.MANAGE")]
    public async Task<ActionResult<ApiResponse<ShipmentDto>>> CreateShipment([FromBody] CreateShipmentRequest req, CancellationToken ct)
        => Ok(ApiResponse<ShipmentDto>.Ok(await svc.CreateShipmentAsync(req, ct)));

    [HttpPost("shipments/{id:guid}/status")]
    [RequirePermission("OMS.DELIVERY.UPDATE_STATUS", "OMS.SHIPPING.MANAGE")]
    public async Task<ActionResult<ApiResponse<ShipmentDto>>> UpdateShipment(Guid id, [FromBody] UpdateShipmentStatusRequest req, CancellationToken ct)
        => Ok(ApiResponse<ShipmentDto>.Ok(await svc.UpdateShipmentAsync(id, req, ct)));

    [HttpGet("returns")]
    [RequirePermission("OMS.RETURN.CREATE", "OMS.RETURN.APPROVE", "OMS.ORDER.VIEW", "OMS.REFUND.APPROVE")]
    public async Task<ActionResult<ApiResponse<PagedResult<ReturnDto>>>> ListReturns([FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => Ok(ApiResponse<PagedResult<ReturnDto>>.Ok(await svc.ListReturnsAsync(page, pageSize, ct)));

    [HttpPost("returns")]
    [RequirePermission("OMS.RETURN.CREATE")]
    public async Task<ActionResult<ApiResponse<ReturnDto>>> CreateReturn([FromBody] CreateReturnRequest req, CancellationToken ct)
        => Ok(ApiResponse<ReturnDto>.Ok(await svc.CreateReturnAsync(req, ct)));

    [HttpPost("returns/{id:guid}/approve")]
    [RequirePermission("OMS.RETURN.APPROVE")]
    public async Task<ActionResult<ApiResponse<ReturnDto>>> ApproveReturn(Guid id, CancellationToken ct)
        => Ok(ApiResponse<ReturnDto>.Ok(await svc.ApproveReturnAsync(id, ct)));

    [HttpPost("returns/{id:guid}/refund")]
    [RequirePermission("OMS.REFUND.APPROVE")]
    public async Task<ActionResult<ApiResponse<ReturnDto>>> Refund(Guid id, [FromBody] RefundRequest req, CancellationToken ct)
        => Ok(ApiResponse<ReturnDto>.Ok(await svc.RefundReturnAsync(id, req, ct)));

    [HttpGet("exceptions")]
    [RequirePermission("OMS.EXCEPTION.MANAGE")]
    public async Task<ActionResult<ApiResponse<PagedResult<ExceptionDto>>>> ListExceptions([FromQuery] string? status, [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => Ok(ApiResponse<PagedResult<ExceptionDto>>.Ok(await svc.ListExceptionsAsync(status, page, pageSize, ct)));

    [HttpPost("exceptions")]
    [RequirePermission("OMS.EXCEPTION.MANAGE")]
    public async Task<ActionResult<ApiResponse<ExceptionDto>>> CreateException([FromBody] CreateExceptionRequest req, CancellationToken ct)
        => Ok(ApiResponse<ExceptionDto>.Ok(await svc.CreateExceptionAsync(req, ct)));

    [HttpPost("exceptions/{id:guid}/resolve")]
    [RequirePermission("OMS.EXCEPTION.MANAGE")]
    public async Task<ActionResult<ApiResponse<ExceptionDto>>> ResolveException(Guid id, CancellationToken ct)
        => Ok(ApiResponse<ExceptionDto>.Ok(await svc.ResolveExceptionAsync(id, ct)));

    [HttpGet("warehouses")]
    [RequirePermission("OMS.ORDER.VIEW", "OMS.ORDER.ALLOCATE")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<WarehouseDto>>>> ListWh(CancellationToken ct)
        => Ok(ApiResponse<IReadOnlyList<WarehouseDto>>.Ok(await svc.ListWarehousesAsync(ct)));

    [HttpPost("warehouses")]
    [RequirePermission("OMS.FULFILLMENT.MANAGE")]
    public async Task<ActionResult<ApiResponse<WarehouseDto>>> CreateWh([FromBody] CreateWarehouseRequest req, CancellationToken ct)
        => Ok(ApiResponse<WarehouseDto>.Ok(await svc.CreateWarehouseAsync(req, ct)));
}
