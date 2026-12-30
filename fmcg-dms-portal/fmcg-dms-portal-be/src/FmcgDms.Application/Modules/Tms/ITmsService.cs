
using FmcgDms.Application.Common.Models;

namespace FmcgDms.Application.Modules.Tms;

public sealed record CampaignDto(Guid Id, string Code, string Name, string? Brand, string Status, decimal Budget, decimal Spent, DateTime StartDateUtc, DateTime EndDateUtc);
public sealed record CreateCampaignRequest(string Code, string Name, DateTime StartDateUtc, DateTime EndDateUtc, decimal Budget, string? Brand, string? Objective);
public sealed record PromotionDto(Guid Id, string Code, string Name, string Mechanism, decimal? Value, string Status, int UsageCount);
public sealed record CreatePromotionRequest(string Code, string Name, string Mechanism, DateTime StartDateUtc, DateTime EndDateUtc, decimal? Value, Guid? CampaignId);
public sealed record BudgetDto(Guid Id, string Period, string Category, decimal ApprovedBudget, decimal Committed, decimal Actual, decimal Available);
public sealed record CreateBudgetRequest(string Period, decimal ApprovedBudget, string Category = "GENERAL");
public sealed record BudgetAmountRequest(decimal Amount);
public sealed record PosmDto(Guid Id, string Code, string Name, string? Type, decimal UnitCost, int OnHandQty);
public sealed record CreatePosmRequest(string Code, string Name, decimal UnitCost, string? Type, int OnHandQty = 0);
public sealed record AdjustPosmRequest(int Delta);
public sealed record ClaimDto(Guid Id, string ClaimNumber, string CostType, decimal Amount, string Status, Guid? CampaignId, string? CampaignName = null);
public sealed record CreateClaimRequest(string ClaimNumber, string CostType, decimal Amount, Guid? CampaignId, string? Notes);
public sealed record ExecutionDto(Guid Id, string Title, Guid AssigneeUserId, string Status, int? ComplianceScore, Guid? CampaignId, string? CampaignName = null);
public sealed record CreateExecutionRequest(string Title, Guid AssigneeUserId, Guid? CampaignId, Guid? OutletId, string? ChecklistJson);
public sealed record SubmitExecutionRequest(int? ComplianceScore, string? Notes);

public interface ITmsService
{
    Task<PagedResult<CampaignDto>> ListCampaignsAsync(int page, int pageSize, CancellationToken ct = default);
    Task<CampaignDto> CreateCampaignAsync(CreateCampaignRequest r, CancellationToken ct = default);
    Task<CampaignDto> SubmitCampaignAsync(Guid id, CancellationToken ct = default);
    Task<CampaignDto> ApproveCampaignAsync(Guid id, CancellationToken ct = default);
    Task<CampaignDto> PublishCampaignAsync(Guid id, CancellationToken ct = default);
    Task<PagedResult<PromotionDto>> ListPromotionsAsync(int page, int pageSize, CancellationToken ct = default);
    Task<PromotionDto> CreatePromotionAsync(CreatePromotionRequest r, CancellationToken ct = default);
    Task<PromotionDto> ActivatePromotionAsync(Guid id, CancellationToken ct = default);
    Task<PagedResult<BudgetDto>> ListBudgetsAsync(int page, int pageSize, CancellationToken ct = default);
    Task<BudgetDto> CreateBudgetAsync(CreateBudgetRequest r, CancellationToken ct = default);
    Task<BudgetDto> CommitBudgetAsync(Guid id, BudgetAmountRequest r, CancellationToken ct = default);
    Task<BudgetDto> PostBudgetActualAsync(Guid id, BudgetAmountRequest r, CancellationToken ct = default);
    Task<PosmDto> CreatePosmAsync(CreatePosmRequest r, CancellationToken ct = default);
    Task<IReadOnlyList<PosmDto>> ListPosmAsync(CancellationToken ct = default);
    Task<PagedResult<PosmDto>> ListPosmPagedAsync(int page, int pageSize, CancellationToken ct = default);
    Task<PosmDto> AdjustPosmAsync(Guid id, AdjustPosmRequest r, CancellationToken ct = default);
    Task<PagedResult<ClaimDto>> ListClaimsAsync(int page, int pageSize, CancellationToken ct = default);
    Task<ClaimDto> CreateClaimAsync(CreateClaimRequest r, CancellationToken ct = default);
    Task<ClaimDto> SubmitClaimAsync(Guid id, CancellationToken ct = default);
    Task<ClaimDto> ApproveClaimAsync(Guid id, CancellationToken ct = default);
    Task<PagedResult<ExecutionDto>> ListExecutionsAsync(int page, int pageSize, CancellationToken ct = default);
    Task<ExecutionDto> CreateExecutionAsync(CreateExecutionRequest r, CancellationToken ct = default);
    Task<ExecutionDto> SubmitExecutionAsync(Guid id, SubmitExecutionRequest r, CancellationToken ct = default);
}
