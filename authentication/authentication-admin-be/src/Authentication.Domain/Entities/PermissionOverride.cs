using Authentication.Domain.Common;
using Authentication.Domain.Enums;
using Authentication.Domain.Exceptions;

namespace Authentication.Domain.Entities;

/// <summary>
/// Per-membership grant/deny override on top of role permissions.
/// Deny always wins. Supports temporary access via EffectiveToUtc.
/// </summary>
public class PermissionOverride : Entity
{
    public Guid MembershipId { get; private set; }
    public Guid PermissionId { get; private set; }
    public PermissionOverrideEffect Effect { get; private set; }
    public string? Reason { get; private set; }
    public DateTime? EffectiveFromUtc { get; private set; }
    public DateTime? EffectiveToUtc { get; private set; }
    public bool IsActive { get; private set; } = true;
    public Guid? GrantedBy { get; private set; }

    public TenantMembership Membership { get; private set; } = null!;
    public Permission Permission { get; private set; } = null!;

    private PermissionOverride() { }

    public static PermissionOverride Create(
        Guid membershipId,
        Guid permissionId,
        PermissionOverrideEffect effect,
        string? reason = null,
        DateTime? effectiveFromUtc = null,
        DateTime? effectiveToUtc = null,
        Guid? grantedBy = null)
    {
        if (effectiveFromUtc.HasValue && effectiveToUtc.HasValue && effectiveToUtc < effectiveFromUtc)
            throw new DomainException("invalid_override_window", "EffectiveTo must be after EffectiveFrom.");

        var o = new PermissionOverride
        {
            MembershipId = membershipId,
            PermissionId = permissionId,
            Effect = effect,
            Reason = reason?.Trim(),
            EffectiveFromUtc = effectiveFromUtc,
            EffectiveToUtc = effectiveToUtc,
            IsActive = true,
            GrantedBy = grantedBy
        };
        o.SetCreated(grantedBy);
        return o;
    }

    public bool IsCurrentlyEffective(DateTime? utcNow = null)
    {
        if (!IsActive) return false;
        var now = utcNow ?? DateTime.UtcNow;
        if (EffectiveFromUtc.HasValue && now < EffectiveFromUtc.Value) return false;
        if (EffectiveToUtc.HasValue && now > EffectiveToUtc.Value) return false;
        return true;
    }

    public void Revoke(Guid? actorId = null)
    {
        IsActive = false;
        EffectiveToUtc = DateTime.UtcNow;
        SetUpdated(actorId);
    }
}
