using Authentication.Domain.Common;

namespace Authentication.Domain.Entities;

public class PasswordResetToken : Entity
{
    public Guid UserId { get; private set; }
    public string TokenHash { get; private set; } = null!;
    public DateTime ExpiresAtUtc { get; private set; }
    public DateTime? UsedAtUtc { get; private set; }
    public string? RequestedByIp { get; private set; }

    public bool IsUsed => UsedAtUtc.HasValue;
    public bool IsExpired => DateTime.UtcNow >= ExpiresAtUtc;

    public User User { get; private set; } = null!;

    private PasswordResetToken() { }

    public static PasswordResetToken Create(
        Guid userId,
        string tokenHash,
        DateTime expiresAtUtc,
        string? requestedByIp = null)
    {
        var token = new PasswordResetToken
        {
            UserId = userId,
            TokenHash = tokenHash,
            ExpiresAtUtc = expiresAtUtc,
            RequestedByIp = requestedByIp
        };
        token.SetCreated(userId);
        return token;
    }

    public bool IsActive() => !IsUsed && !IsExpired;

    public void MarkUsed()
    {
        UsedAtUtc = DateTime.UtcNow;
        SetUpdated();
    }
}
