using Authentication.Domain.Common;
using Authentication.Domain.Exceptions;

namespace Authentication.Domain.Entities;

/// <summary>Temporary approval authority delegation between memberships.</summary>
public class ApprovalDelegation : Entity
{
    public Guid TenantId { get; private set; }
    public Guid FromMembershipId { get; private set; }
    public Guid ToMembershipId { get; private set; }
    public string? PermissionCode { get; private set; }
    public DateTime EffectiveFromUtc { get; private set; }
    public DateTime EffectiveToUtc { get; private set; }
    public bool IsActive { get; private set; } = true;
    public string? Reason { get; private set; }

    public Tenant Tenant { get; private set; } = null!;
    public TenantMembership FromMembership { get; private set; } = null!;
    public TenantMembership ToMembership { get; private set; } = null!;

    private ApprovalDelegation() { }

    public static ApprovalDelegation Create(
        Guid tenantId,
        Guid fromMembershipId,
        Guid toMembershipId,
        DateTime effectiveFromUtc,
        DateTime effectiveToUtc,
        string? permissionCode = null,
        string? reason = null,
        Guid? actorId = null)
    {
        if (fromMembershipId == toMembershipId)
            throw new DomainException("invalid_delegation", "Cannot delegate to self.");
        if (effectiveToUtc <= effectiveFromUtc)
            throw new DomainException("invalid_delegation_window", "EffectiveTo must be after EffectiveFrom.");

        var d = new ApprovalDelegation
        {
            TenantId = tenantId,
            FromMembershipId = fromMembershipId,
            ToMembershipId = toMembershipId,
            PermissionCode = permissionCode?.Trim().ToUpperInvariant(),
            EffectiveFromUtc = effectiveFromUtc,
            EffectiveToUtc = effectiveToUtc,
            IsActive = true,
            Reason = reason?.Trim()
        };
        d.SetCreated(actorId);
        return d;
    }

    public bool IsCurrentlyEffective(DateTime? utcNow = null)
    {
        if (!IsActive) return false;
        var now = utcNow ?? DateTime.UtcNow;
        return now >= EffectiveFromUtc && now <= EffectiveToUtc;
    }

    public void Revoke(Guid? actorId = null)
    {
        IsActive = false;
        SetUpdated(actorId);
    }
}
