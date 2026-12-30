
using FmcgDms.Application.Common.Models;

namespace FmcgDms.Application.Modules.Wms;

public sealed record WarehouseDto(Guid Id, string Code, string Name, string? Address);
public sealed record CreateWarehouseRequest(string Code, string Name, string? Address);
public sealed record LocationDto(Guid Id, Guid WarehouseId, string Code, string Type, string? WarehouseName = null);
public sealed record CreateLocationRequest(Guid WarehouseId, string Code, string Type = "STORAGE");
public sealed record StockDto(Guid Id, Guid WarehouseId, string Sku, string ProductName, decimal OnHand, decimal Reserved, decimal Available, string? Lot, string? WarehouseName = null);
public sealed record UpsertStockRequest(Guid WarehouseId, string Sku, string ProductName, decimal OnHand, Guid? LocationId, string? Lot);
public sealed record ReceiptDto(Guid Id, Guid WarehouseId, string DocumentNo, string Sku, decimal Quantity, string Status, string? WarehouseName = null);
public sealed record CreateReceiptRequest(Guid WarehouseId, string DocumentNo, string Sku, decimal Quantity, string? Lot, string? ProductName);
public sealed record TransferDto(Guid Id, Guid FromWarehouseId, Guid ToWarehouseId, string DocumentNo, string Sku, decimal Quantity, string Status,
    string? FromWarehouseName = null, string? ToWarehouseName = null);
public sealed record CreateTransferRequest(Guid FromWarehouseId, Guid ToWarehouseId, string DocumentNo, string Sku, decimal Quantity);

public interface IWmsService
{
    Task<WarehouseDto> CreateWarehouseAsync(CreateWarehouseRequest r, CancellationToken ct = default);
    Task<IReadOnlyList<WarehouseDto>> ListWarehousesAsync(CancellationToken ct = default);
    Task<LocationDto> CreateLocationAsync(CreateLocationRequest r, CancellationToken ct = default);
    Task<PagedResult<LocationDto>> ListLocationsAsync(Guid? warehouseId, int page, int pageSize, CancellationToken ct = default);
    Task<StockDto> UpsertStockAsync(UpsertStockRequest r, CancellationToken ct = default);
    Task<PagedResult<StockDto>> ListStockAsync(Guid? warehouseId, int page, int pageSize, CancellationToken ct = default);
    Task<PagedResult<ReceiptDto>> ListReceiptsAsync(int page, int pageSize, CancellationToken ct = default);
    Task<ReceiptDto> CreateReceiptAsync(CreateReceiptRequest r, CancellationToken ct = default);
    Task<ReceiptDto> ConfirmReceiptAsync(Guid id, CancellationToken ct = default);
    Task<PagedResult<TransferDto>> ListTransfersAsync(int page, int pageSize, CancellationToken ct = default);
    Task<TransferDto> CreateTransferAsync(CreateTransferRequest r, CancellationToken ct = default);
    Task<TransferDto> ApproveTransferAsync(Guid id, CancellationToken ct = default);
}
