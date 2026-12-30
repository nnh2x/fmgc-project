using FmcgDms.Api.Authorization;
using FmcgDms.Application.Common.Models;
using FmcgDms.Application.Modules.Tms;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FmcgDms.Api.Controllers.Tms;

[ApiController]
[Authorize]
[Route("api/v1/tms")]
public sealed class TmsController(ITmsService svc) : ControllerBase
{
    [HttpGet("campaigns")]
    [RequirePermission("TRADE.CAMPAIGN.VIEW")]
    public async Task<ActionResult<ApiResponse<PagedResult<CampaignDto>>>> ListCampaigns([FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => Ok(ApiResponse<PagedResult<CampaignDto>>.Ok(await svc.ListCampaignsAsync(page, pageSize, ct)));

    [HttpPost("campaigns")]
    [RequirePermission("TRADE.CAMPAIGN.CREATE")]
    public async Task<ActionResult<ApiResponse<CampaignDto>>> CreateCampaign([FromBody] CreateCampaignRequest req, CancellationToken ct)
        => Ok(ApiResponse<CampaignDto>.Ok(await svc.CreateCampaignAsync(req, ct)));

    [HttpPost("campaigns/{id:guid}/submit")]
    [RequirePermission("TRADE.CAMPAIGN.SUBMIT")]
    public async Task<ActionResult<ApiResponse<CampaignDto>>> SubmitCampaign(Guid id, CancellationToken ct)
        => Ok(ApiResponse<CampaignDto>.Ok(await svc.SubmitCampaignAsync(id, ct)));

    [HttpPost("campaigns/{id:guid}/approve")]
    [RequirePermission("TRADE.CAMPAIGN.APPROVE")]
    public async Task<ActionResult<ApiResponse<CampaignDto>>> ApproveCampaign(Guid id, CancellationToken ct)
        => Ok(ApiResponse<CampaignDto>.Ok(await svc.ApproveCampaignAsync(id, ct)));

    [HttpPost("campaigns/{id:guid}/publish")]
    [RequirePermission("TRADE.CAMPAIGN.PUBLISH")]
    public async Task<ActionResult<ApiResponse<CampaignDto>>> PublishCampaign(Guid id, CancellationToken ct)
        => Ok(ApiResponse<CampaignDto>.Ok(await svc.PublishCampaignAsync(id, ct)));

    [HttpGet("promotions")]
    [RequirePermission("TRADE.PROMOTION.VIEW", "TRADE.PROMOTION.MANAGE")]
    public async Task<ActionResult<ApiResponse<PagedResult<PromotionDto>>>> ListPromos([FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => Ok(ApiResponse<PagedResult<PromotionDto>>.Ok(await svc.ListPromotionsAsync(page, pageSize, ct)));

    [HttpPost("promotions")]
    [RequirePermission("TRADE.PROMOTION.MANAGE")]
    public async Task<ActionResult<ApiResponse<PromotionDto>>> CreatePromo([FromBody] CreatePromotionRequest req, CancellationToken ct)
        => Ok(ApiResponse<PromotionDto>.Ok(await svc.CreatePromotionAsync(req, ct)));

    [HttpPost("promotions/{id:guid}/activate")]
    [RequirePermission("TRADE.PROMOTION.APPROVE", "TRADE.PROMOTION.MANAGE")]
    public async Task<ActionResult<ApiResponse<PromotionDto>>> ActivatePromo(Guid id, CancellationToken ct)
        => Ok(ApiResponse<PromotionDto>.Ok(await svc.ActivatePromotionAsync(id, ct)));

    [HttpGet("budgets")]
    [RequirePermission("TRADE.BUDGET.VIEW")]
    public async Task<ActionResult<ApiResponse<PagedResult<BudgetDto>>>> ListBudgets([FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => Ok(ApiResponse<PagedResult<BudgetDto>>.Ok(await svc.ListBudgetsAsync(page, pageSize, ct)));

    [HttpPost("budgets")]
    [RequirePermission("TRADE.BUDGET.MANAGE")]
    public async Task<ActionResult<ApiResponse<BudgetDto>>> CreateBudget([FromBody] CreateBudgetRequest req, CancellationToken ct)
        => Ok(ApiResponse<BudgetDto>.Ok(await svc.CreateBudgetAsync(req, ct)));

    [HttpGet("posm")]
    [RequirePermission("TRADE.POSM.VIEW", "TRADE.POSM.MANAGE")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<PosmDto>>>> ListPosm(CancellationToken ct)
        => Ok(ApiResponse<IReadOnlyList<PosmDto>>.Ok(await svc.ListPosmAsync(ct)));

    [HttpPost("posm")]
    [RequirePermission("TRADE.POSM.MANAGE")]
    public async Task<ActionResult<ApiResponse<PosmDto>>> CreatePosm([FromBody] CreatePosmRequest req, CancellationToken ct)
        => Ok(ApiResponse<PosmDto>.Ok(await svc.CreatePosmAsync(req, ct)));

    [HttpPost("claims")]
    [RequirePermission("TRADE.CLAIM.CREATE")]
    public async Task<ActionResult<ApiResponse<ClaimDto>>> CreateClaim([FromBody] CreateClaimRequest req, CancellationToken ct)
        => Ok(ApiResponse<ClaimDto>.Ok(await svc.CreateClaimAsync(req, ct)));

    [HttpPost("claims/{id:guid}/submit")]
    [RequirePermission("TRADE.CLAIM.CREATE")]
    public async Task<ActionResult<ApiResponse<ClaimDto>>> SubmitClaim(Guid id, CancellationToken ct)
        => Ok(ApiResponse<ClaimDto>.Ok(await svc.SubmitClaimAsync(id, ct)));

    [HttpPost("claims/{id:guid}/approve")]
    [RequirePermission("TRADE.CLAIM.APPROVE")]
    public async Task<ActionResult<ApiResponse<ClaimDto>>> ApproveClaim(Guid id, CancellationToken ct)
        => Ok(ApiResponse<ClaimDto>.Ok(await svc.ApproveClaimAsync(id, ct)));

    [HttpPost("executions")]
    [RequirePermission("TRADE.EXECUTION.VIEW", "TRADE.EXECUTION.SUBMIT")]
    public async Task<ActionResult<ApiResponse<ExecutionDto>>> CreateExec([FromBody] CreateExecutionRequest req, CancellationToken ct)
        => Ok(ApiResponse<ExecutionDto>.Ok(await svc.CreateExecutionAsync(req, ct)));

    [HttpPost("executions/{id:guid}/submit")]
    [RequirePermission("TRADE.EXECUTION.SUBMIT")]
    public async Task<ActionResult<ApiResponse<ExecutionDto>>> SubmitExec(Guid id, [FromBody] SubmitExecutionRequest req, CancellationToken ct)
        => Ok(ApiResponse<ExecutionDto>.Ok(await svc.SubmitExecutionAsync(id, req, ct)));
}
