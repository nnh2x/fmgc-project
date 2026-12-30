using Authentication.Domain.Common;
using Authentication.Domain.Enums;

namespace Authentication.Domain.Entities;

public class UserMfa : Entity
{
    public Guid UserId { get; private set; }
    public MfaMethod Method { get; private set; } = MfaMethod.Totp;
    public string? SecretEncrypted { get; private set; }
    public bool IsEnabled { get; private set; }
    public DateTime? EnabledAtUtc { get; private set; }
    public DateTime? LastVerifiedAtUtc { get; private set; }

    public User User { get; private set; } = null!;

    private readonly List<MfaRecoveryCode> _recoveryCodes = [];
    public IReadOnlyCollection<MfaRecoveryCode> RecoveryCodes => _recoveryCodes.AsReadOnly();

    private UserMfa() { }

    public static UserMfa CreateTotp(Guid userId, string secretEncrypted)
    {
        var mfa = new UserMfa
        {
            UserId = userId,
            Method = MfaMethod.Totp,
            SecretEncrypted = secretEncrypted,
            IsEnabled = false
        };
        mfa.SetCreated(userId);
        return mfa;
    }

    public void Enable()
    {
        IsEnabled = true;
        EnabledAtUtc = DateTime.UtcNow;
        SetUpdated();
    }

    public void Disable()
    {
        IsEnabled = false;
        SecretEncrypted = null;
        EnabledAtUtc = null;
        SetUpdated();
    }

    public void RecordVerification()
    {
        LastVerifiedAtUtc = DateTime.UtcNow;
        SetUpdated();
    }
}
