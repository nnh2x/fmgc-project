using FluentValidation;
using Authentication.Api.Authorization;
using Authentication.Api.Extensions;
using Authentication.Application.Common.Models;
using Authentication.Application.DTOs;
using Authentication.Application.Features.Tenants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Authentication.Api.Controllers.V1;

[ApiController]
[Authorize]
[Route("api/v1/tenants")]
public sealed class TenantsController(
    ITenantService tenantService,
    IValidator<CreateTenantRequest> createValidator,
    IValidator<InviteMemberRequest> inviteValidator) : ControllerBase
{
    [HttpGet]
    [RequirePermission("AUTHENTICATION.ADMIN.FULL")]
    public async Task<ActionResult<ApiResponse<PagedResult<TenantDto>>>> List(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? search = null,
        CancellationToken ct = default)
    {
        var result = await tenantService.ListAsync(page, pageSize, search, ct);
        return Ok(ApiResponse<PagedResult<TenantDto>>.Ok(result, traceId: HttpContext.TraceIdentifier));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<TenantDto>>> Create([FromBody] CreateTenantRequest request, CancellationToken ct)
    {
        await createValidator.ValidateAndThrowAsync(request, ct);
        var tenant = await tenantService.CreateAsync(request, User.GetRequiredUserId(), ct);
        return CreatedAtAction(nameof(GetById), new { id = tenant.Id }, ApiResponse<TenantDto>.Ok(tenant, traceId: HttpContext.TraceIdentifier));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<TenantDto>>> GetById(Guid id, CancellationToken ct)
    {
        var tenant = await tenantService.GetAsync(id, ct);
        return Ok(ApiResponse<TenantDto>.Ok(tenant, traceId: HttpContext.TraceIdentifier));
    }

    [HttpPut("{id:guid}")]
    [RequirePermission("TENANT.SETTINGS.UPDATE")]
    public async Task<ActionResult<ApiResponse<TenantDto>>> Update(Guid id, [FromBody] UpdateTenantRequest request, CancellationToken ct)
    {
        var tenant = await tenantService.UpdateAsync(id, request, User.GetRequiredUserId(), ct);
        return Ok(ApiResponse<TenantDto>.Ok(tenant, traceId: HttpContext.TraceIdentifier));
    }

    [HttpGet("{id:guid}/members")]
    [RequirePermission("TENANT.MEMBER.READ")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<MemberDto>>>> Members(Guid id, CancellationToken ct)
    {
        var members = await tenantService.GetMembersAsync(id, ct);
        return Ok(ApiResponse<IReadOnlyList<MemberDto>>.Ok(members, traceId: HttpContext.TraceIdentifier));
    }

    [HttpPost("{id:guid}/invitations")]
    [RequirePermission("TENANT.MEMBER.INVITE")]
    public async Task<ActionResult<ApiResponse<InvitationDto>>> Invite(Guid id, [FromBody] InviteMemberRequest request, CancellationToken ct)
    {
        await inviteValidator.ValidateAndThrowAsync(request, ct);
        var invitation = await tenantService.InviteAsync(id, request, User.GetRequiredUserId(), ct);
        return Ok(ApiResponse<InvitationDto>.Ok(invitation, traceId: HttpContext.TraceIdentifier));
    }

    [HttpPost("invitations/accept")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<object>>> AcceptInvitation([FromBody] AcceptInvitationRequest request, CancellationToken ct)
    {
        Guid? userId = User.Identity?.IsAuthenticated == true ? User.GetRequiredUserId() : null;
        await tenantService.AcceptInvitationAsync(request, userId, HttpContext.GetClientIp(), ct);
        return Ok(ApiResponse<object>.Ok(new { }, "Invitation accepted.", HttpContext.TraceIdentifier));
    }

    [HttpDelete("{id:guid}/members/{membershipId:guid}")]
    [RequirePermission("TENANT.MEMBER.DELETE")]
    public async Task<ActionResult<ApiResponse<object>>> RemoveMember(Guid id, Guid membershipId, CancellationToken ct)
    {
        await tenantService.RemoveMemberAsync(id, membershipId, User.GetRequiredUserId(), ct);
        return Ok(ApiResponse<object>.Ok(new { }, "Member removed.", HttpContext.TraceIdentifier));
    }

    [HttpPost("{id:guid}/members/{membershipId:guid}/suspend")]
    [RequirePermission("TENANT.MEMBER.SUSPEND")]
    public async Task<ActionResult<ApiResponse<object>>> SuspendMember(Guid id, Guid membershipId, CancellationToken ct)
    {
        await tenantService.SuspendMemberAsync(id, membershipId, User.GetRequiredUserId(), ct);
        return Ok(ApiResponse<object>.Ok(new { }, "Member suspended.", HttpContext.TraceIdentifier));
    }
}
