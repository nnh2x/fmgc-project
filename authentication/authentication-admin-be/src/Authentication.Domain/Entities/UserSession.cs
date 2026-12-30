using Authentication.Domain.Common;

namespace Authentication.Domain.Entities;

public class UserSession : Entity
{
    public Guid UserId { get; private set; }
    public Guid? TenantId { get; private set; }
    public Guid? MembershipId { get; private set; }
    public string SessionId { get; private set; } = null!;
    public string? DeviceName { get; private set; }
    public string? DeviceFingerprint { get; private set; }
    public string? IpAddress { get; private set; }
    public string? UserAgent { get; private set; }
    public DateTime LastActivityAtUtc { get; private set; } = DateTime.UtcNow;
    public DateTime ExpiresAtUtc { get; private set; }
    public DateTime? RevokedAtUtc { get; private set; }
    public string? RevokedReason { get; private set; }
    public bool IsRevoked => RevokedAtUtc.HasValue;

    public User User { get; private set; } = null!;

    private readonly List<RefreshToken> _refreshTokens = [];
    public IReadOnlyCollection<RefreshToken> RefreshTokens => _refreshTokens.AsReadOnly();

    private UserSession() { }

    public static UserSession Create(
        Guid userId,
        string sessionId,
        DateTime expiresAtUtc,
        Guid? tenantId = null,
        Guid? membershipId = null,
        string? deviceName = null,
        string? deviceFingerprint = null,
        string? ipAddress = null,
        string? userAgent = null)
    {
        var session = new UserSession
        {
            UserId = userId,
            SessionId = sessionId,
            TenantId = tenantId,
            MembershipId = membershipId,
            DeviceName = deviceName,
            DeviceFingerprint = deviceFingerprint,
            IpAddress = ipAddress,
            UserAgent = userAgent,
            ExpiresAtUtc = expiresAtUtc,
            LastActivityAtUtc = DateTime.UtcNow
        };
        session.SetCreated(userId);
        return session;
    }

    public void Touch()
    {
        LastActivityAtUtc = DateTime.UtcNow;
        SetUpdated();
    }

    public void SwitchTenant(Guid tenantId, Guid membershipId)
    {
        TenantId = tenantId;
        MembershipId = membershipId;
        Touch();
    }

    public void Revoke(string reason)
    {
        if (IsRevoked) return;
        RevokedAtUtc = DateTime.UtcNow;
        RevokedReason = reason;
        SetUpdated();
    }

    public bool IsActive() =>
        !IsRevoked && ExpiresAtUtc > DateTime.UtcNow;
}
