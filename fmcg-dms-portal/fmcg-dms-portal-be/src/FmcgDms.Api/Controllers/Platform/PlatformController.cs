using FmcgDms.Api.Authorization;
using FmcgDms.Application.Common.Models;
using FmcgDms.Application.Modules.Platform;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FmcgDms.Api.Controllers.Platform;

[ApiController]
[Authorize]
[Route("api/v1/platform")]
public sealed class PlatformController(IPlatformService svc, IWmsAdvancedService wms) : ControllerBase
{
    [HttpGet("feature-flags")]
    [RequirePermission("FEATURE_FLAG.VIEW", "FEATURE_FLAG.MANAGE")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<FeatureFlagDto>>>> ListFlags(CancellationToken ct)
        => Ok(ApiResponse<IReadOnlyList<FeatureFlagDto>>.Ok(await svc.ListFlagsAsync(ct)));

    [HttpPost("feature-flags")]
    [RequirePermission("FEATURE_FLAG.MANAGE")]
    public async Task<ActionResult<ApiResponse<FeatureFlagDto>>> UpsertFlag([FromBody] UpsertFlagRequest req, CancellationToken ct)
        => Ok(ApiResponse<FeatureFlagDto>.Ok(await svc.UpsertFlagAsync(req, ct)));

    [HttpGet("notifications")]
    public async Task<ActionResult<ApiResponse<PagedResult<NotificationDto>>>> ListNotif([FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => Ok(ApiResponse<PagedResult<NotificationDto>>.Ok(await svc.ListNotificationsAsync(page, pageSize, ct)));

    [HttpGet("notifications/unread-count")]
    public async Task<ActionResult<ApiResponse<object>>> Unread(CancellationToken ct)
        => Ok(ApiResponse<object>.Ok(new { count = await svc.UnreadCountAsync(ct) }));

    [HttpPost("notifications")]
    public async Task<ActionResult<ApiResponse<NotificationDto>>> CreateNotif([FromBody] CreateNotificationRequest req, CancellationToken ct)
        => Ok(ApiResponse<NotificationDto>.Ok(await svc.CreateNotificationAsync(req, ct)));

    [HttpPost("notifications/{id:guid}/read")]
    public async Task<ActionResult<ApiResponse<object>>> ReadNotif(Guid id, CancellationToken ct)
    {
        await svc.MarkNotificationReadAsync(id, ct);
        return Ok(ApiResponse<object>.Ok(new { read = true }));
    }

    [HttpPost("import/outlets")]
    [RequirePermission("MASTER.IMPORT", "DMS.OUTLET.CREATE")]
    public async Task<ActionResult<ApiResponse<ImportResultDto>>> ImportOutlets([FromBody] CsvBody body, CancellationToken ct)
        => Ok(ApiResponse<ImportResultDto>.Ok(await svc.ImportOutletsCsvAsync(body.Csv ?? "", ct)));

    [HttpPost("import/distributors")]
    [RequirePermission("MASTER.IMPORT", "DMS.DISTRIBUTOR.CREATE")]
    public async Task<ActionResult<ApiResponse<ImportResultDto>>> ImportDist([FromBody] CsvBody body, CancellationToken ct)
        => Ok(ApiResponse<ImportResultDto>.Ok(await svc.ImportDistributorsCsvAsync(body.Csv ?? "", ct)));

    [HttpGet("wms/dashboard")]
    [RequirePermission("WAREHOUSE.REPORT.VIEW", "WAREHOUSE.INVENTORY.VIEW")]
    public async Task<ActionResult<ApiResponse<WmsDashboardDto>>> Dash(CancellationToken ct)
        => Ok(ApiResponse<WmsDashboardDto>.Ok(await wms.DashboardAsync(ct)));

    [HttpGet("wms/cycle-counts")]
    [RequirePermission("WAREHOUSE.CYCLE_COUNT.EXECUTE", "WAREHOUSE.INVENTORY.VIEW")]
    public async Task<ActionResult<ApiResponse<PagedResult<CycleCountDto>>>> ListCc([FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => Ok(ApiResponse<PagedResult<CycleCountDto>>.Ok(await wms.ListCycleCountsAsync(page, pageSize, ct)));

    [HttpPost("wms/cycle-counts")]
    [RequirePermission("WAREHOUSE.CYCLE_COUNT.EXECUTE")]
    public async Task<ActionResult<ApiResponse<CycleCountDto>>> CreateCc([FromBody] CreateCycleCountRequest req, CancellationToken ct)
        => Ok(ApiResponse<CycleCountDto>.Ok(await wms.CreateCycleCountAsync(req, ct)));

    [HttpPost("wms/cycle-counts/{id:guid}/count")]
    [RequirePermission("WAREHOUSE.CYCLE_COUNT.EXECUTE")]
    public async Task<ActionResult<ApiResponse<CycleCountDto>>> EnterCc(Guid id, [FromBody] EnterCountRequest req, CancellationToken ct)
        => Ok(ApiResponse<CycleCountDto>.Ok(await wms.EnterCountAsync(id, req, ct)));

    [HttpPost("wms/cycle-counts/{id:guid}/post")]
    [RequirePermission("WAREHOUSE.CYCLE_COUNT.EXECUTE")]
    public async Task<ActionResult<ApiResponse<CycleCountDto>>> PostCc(Guid id, CancellationToken ct)
        => Ok(ApiResponse<CycleCountDto>.Ok(await wms.PostCycleCountAsync(id, ct)));

    [HttpGet("wms/stock-movements")]
    [RequirePermission("WAREHOUSE.INVENTORY.VIEW")]
    public async Task<ActionResult<ApiResponse<PagedResult<StockMovementDto>>>> Moves([FromQuery] Guid? warehouseId, [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => Ok(ApiResponse<PagedResult<StockMovementDto>>.Ok(await wms.ListMovementsAsync(warehouseId, page, pageSize, ct)));

    [HttpGet("warehouse-links")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<WarehouseLinkDto>>>> Links(CancellationToken ct)
        => Ok(ApiResponse<IReadOnlyList<WarehouseLinkDto>>.Ok(await wms.ListLinksAsync(ct)));

    [HttpPost("warehouse-links")]
    [RequirePermission("WAREHOUSE.WAREHOUSE.MANAGE", "OMS.FULFILLMENT.MANAGE")]
    public async Task<ActionResult<ApiResponse<WarehouseLinkDto>>> Link([FromBody] CreateWarehouseLinkRequest req, CancellationToken ct)
        => Ok(ApiResponse<WarehouseLinkDto>.Ok(await wms.LinkWarehousesAsync(req, ct)));
}

public sealed record CsvBody(string? Csv);
