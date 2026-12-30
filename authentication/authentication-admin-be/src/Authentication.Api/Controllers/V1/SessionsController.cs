using Authentication.Api.Extensions;
using Authentication.Application.Common.Models;
using Authentication.Application.DTOs;
using Authentication.Application.Features.Sessions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Authentication.Api.Controllers.V1;

[ApiController]
[Authorize]
[Route("api/v1/sessions")]
public sealed class SessionsController(ISessionService sessionService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<SessionDto>>>> List(CancellationToken ct)
    {
        var current = User.FindFirst("sid")?.Value;
        var sessions = await sessionService.ListAsync(User.GetRequiredUserId(), current, ct);
        return Ok(ApiResponse<IReadOnlyList<SessionDto>>.Ok(sessions, traceId: HttpContext.TraceIdentifier));
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> Revoke(Guid id, CancellationToken ct)
    {
        await sessionService.RevokeAsync(User.GetRequiredUserId(), id, ct);
        return Ok(ApiResponse<object>.Ok(new { }, "Session revoked.", HttpContext.TraceIdentifier));
    }
}
