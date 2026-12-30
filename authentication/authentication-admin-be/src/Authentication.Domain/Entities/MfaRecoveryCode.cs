using Authentication.Domain.Common;

namespace Authentication.Domain.Entities;

public class MfaRecoveryCode : Entity
{
    public Guid UserMfaId { get; private set; }
    public string CodeHash { get; private set; } = null!;
    public DateTime? UsedAtUtc { get; private set; }
    public bool IsUsed => UsedAtUtc.HasValue;

    public UserMfa UserMfa { get; private set; } = null!;

    private MfaRecoveryCode() { }

    public static MfaRecoveryCode Create(Guid userMfaId, string codeHash)
    {
        return new MfaRecoveryCode
        {
            UserMfaId = userMfaId,
            CodeHash = codeHash
        };
    }

    public void MarkUsed()
    {
        UsedAtUtc = DateTime.UtcNow;
        SetUpdated();
    }
}
