using FmcgDms.Domain.Common;
using FmcgDms.Domain.Exceptions;

namespace FmcgDms.Domain.Entities;

public enum CampaignStatus { Draft=0, Submitted=1, UnderReview=2, Approved=3, Rejected=4, Scheduled=5, Active=6, Completed=7, Cancelled=8 }
public enum PromotionStatus { Draft=0, Active=1, Expired=2, Cancelled=3 }
public enum ClaimStatus { Draft=0, Submitted=1, UnderReview=2, Approved=3, Rejected=4, Paid=5, Closed=6 }
public enum ExecutionStatus { Assigned=0, InProgress=1, Submitted=2, Approved=3, Rejected=4 }

public sealed class Campaign : Entity
{
    public Guid TenantId { get; private set; }
    public string Code { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public string? Brand { get; private set; }
    public string? Objective { get; private set; }
    public DateTime StartDateUtc { get; private set; }
    public DateTime EndDateUtc { get; private set; }
    public decimal Budget { get; private set; }
    public decimal Spent { get; private set; }
    public CampaignStatus Status { get; private set; } = CampaignStatus.Draft;
    public Guid? OwnerUserId { get; private set; }
    private Campaign() { }
    public static Campaign Create(Guid tenantId, string code, string name, DateTime start, DateTime end, decimal budget,
        string? brand = null, string? objective = null, Guid? owner = null, Guid? actorId = null)
    {
        if (end < start) throw new DomainException("invalid_dates", "End before start.");
        if (budget < 0) throw new DomainException("invalid_budget", "Budget negative.");
        var c = new Campaign
        {
            TenantId = tenantId, Code = code.Trim().ToUpperInvariant(), Name = name.Trim(),
            StartDateUtc = start, EndDateUtc = end, Budget = budget, Brand = brand?.Trim(),
            Objective = objective?.Trim(), OwnerUserId = owner
        };
        c.SetCreated(actorId);
        return c;
    }
    public void Submit(Guid a) { Status = CampaignStatus.Submitted; SetUpdated(a); }
    public void Approve(Guid a) { Status = CampaignStatus.Approved; SetUpdated(a); }
    public void Reject(Guid a) { Status = CampaignStatus.Rejected; SetUpdated(a); }
    public void Publish(Guid a) { Status = CampaignStatus.Active; SetUpdated(a); }
    public void AddSpend(decimal amount, Guid a)
    {
        if (amount < 0) throw new DomainException("invalid_amount", "Spend negative.");
        if (Spent + amount > Budget) throw new DomainException("budget_exceeded", "Over budget.");
        Spent += amount; SetUpdated(a);
    }
}

public sealed class Promotion : Entity
{
    public Guid TenantId { get; private set; }
    public Guid? CampaignId { get; private set; }
    public string Code { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public string Mechanism { get; private set; } = null!; // PERCENT, AMOUNT, BXGY, COMBO
    public decimal? Value { get; private set; }
    public DateTime StartDateUtc { get; private set; }
    public DateTime EndDateUtc { get; private set; }
    public PromotionStatus Status { get; private set; } = PromotionStatus.Draft;
    public int UsageCount { get; private set; }
    private Promotion() { }
    public static Promotion Create(Guid tenantId, string code, string name, string mechanism, DateTime start, DateTime end,
        decimal? value = null, Guid? campaignId = null, Guid? actorId = null)
    {
        var p = new Promotion
        {
            TenantId = tenantId, CampaignId = campaignId, Code = code.Trim().ToUpperInvariant(), Name = name.Trim(),
            Mechanism = mechanism.Trim().ToUpperInvariant(), Value = value, StartDateUtc = start, EndDateUtc = end
        };
        p.SetCreated(actorId);
        return p;
    }
    public void Activate(Guid a) { Status = PromotionStatus.Active; SetUpdated(a); }
    public void RecordUsage(Guid a) { UsageCount++; SetUpdated(a); }
}

public sealed class TradeBudget : Entity
{
    public Guid TenantId { get; private set; }
    public string Period { get; private set; } = null!;
    public string Category { get; private set; } = "GENERAL";
    public decimal ApprovedBudget { get; private set; }
    public decimal Committed { get; private set; }
    public decimal Actual { get; private set; }
    public decimal Available => ApprovedBudget - Committed - Actual;
    private TradeBudget() { }
    public static TradeBudget Create(Guid tenantId, string period, decimal approved, string category = "GENERAL", Guid? actorId = null)
    {
        var b = new TradeBudget { TenantId = tenantId, Period = period.Trim().ToUpperInvariant(), Category = category.Trim().ToUpperInvariant(), ApprovedBudget = approved };
        b.SetCreated(actorId);
        return b;
    }
    public void Commit(decimal amount, Guid a)
    {
        if (amount < 0 || Available < amount) throw new DomainException("budget_exceeded", "Insufficient available budget.");
        Committed += amount; SetUpdated(a);
    }
    public void PostActual(decimal amount, Guid a)
    {
        if (amount < 0) throw new DomainException("invalid_amount", "Negative actual.");
        Actual += amount; if (Committed >= amount) Committed -= amount; SetUpdated(a);
    }
}

public sealed class PosmItem : Entity
{
    public Guid TenantId { get; private set; }
    public string Code { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public string? Type { get; private set; }
    public decimal UnitCost { get; private set; }
    public int OnHandQty { get; private set; }
    private PosmItem() { }
    public static PosmItem Create(Guid tenantId, string code, string name, decimal cost, string? type = null, int onHand = 0, Guid? actorId = null)
    {
        var p = new PosmItem { TenantId = tenantId, Code = code.Trim().ToUpperInvariant(), Name = name.Trim(), UnitCost = cost, Type = type?.Trim(), OnHandQty = onHand };
        p.SetCreated(actorId);
        return p;
    }
    public void Adjust(int delta, Guid a)
    {
        if (OnHandQty + delta < 0) throw new DomainException("insufficient_stock", "POSM stock negative.");
        OnHandQty += delta; SetUpdated(a);
    }
}

public sealed class Planogram : Entity
{
    public Guid TenantId { get; private set; }
    public string Code { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public string? Channel { get; private set; }
    public string? Version { get; private set; }
    public bool IsActive { get; private set; } = true;
    private Planogram() { }
    public static Planogram Create(Guid tenantId, string code, string name, string? channel = null, string? version = "v1", Guid? actorId = null)
    {
        var p = new Planogram { TenantId = tenantId, Code = code.Trim().ToUpperInvariant(), Name = name.Trim(), Channel = channel?.Trim(), Version = version?.Trim() };
        p.SetCreated(actorId);
        return p;
    }
}

public sealed class RetailExecutionTask : Entity
{
    public Guid TenantId { get; private set; }
    public Guid? CampaignId { get; private set; }
    public Guid? OutletId { get; private set; }
    public Guid AssigneeUserId { get; private set; }
    public string Title { get; private set; } = null!;
    public string? ChecklistJson { get; private set; }
    public ExecutionStatus Status { get; private set; } = ExecutionStatus.Assigned;
    public int? ComplianceScore { get; private set; }
    public string? Notes { get; private set; }
    private RetailExecutionTask() { }
    public static RetailExecutionTask Create(Guid tenantId, Guid assignee, string title, Guid? campaignId = null, Guid? outletId = null, string? checklist = null, Guid? actorId = null)
    {
        var t = new RetailExecutionTask
        {
            TenantId = tenantId, AssigneeUserId = assignee, Title = title.Trim(),
            CampaignId = campaignId, OutletId = outletId, ChecklistJson = checklist
        };
        t.SetCreated(actorId);
        return t;
    }
    public void Submit(int? score, string? notes, Guid a)
    {
        Status = ExecutionStatus.Submitted; ComplianceScore = score; Notes = notes; SetUpdated(a);
    }
    public void Approve(Guid a) { Status = ExecutionStatus.Approved; SetUpdated(a); }
}

public sealed class TradeClaim : Entity
{
    public Guid TenantId { get; private set; }
    public Guid? CampaignId { get; private set; }
    public string ClaimNumber { get; private set; } = null!;
    public string CostType { get; private set; } = null!;
    public decimal Amount { get; private set; }
    public ClaimStatus Status { get; private set; } = ClaimStatus.Draft;
    public string? Notes { get; private set; }
    private TradeClaim() { }
    public static TradeClaim Create(Guid tenantId, string number, string costType, decimal amount, Guid? campaignId = null, string? notes = null, Guid? actorId = null)
    {
        if (amount <= 0) throw new DomainException("invalid_amount", "Amount must be positive.");
        var c = new TradeClaim
        {
            TenantId = tenantId, ClaimNumber = number.Trim().ToUpperInvariant(), CostType = costType.Trim().ToUpperInvariant(),
            Amount = amount, CampaignId = campaignId, Notes = notes?.Trim()
        };
        c.SetCreated(actorId);
        return c;
    }
    public void Submit(Guid a) { Status = ClaimStatus.Submitted; SetUpdated(a); }
    public void Approve(Guid a) { Status = ClaimStatus.Approved; SetUpdated(a); }
    public void Reject(Guid a, string? notes = null) { Status = ClaimStatus.Rejected; if (notes != null) Notes = notes; SetUpdated(a); }
    public void MarkPaid(Guid a) { Status = ClaimStatus.Paid; SetUpdated(a); }
}
