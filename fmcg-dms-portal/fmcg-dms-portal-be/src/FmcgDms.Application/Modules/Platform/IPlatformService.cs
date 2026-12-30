using FmcgDms.Application.Common.Models;

namespace FmcgDms.Application.Modules.Platform;

public sealed record FeatureFlagDto(Guid Id, string FlagKey, bool Enabled, string? Description);
public sealed record UpsertFlagRequest(string FlagKey, bool Enabled, string? Description);
public sealed record NotificationDto(Guid Id, string Type, string Title, string? Body, string? Link, bool IsRead, DateTime CreatedAtUtc);
public sealed record CreateNotificationRequest(Guid UserId, string Type, string Title, string? Body, string? Link);
public sealed record CycleCountDto(Guid Id, Guid WarehouseId, string DocumentNo, string Sku, decimal SystemQty, decimal? CountedQty, string Status, string? WarehouseName = null);
public sealed record CreateCycleCountRequest(Guid WarehouseId, string DocumentNo, string Sku);
public sealed record EnterCountRequest(decimal CountedQty);
public sealed record StockMovementDto(Guid Id, Guid WarehouseId, string Sku, string MovementType, decimal Quantity, string? Reference, string? Reason, DateTime CreatedAtUtc, string? WarehouseName = null);
public sealed record WarehouseLinkDto(Guid Id, Guid OmsWarehouseId, Guid WmsWarehouseId, string? OmsWarehouseName = null, string? WmsWarehouseName = null);
public sealed record CreateWarehouseLinkRequest(Guid OmsWarehouseId, Guid WmsWarehouseId);
public sealed record ImportResultDto(int Success, int Failed, IReadOnlyList<string> Errors);
public sealed record WmsDashboardDto(int WarehouseCount, int DraftGr, int PendingTransfer, int LowStockSku, decimal TotalOnHand);

public interface IPlatformService
{
    Task<IReadOnlyList<FeatureFlagDto>> ListFlagsAsync(CancellationToken ct = default);
    Task<FeatureFlagDto> UpsertFlagAsync(UpsertFlagRequest r, CancellationToken ct = default);
    Task<bool> IsEnabledAsync(string flagKey, CancellationToken ct = default);
    Task<PagedResult<NotificationDto>> ListNotificationsAsync(int page, int pageSize, CancellationToken ct = default);
    Task<NotificationDto> CreateNotificationAsync(CreateNotificationRequest r, CancellationToken ct = default);
    Task MarkNotificationReadAsync(Guid id, CancellationToken ct = default);
    Task<int> UnreadCountAsync(CancellationToken ct = default);
    Task<ImportResultDto> ImportOutletsCsvAsync(string csv, CancellationToken ct = default);
    Task<ImportResultDto> ImportDistributorsCsvAsync(string csv, CancellationToken ct = default);
}

public interface IWmsAdvancedService
{
    Task<PagedResult<CycleCountDto>> ListCycleCountsAsync(int page, int pageSize, CancellationToken ct = default);
    Task<CycleCountDto> CreateCycleCountAsync(CreateCycleCountRequest r, CancellationToken ct = default);
    Task<CycleCountDto> EnterCountAsync(Guid id, EnterCountRequest r, CancellationToken ct = default);
    Task<CycleCountDto> PostCycleCountAsync(Guid id, CancellationToken ct = default);
    Task<PagedResult<StockMovementDto>> ListMovementsAsync(Guid? warehouseId, int page, int pageSize, CancellationToken ct = default);
    Task<WmsDashboardDto> DashboardAsync(CancellationToken ct = default);
    Task<WarehouseLinkDto> LinkWarehousesAsync(CreateWarehouseLinkRequest r, CancellationToken ct = default);
    Task<IReadOnlyList<WarehouseLinkDto>> ListLinksAsync(CancellationToken ct = default);
}
