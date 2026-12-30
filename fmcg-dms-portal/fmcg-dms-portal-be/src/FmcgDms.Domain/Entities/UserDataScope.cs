using FmcgDms.Domain.Common;
using FmcgDms.Domain.Enums;
using FmcgDms.Domain.Exceptions;

namespace FmcgDms.Domain.Entities;

/// <summary>
/// Local cache/mirror of data scopes for the current tenant user.
/// Source of truth for assignment is Authentication; DMS uses this for query filtering.
/// </summary>
public sealed class UserDataScope : Entity
{
    public Guid TenantId { get; private set; }
    public Guid UserId { get; private set; }
    public DataScopeType ScopeType { get; private set; }
    public string? ScopeKey { get; private set; }
    public Guid? ScopeEntityId { get; private set; }
    public bool IsActive { get; private set; } = true;
    public DateTime? ExpiresAtUtc { get; private set; }

    private UserDataScope() { }

    public static UserDataScope Create(
        Guid tenantId, Guid userId, DataScopeType scopeType,
        string? scopeKey = null, Guid? scopeEntityId = null,
        DateTime? expiresAtUtc = null, Guid? actorId = null)
    {
        if (tenantId == Guid.Empty || userId == Guid.Empty)
            throw new DomainException("invalid_scope", "Tenant and user are required.");

        if (scopeType is DataScopeType.Distributor or DataScopeType.Store or DataScopeType.Warehouse
            && scopeEntityId is null && string.IsNullOrWhiteSpace(scopeKey))
            throw new DomainException("invalid_scope", "Scope entity or key is required for this type.");

        var s = new UserDataScope
        {
            TenantId = tenantId,
            UserId = userId,
            ScopeType = scopeType,
            ScopeKey = scopeKey?.Trim().ToUpperInvariant(),
            ScopeEntityId = scopeEntityId,
            ExpiresAtUtc = expiresAtUtc,
            IsActive = true
        };
        s.SetCreated(actorId);
        return s;
    }

    public bool IsEffective(DateTime utcNow) =>
        IsActive && (ExpiresAtUtc is null || ExpiresAtUtc > utcNow);

    public void Deactivate(Guid? actorId = null)
    {
        IsActive = false;
        SetUpdated(actorId);
    }
}
