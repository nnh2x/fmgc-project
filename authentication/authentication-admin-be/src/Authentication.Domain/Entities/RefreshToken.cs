using Authentication.Domain.Common;

namespace Authentication.Domain.Entities;

/// <summary>
/// Opaque refresh token. Only the hash is persisted — never the plaintext token.
/// Supports rotation and reuse detection via token family.
/// </summary>
public class RefreshToken : Entity
{
    public Guid UserId { get; private set; }
    public Guid SessionId { get; private set; }
    public Guid? TenantId { get; private set; }
    public Guid? MembershipId { get; private set; }
    public string TokenHash { get; private set; } = null!;
    public Guid FamilyId { get; private set; }
    public DateTime ExpiresAtUtc { get; private set; }
    public DateTime? ConsumedAtUtc { get; private set; }
    public DateTime? RevokedAtUtc { get; private set; }
    public string? RevokedReason { get; private set; }
    public Guid? ReplacedByTokenId { get; private set; }
    public string? CreatedByIp { get; private set; }

    public bool IsConsumed => ConsumedAtUtc.HasValue;
    public bool IsRevoked => RevokedAtUtc.HasValue;
    public bool IsExpired => DateTime.UtcNow >= ExpiresAtUtc;

    public User User { get; private set; } = null!;
    public UserSession Session { get; private set; } = null!;

    private RefreshToken() { }

    public static RefreshToken Create(
        Guid userId,
        Guid sessionEntityId,
        string tokenHash,
        Guid familyId,
        DateTime expiresAtUtc,
        Guid? tenantId = null,
        Guid? membershipId = null,
        string? createdByIp = null)
    {
        var token = new RefreshToken
        {
            UserId = userId,
            SessionId = sessionEntityId,
            TokenHash = tokenHash,
            FamilyId = familyId,
            ExpiresAtUtc = expiresAtUtc,
            TenantId = tenantId,
            MembershipId = membershipId,
            CreatedByIp = createdByIp
        };
        token.SetCreated(userId);
        return token;
    }

    public bool IsActive() =>
        !IsConsumed && !IsRevoked && !IsExpired;

    public void Consume(Guid replacedByTokenId)
    {
        ConsumedAtUtc = DateTime.UtcNow;
        ReplacedByTokenId = replacedByTokenId;
        SetUpdated();
    }

    public void Revoke(string reason)
    {
        if (IsRevoked) return;
        RevokedAtUtc = DateTime.UtcNow;
        RevokedReason = reason;
        SetUpdated();
    }
}
