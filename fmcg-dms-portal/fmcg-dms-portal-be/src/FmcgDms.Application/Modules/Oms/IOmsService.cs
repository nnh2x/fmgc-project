using FmcgDms.Application.Common.Models;

namespace FmcgDms.Application.Modules.Oms;

public sealed record OrderLineDto(string Sku, string ProductName, decimal Quantity, decimal UnitPrice, decimal LineAmount, decimal AllocatedQty);
public sealed record OrderDto(Guid Id, string OrderNumber, string Channel, string CustomerName, string? ShippingAddress,
    string Status, decimal Subtotal, decimal Discount, decimal Tax, decimal ShippingFee, decimal Total, string Currency,
    Guid? WarehouseId, IReadOnlyList<OrderLineDto> Lines, string? WarehouseName = null);
public sealed record CreateOrderRequest(string OrderNumber, string CustomerName, string? Channel, string? ExternalOrderId,
    string? IdempotencyKey, string? ShippingAddress, IReadOnlyList<CreateOrderLineRequest> Lines);
public sealed record CreateOrderLineRequest(string Sku, string ProductName, decimal Quantity, decimal UnitPrice);
public sealed record AllocateRequest(Guid WarehouseId);
public sealed record HoldRequest(string Reason);
public sealed record ApplyPromoRequest(string PromotionCode);
public sealed record OrderHistoryDto(string Status, string? Note, Guid? ActorUserId, DateTime CreatedAtUtc);
public sealed record OrderDetailDto(OrderDto Order, IReadOnlyList<OrderHistoryDto> History);
public sealed record PushDmsOrderRequest(Guid DmsSalesOrderId);
public sealed record FulfillmentDto(Guid Id, Guid OrderId, Guid WarehouseId, string FulfillmentNumber, string Status,
    string? OrderNumber = null, string? WarehouseName = null);
public sealed record CreateFulfillmentRequest(Guid OrderId, Guid WarehouseId, string FulfillmentNumber);
public sealed record ShipmentDto(Guid Id, Guid OrderId, string ShipmentNumber, string Carrier, string? TrackingNumber, string Status,
    string? OrderNumber = null);
public sealed record CreateShipmentRequest(Guid OrderId, string ShipmentNumber, string Carrier, Guid? FulfillmentId, string? TrackingNumber);
public sealed record UpdateShipmentStatusRequest(string Status, string? PodNote);
public sealed record ReturnDto(Guid Id, Guid OrderId, string ReturnNumber, string Reason, string Status, string Sku, decimal Quantity, decimal? RefundAmount,
    string? OrderNumber = null);
public sealed record CreateReturnRequest(Guid OrderId, string ReturnNumber, string Reason, string Sku, decimal Quantity);
public sealed record RefundRequest(decimal Amount);
public sealed record ExceptionDto(Guid Id, Guid OrderId, string Type, string Title, string Status, int Priority, Guid? AssigneeUserId,
    string? OrderNumber = null);
public sealed record CreateExceptionRequest(Guid OrderId, string Type, string Title, string? Description, int Priority = 3);
public sealed record WarehouseDto(Guid Id, string Code, string Name, string? Address, bool IsActive);
public sealed record CreateWarehouseRequest(string Code, string Name, string? Address);

public interface IOmsService
{
    Task<PagedResult<OrderDto>> ListOrdersAsync(string? status, int page, int pageSize, CancellationToken ct = default);
    Task<OrderDto> GetOrderAsync(Guid id, CancellationToken ct = default);
    Task<OrderDto> CreateOrderAsync(CreateOrderRequest request, CancellationToken ct = default);
    Task<OrderDto> SubmitOrderAsync(Guid id, CancellationToken ct = default);
    Task<OrderDto> ConfirmOrderAsync(Guid id, CancellationToken ct = default);
    Task<OrderDto> AllocateOrderAsync(Guid id, AllocateRequest request, CancellationToken ct = default);
    Task<OrderDto> CancelOrderAsync(Guid id, CancellationToken ct = default);
    Task<OrderDto> HoldOrderAsync(Guid id, HoldRequest request, CancellationToken ct = default);
    Task<OrderDto> UnholdOrderAsync(Guid id, CancellationToken ct = default);
    Task<OrderDetailDto> GetOrderDetailAsync(Guid id, CancellationToken ct = default);
    Task<OrderDto> ApplyPromoAsync(Guid id, ApplyPromoRequest request, CancellationToken ct = default);
    Task<OrderDto> PushFromDmsAsync(PushDmsOrderRequest request, CancellationToken ct = default);
    Task<PagedResult<FulfillmentDto>> ListFulfillmentsAsync(int page, int pageSize, CancellationToken ct = default);
    Task<FulfillmentDto> CreateFulfillmentAsync(CreateFulfillmentRequest request, CancellationToken ct = default);
    Task<FulfillmentDto> StartPickingAsync(Guid id, CancellationToken ct = default);
    Task<FulfillmentDto> CompletePickingAsync(Guid id, CancellationToken ct = default);
    Task<FulfillmentDto> StartPackingAsync(Guid id, CancellationToken ct = default);
    Task<FulfillmentDto> CompletePackingAsync(Guid id, CancellationToken ct = default);
    Task<ShipmentDto> CreateShipmentAsync(CreateShipmentRequest request, CancellationToken ct = default);
    Task<ShipmentDto> UpdateShipmentAsync(Guid id, UpdateShipmentStatusRequest request, CancellationToken ct = default);
    Task<PagedResult<ShipmentDto>> ListShipmentsAsync(int page, int pageSize, CancellationToken ct = default);
    Task<PagedResult<ReturnDto>> ListReturnsAsync(int page, int pageSize, CancellationToken ct = default);
    Task<ReturnDto> CreateReturnAsync(CreateReturnRequest request, CancellationToken ct = default);
    Task<ReturnDto> ApproveReturnAsync(Guid id, CancellationToken ct = default);
    Task<ReturnDto> RefundReturnAsync(Guid id, RefundRequest request, CancellationToken ct = default);
    Task<ExceptionDto> CreateExceptionAsync(CreateExceptionRequest request, CancellationToken ct = default);
    Task<ExceptionDto> ResolveExceptionAsync(Guid id, CancellationToken ct = default);
    Task<PagedResult<ExceptionDto>> ListExceptionsAsync(string? status, int page, int pageSize, CancellationToken ct = default);
    Task<WarehouseDto> CreateWarehouseAsync(CreateWarehouseRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<WarehouseDto>> ListWarehousesAsync(CancellationToken ct = default);
}
