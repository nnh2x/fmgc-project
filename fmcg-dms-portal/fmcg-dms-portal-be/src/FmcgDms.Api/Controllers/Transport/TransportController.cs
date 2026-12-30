using FmcgDms.Api.Authorization;
using FmcgDms.Application.Common.Models;
using FmcgDms.Application.Modules.Oms;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FmcgDms.Api.Controllers.Transport;

/// <summary>
/// Transport TMS (vận tải) — tách khỏi Trade Marketing.
/// Phase 1: reuse OMS shipment list + carrier registry stub.
/// </summary>
[ApiController]
[Authorize]
[Route("api/v1/transport")]
public sealed class TransportController(IOmsService oms) : ControllerBase
{
    [HttpGet("shipments")]
    [RequirePermission("OMS.SHIPPING.MANAGE", "OMS.ORDER.VIEW", "TRANSPORT.SHIPMENT.VIEW")]
    public async Task<ActionResult<ApiResponse<PagedResult<ShipmentDto>>>> ListShipments(
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => Ok(ApiResponse<PagedResult<ShipmentDto>>.Ok(await oms.ListShipmentsAsync(page, pageSize, ct)));

    [HttpGet("carriers")]
    [RequirePermission("OMS.SHIPPING.MANAGE", "TRANSPORT.CARRIER.VIEW")]
    public ActionResult<ApiResponse<IReadOnlyList<object>>> ListCarriers()
        => Ok(ApiResponse<IReadOnlyList<object>>.Ok(new object[]
        {
            new { code = "GHN", name = "Giao Hàng Nhanh", active = true },
            new { code = "GHTK", name = "Giao Hàng Tiết Kiệm", active = true },
            new { code = "VTP", name = "Viettel Post", active = true },
            new { code = "JNT", name = "J&T Express", active = true },
            new { code = "SELF", name = "Đội xe nội bộ", active = true },
        }));
}
