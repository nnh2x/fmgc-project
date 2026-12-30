using FmcgDms.Application.Common.Models;
using FmcgDms.Domain.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FmcgDms.Api.Controllers.Platform;

[ApiController]
[Authorize]
[Route("api/v1/dms/permissions")]
public sealed class PermissionsController : ControllerBase
{
    [HttpGet]
    public ActionResult<ApiResponse<IReadOnlyList<string>>> Catalog()
        => Ok(ApiResponse<IReadOnlyList<string>>.Ok(DmsPermissionCatalog.All));
}
