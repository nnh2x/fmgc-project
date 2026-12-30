using Authentication.Domain.Common;
using Authentication.Domain.Enums;
using Authentication.Domain.Exceptions;

namespace Authentication.Domain.Entities;

/// <summary>
/// Data scope assignment for a tenant membership.
/// ScopeType + optional ScopeValueId (org/region/store/...) constrain readable/writable data.
/// </summary>
public class UserDataScope : Entity
{
    public Guid MembershipId { get; private set; }
    public DataScopeType ScopeType { get; private set; }
    /// <summary>External or internal resource id (organization, warehouse, store, region…).</summary>
    public Guid? ScopeValueId { get; private set; }
    public string? ScopeValueCode { get; private set; }
    public string? Label { get; private set; }
    public DateTime? EffectiveFromUtc { get; private set; }
    public DateTime? EffectiveToUtc { get; private set; }
    public bool IsActive { get; private set; } = true;
    public Guid? GrantedBy { get; private set; }

    public TenantMembership Membership { get; private set; } = null!;

    private UserDataScope() { }

    public static UserDataScope Create(
        Guid membershipId,
        DataScopeType scopeType,
        Guid? scopeValueId = null,
        string? scopeValueCode = null,
        string? label = null,
        DateTime? effectiveFromUtc = null,
        DateTime? effectiveToUtc = null,
        Guid? grantedBy = null)
    {
        if (scopeType is not DataScopeType.Global
            and not DataScopeType.Tenant
            and not DataScopeType.Own
            && scopeValueId is null
            && string.IsNullOrWhiteSpace(scopeValueCode))
        {
            throw new DomainException(
                "invalid_scope",
                "Scope value is required for non-global/tenant/own scopes.");
        }

        if (effectiveFromUtc.HasValue && effectiveToUtc.HasValue && effectiveToUtc < effectiveFromUtc)
            throw new DomainException("invalid_scope_window", "EffectiveTo must be after EffectiveFrom.");

        var scope = new UserDataScope
        {
            MembershipId = membershipId,
            ScopeType = scopeType,
            ScopeValueId = scopeValueId,
            ScopeValueCode = scopeValueCode?.Trim().ToUpperInvariant(),
            Label = label?.Trim(),
            EffectiveFromUtc = effectiveFromUtc,
            EffectiveToUtc = effectiveToUtc,
            IsActive = true,
            GrantedBy = grantedBy
        };
        scope.SetCreated(grantedBy);
        return scope;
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
