using FmcgDms.Application.Authorization;
using FmcgDms.Application.Common.Models;
using FmcgDms.Application.Interfaces;
using FmcgDms.Application.Modules.Tms;
using FmcgDms.Domain.Entities;
using FmcgDms.Domain.Exceptions;
using FmcgDms.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FmcgDms.Infrastructure.Modules.Tms;

public sealed class TmsService(DmsDbContext db, IAuthorizationGuard guard, ICurrentUser user) : ITmsService
{

    public async Task<PagedResult<CampaignDto>> ListCampaignsAsync(int page, int pageSize, CancellationToken ct = default)
    {
        guard.RequirePermission("TRADE.CAMPAIGN.VIEW");
        var tid = guard.RequireTenantId();
        page = Math.Max(1,page); pageSize = Math.Clamp(pageSize,1,100);
        var q = db.TwsCampaigns.AsNoTracking().Where(x => x.TenantId == tid);
        var total = await q.LongCountAsync(ct);
        var items = await q.OrderByDescending(x => x.CreatedAtUtc).Skip((page-1)*pageSize).Take(pageSize).ToListAsync(ct);
        return new PagedResult<CampaignDto> { Items = items.Select(MapC).ToList(), Page = page, PageSize = pageSize, TotalCount = total };
    }
    public async Task<CampaignDto> CreateCampaignAsync(CreateCampaignRequest r, CancellationToken ct = default)
    {
        guard.RequirePermission("TRADE.CAMPAIGN.CREATE");
        var c = Campaign.Create(guard.RequireTenantId(), r.Code, r.Name, r.StartDateUtc, r.EndDateUtc, r.Budget, r.Brand, r.Objective, user.UserId, user.UserId);
        db.TwsCampaigns.Add(c); await db.SaveChangesAsync(ct); return MapC(c);
    }
    public async Task<CampaignDto> SubmitCampaignAsync(Guid id, CancellationToken ct = default)
    { guard.RequirePermission("TRADE.CAMPAIGN.SUBMIT"); var c = await LoadC(id, ct); c.Submit(guard.RequireUserId()); await db.SaveChangesAsync(ct); return MapC(c); }
    public async Task<CampaignDto> ApproveCampaignAsync(Guid id, CancellationToken ct = default)
    { guard.RequirePermission("TRADE.CAMPAIGN.APPROVE"); var c = await LoadC(id, ct); c.Approve(guard.RequireUserId()); await db.SaveChangesAsync(ct); return MapC(c); }
    public async Task<CampaignDto> PublishCampaignAsync(Guid id, CancellationToken ct = default)
    { guard.RequirePermission("TRADE.CAMPAIGN.PUBLISH"); var c = await LoadC(id, ct); c.Publish(guard.RequireUserId()); await db.SaveChangesAsync(ct); return MapC(c); }

    public async Task<PagedResult<PromotionDto>> ListPromotionsAsync(int page, int pageSize, CancellationToken ct = default)
    {
        guard.RequirePermission("TRADE.PROMOTION.VIEW","TRADE.PROMOTION.MANAGE");
        var tid = guard.RequireTenantId(); page=Math.Max(1,page); pageSize=Math.Clamp(pageSize,1,100);
        var q = db.TwsPromotions.AsNoTracking().Where(x => x.TenantId==tid);
        var total = await q.LongCountAsync(ct);
        var items = await q.OrderByDescending(x => x.CreatedAtUtc).Skip((page-1)*pageSize).Take(pageSize).ToListAsync(ct);
        return new PagedResult<PromotionDto>{ Items=items.Select(MapP).ToList(), Page=page, PageSize=pageSize, TotalCount=total };
    }
    public async Task<PromotionDto> CreatePromotionAsync(CreatePromotionRequest r, CancellationToken ct = default)
    {
        guard.RequirePermission("TRADE.PROMOTION.MANAGE");
        var p = Promotion.Create(guard.RequireTenantId(), r.Code, r.Name, r.Mechanism, r.StartDateUtc, r.EndDateUtc, r.Value, r.CampaignId, user.UserId);
        db.TwsPromotions.Add(p); await db.SaveChangesAsync(ct); return MapP(p);
    }
    public async Task<PromotionDto> ActivatePromotionAsync(Guid id, CancellationToken ct = default)
    {
        guard.RequirePermission("TRADE.PROMOTION.APPROVE","TRADE.PROMOTION.MANAGE");
        var tid = guard.RequireTenantId();
        var p = await db.TwsPromotions.FirstOrDefaultAsync(x => x.TenantId==tid && x.Id==id, ct) ?? throw new NotFoundException("Promotion", id);
        p.Activate(guard.RequireUserId()); await db.SaveChangesAsync(ct); return MapP(p);
    }

    public async Task<PagedResult<BudgetDto>> ListBudgetsAsync(int page, int pageSize, CancellationToken ct = default)
    {
        guard.RequirePermission("TRADE.BUDGET.VIEW");
        var tid = guard.RequireTenantId(); page=Math.Max(1,page); pageSize=Math.Clamp(pageSize,1,100);
        var q = db.TwsBudgets.AsNoTracking().Where(x => x.TenantId==tid);
        var total = await q.LongCountAsync(ct);
        var items = await q.OrderByDescending(x => x.Period).Skip((page-1)*pageSize).Take(pageSize).ToListAsync(ct);
        return new PagedResult<BudgetDto>{ Items=items.Select(MapB).ToList(), Page=page, PageSize=pageSize, TotalCount=total };
    }

    public async Task<BudgetDto> CommitBudgetAsync(Guid id, BudgetAmountRequest r, CancellationToken ct = default)
    {
        guard.RequirePermission("TRADE.BUDGET.MANAGE", "TRADE.BUDGET.APPROVE");
        var tid = guard.RequireTenantId();
        var b = await db.TwsBudgets.FirstOrDefaultAsync(x => x.TenantId == tid && x.Id == id, ct) ?? throw new NotFoundException("Budget", id);
        b.Commit(r.Amount, guard.RequireUserId());
        await db.SaveChangesAsync(ct);
        return MapB(b);
    }
    public async Task<BudgetDto> PostBudgetActualAsync(Guid id, BudgetAmountRequest r, CancellationToken ct = default)
    {
        guard.RequirePermission("TRADE.BUDGET.MANAGE");
        var tid = guard.RequireTenantId();
        var b = await db.TwsBudgets.FirstOrDefaultAsync(x => x.TenantId == tid && x.Id == id, ct) ?? throw new NotFoundException("Budget", id);
        b.PostActual(r.Amount, guard.RequireUserId());
        await db.SaveChangesAsync(ct);
        return MapB(b);
    }
    public async Task<PagedResult<PosmDto>> ListPosmPagedAsync(int page, int pageSize, CancellationToken ct = default)
    {
        guard.RequirePermission("TRADE.POSM.VIEW", "TRADE.POSM.MANAGE");
        var tid = guard.RequireTenantId(); page = Math.Max(1, page); pageSize = Math.Clamp(pageSize, 1, 100);
        var q = db.TwsPosmItems.AsNoTracking().Where(x => x.TenantId == tid);
        var total = await q.LongCountAsync(ct);
        var items = await q.OrderBy(x => x.Code).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        return new PagedResult<PosmDto> { Items = items.Select(MapPosm).ToList(), Page = page, PageSize = pageSize, TotalCount = total };
    }
    public async Task<PosmDto> AdjustPosmAsync(Guid id, AdjustPosmRequest r, CancellationToken ct = default)
    {
        guard.RequirePermission("TRADE.POSM.MANAGE");
        var tid = guard.RequireTenantId();
        var p = await db.TwsPosmItems.FirstOrDefaultAsync(x => x.TenantId == tid && x.Id == id, ct) ?? throw new NotFoundException("POSM", id);
        p.Adjust(r.Delta, guard.RequireUserId());
        await db.SaveChangesAsync(ct);
        return MapPosm(p);
    }

    public async Task<BudgetDto> CreateBudgetAsync(CreateBudgetRequest r, CancellationToken ct = default)
    {
        guard.RequirePermission("TRADE.BUDGET.MANAGE");
        var b = TradeBudget.Create(guard.RequireTenantId(), r.Period, r.ApprovedBudget, r.Category, user.UserId);
        db.TwsBudgets.Add(b); await db.SaveChangesAsync(ct); return MapB(b);
    }

    public async Task<PosmDto> CreatePosmAsync(CreatePosmRequest r, CancellationToken ct = default)
    {
        guard.RequirePermission("TRADE.POSM.MANAGE");
        var p = PosmItem.Create(guard.RequireTenantId(), r.Code, r.Name, r.UnitCost, r.Type, r.OnHandQty, user.UserId);
        db.TwsPosmItems.Add(p); await db.SaveChangesAsync(ct); return MapPosm(p);
    }
    public async Task<IReadOnlyList<PosmDto>> ListPosmAsync(CancellationToken ct = default)
    {
        guard.RequirePermission("TRADE.POSM.VIEW","TRADE.POSM.MANAGE");
        var tid = guard.RequireTenantId();
        var items = await db.TwsPosmItems.AsNoTracking().Where(x => x.TenantId==tid).OrderBy(x => x.Code).ToListAsync(ct);
        return items.Select(MapPosm).ToList();
    }


    public async Task<PagedResult<ClaimDto>> ListClaimsAsync(int page, int pageSize, CancellationToken ct = default)
    {
        guard.RequirePermission("TRADE.CLAIM.CREATE", "TRADE.CLAIM.APPROVE", "TRADE.CAMPAIGN.VIEW");
        var tid = guard.RequireTenantId(); page = Math.Max(1, page); pageSize = Math.Clamp(pageSize, 1, 100);
        var q = db.TwsClaims.AsNoTracking().Where(x => x.TenantId == tid);
        var total = await q.LongCountAsync(ct);
        var items = await q.OrderByDescending(x => x.CreatedAtUtc).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        var camps = await CampLabels(guard.RequireTenantId(), items.Select(x => x.CampaignId), ct);
        return new PagedResult<ClaimDto> { Items = items.Select(x => MapCl(x, camps)).ToList(), Page = page, PageSize = pageSize, TotalCount = total };
    }

    public async Task<PagedResult<ExecutionDto>> ListExecutionsAsync(int page, int pageSize, CancellationToken ct = default)
    {
        guard.RequirePermission("TRADE.EXECUTION.VIEW", "TRADE.EXECUTION.SUBMIT");
        var tid = guard.RequireTenantId(); page = Math.Max(1, page); pageSize = Math.Clamp(pageSize, 1, 100);
        var q = db.TwsExecutionTasks.AsNoTracking().Where(x => x.TenantId == tid);
        var total = await q.LongCountAsync(ct);
        var items = await q.OrderByDescending(x => x.CreatedAtUtc).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        var camps = await CampLabels(guard.RequireTenantId(), items.Select(x => x.CampaignId), ct);
        return new PagedResult<ExecutionDto> { Items = items.Select(x => MapEx(x, camps)).ToList(), Page = page, PageSize = pageSize, TotalCount = total };
    }

    public async Task<ClaimDto> CreateClaimAsync(CreateClaimRequest r, CancellationToken ct = default)
    {
        guard.RequirePermission("TRADE.CLAIM.CREATE");
        var c = TradeClaim.Create(guard.RequireTenantId(), r.ClaimNumber, r.CostType, r.Amount, r.CampaignId, r.Notes, user.UserId);
        db.TwsClaims.Add(c); await db.SaveChangesAsync(ct); return MapCl(c);
    }
    public async Task<ClaimDto> SubmitClaimAsync(Guid id, CancellationToken ct = default)
    { guard.RequirePermission("TRADE.CLAIM.CREATE"); var c = await LoadCl(id, ct); c.Submit(guard.RequireUserId()); await db.SaveChangesAsync(ct); return MapCl(c); }
    public async Task<ClaimDto> ApproveClaimAsync(Guid id, CancellationToken ct = default)
    {
        guard.RequirePermission("TRADE.CLAIM.APPROVE");
        var c = await LoadCl(id, ct); c.Approve(guard.RequireUserId());
        if (c.CampaignId is Guid cid)
        {
            var camp = await db.TwsCampaigns.FirstOrDefaultAsync(x => x.Id==cid, ct);
            camp?.AddSpend(c.Amount, guard.RequireUserId());
        }
        await db.SaveChangesAsync(ct); return MapCl(c);
    }

    public async Task<ExecutionDto> CreateExecutionAsync(CreateExecutionRequest r, CancellationToken ct = default)
    {
        guard.RequirePermission("TRADE.EXECUTION.VIEW","TRADE.EXECUTION.SUBMIT");
        var t = RetailExecutionTask.Create(guard.RequireTenantId(), r.AssigneeUserId, r.Title, r.CampaignId, r.OutletId, r.ChecklistJson, user.UserId);
        db.TwsExecutionTasks.Add(t); await db.SaveChangesAsync(ct); return MapEx(t);
    }
    public async Task<ExecutionDto> SubmitExecutionAsync(Guid id, SubmitExecutionRequest r, CancellationToken ct = default)
    {
        guard.RequirePermission("TRADE.EXECUTION.SUBMIT");
        var tid = guard.RequireTenantId();
        var t = await db.TwsExecutionTasks.FirstOrDefaultAsync(x => x.TenantId==tid && x.Id==id, ct) ?? throw new NotFoundException("Execution", id);
        t.Submit(r.ComplianceScore, r.Notes, guard.RequireUserId()); await db.SaveChangesAsync(ct); return MapEx(t);
    }

    
    private async Task<Campaign> LoadC(Guid id, CancellationToken ct)
    {
        var tid = guard.RequireTenantId();
        return await db.TwsCampaigns.FirstOrDefaultAsync(x => x.TenantId==tid && x.Id==id, ct) ?? throw new NotFoundException("Campaign", id);
    }
    private async Task<TradeClaim> LoadCl(Guid id, CancellationToken ct)
    {
        var tid = guard.RequireTenantId();
        return await db.TwsClaims.FirstOrDefaultAsync(x => x.TenantId==tid && x.Id==id, ct) ?? throw new NotFoundException("Claim", id);
    }
    private static CampaignDto MapC(Campaign c) => new(c.Id, c.Code, c.Name, c.Brand, c.Status.ToString(), c.Budget, c.Spent, c.StartDateUtc, c.EndDateUtc);
    private static PromotionDto MapP(Promotion p) => new(p.Id, p.Code, p.Name, p.Mechanism, p.Value, p.Status.ToString(), p.UsageCount);
    private static BudgetDto MapB(TradeBudget b) => new(b.Id, b.Period, b.Category, b.ApprovedBudget, b.Committed, b.Actual, b.Available);
    private static PosmDto MapPosm(PosmItem p) => new(p.Id, p.Code, p.Name, p.Type, p.UnitCost, p.OnHandQty);
    private static ClaimDto MapCl(TradeClaim c, IReadOnlyDictionary<Guid, string>? camps = null) =>
        new(c.Id, c.ClaimNumber, c.CostType, c.Amount, c.Status.ToString(), c.CampaignId,
            c.CampaignId is Guid cid && camps is not null && camps.TryGetValue(cid, out var n) ? n : null);
    private static ExecutionDto MapEx(RetailExecutionTask t, IReadOnlyDictionary<Guid, string>? camps = null) =>
        new(t.Id, t.Title, t.AssigneeUserId, t.Status.ToString(), t.ComplianceScore, t.CampaignId,
            t.CampaignId is Guid cid && camps is not null && camps.TryGetValue(cid, out var n) ? n : null);

    private async Task<Dictionary<Guid, string>> CampLabels(Guid tid, IEnumerable<Guid?> ids, CancellationToken ct)
    {
        var list = ids.Where(x => x.HasValue).Select(x => x!.Value).Distinct().ToList();
        if (list.Count == 0) return new();
        return await db.TwsCampaigns.AsNoTracking()
            .Where(x => x.TenantId == tid && list.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, x => x.Code + " — " + x.Name, ct);
    }
}
