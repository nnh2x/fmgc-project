using FmcgDms.Domain.Common;
using FmcgDms.Domain.Exceptions;

namespace FmcgDms.Domain.Entities;

public sealed class SalesTarget : Entity
{
    public Guid TenantId { get; private set; }
    public Guid? DistributorId { get; private set; }
    public Guid? SalesRepUserId { get; private set; }
    public string Period { get; private set; } = null!; // e.g. 2026-Q1 or 2026-01
    public string Metric { get; private set; } = "REVENUE";
    public decimal TargetValue { get; private set; }
    public decimal ActualValue { get; private set; }
    public string? SkuOrCategory { get; private set; }

    private SalesTarget() { }

    public static SalesTarget Create(
        Guid tenantId, string period, decimal targetValue, string metric = "REVENUE",
        Guid? distributorId = null, Guid? salesRepUserId = null, string? skuOrCategory = null, Guid? actorId = null)
    {
        if (string.IsNullOrWhiteSpace(period)) throw new DomainException("invalid_period", "Period required.");
        if (targetValue < 0) throw new DomainException("invalid_target", "Target cannot be negative.");
        var t = new SalesTarget
        {
            TenantId = tenantId, Period = period.Trim().ToUpperInvariant(), Metric = metric.Trim().ToUpperInvariant(),
            TargetValue = targetValue, DistributorId = distributorId, SalesRepUserId = salesRepUserId,
            SkuOrCategory = skuOrCategory?.Trim()
        };
        t.SetCreated(actorId);
        return t;
    }

    public void SetActual(decimal actual, Guid? actorId = null)
    {
        if (actual < 0) throw new DomainException("invalid_actual", "Actual cannot be negative.");
        ActualValue = actual;
        SetUpdated(actorId);
    }

    public decimal AchievementRate => TargetValue == 0 ? 0 : Math.Round(ActualValue / TargetValue * 100m, 2);
}
