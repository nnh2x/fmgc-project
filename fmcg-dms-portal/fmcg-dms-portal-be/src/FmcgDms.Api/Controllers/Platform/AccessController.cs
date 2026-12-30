using FmcgDms.Application.Common.Models;
using FmcgDms.Application.DTOs;
using FmcgDms.Application.Modules.Platform.Access;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FmcgDms.Api.Controllers.Platform;

[ApiController]
[Authorize]
[Route("api/v1/dms/me")]
public sealed class AccessController(IAccessContextService access) : ControllerBase
{
    [HttpGet("access-context")]
    public async Task<ActionResult<ApiResponse<AccessContextDto>>> GetAccessContext(CancellationToken ct)
    {
        var dto = await access.GetAsync(ct);
        return Ok(ApiResponse<AccessContextDto>.Ok(dto));
    }
}
