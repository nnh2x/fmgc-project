using Authentication.Domain.Common;
using Authentication.Domain.Exceptions;

namespace Authentication.Domain.Entities;

public class UserCredential : Entity
{
    public Guid UserId { get; private set; }
    public string PasswordHash { get; private set; } = null!;
    public DateTime? PasswordChangedAtUtc { get; private set; }
    public DateTime? PasswordExpiresAtUtc { get; private set; }
    public bool MustChangePassword { get; private set; }

    public User User { get; private set; } = null!;

    private UserCredential() { }

    public static UserCredential Create(Guid userId, string passwordHash, DateTime? expiresAtUtc = null, bool mustChange = false)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new DomainException("invalid_password_hash", "Password hash is required.");

        return new UserCredential
        {
            UserId = userId,
            PasswordHash = passwordHash,
            PasswordChangedAtUtc = DateTime.UtcNow,
            PasswordExpiresAtUtc = expiresAtUtc,
            MustChangePassword = mustChange
        };
    }

    public void UpdatePassword(string passwordHash, DateTime? expiresAtUtc = null)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new DomainException("invalid_password_hash", "Password hash is required.");

        PasswordHash = passwordHash;
        PasswordChangedAtUtc = DateTime.UtcNow;
        PasswordExpiresAtUtc = expiresAtUtc;
        MustChangePassword = false;
        SetUpdated();
    }

    public bool IsPasswordExpired() =>
        PasswordExpiresAtUtc.HasValue && PasswordExpiresAtUtc.Value <= DateTime.UtcNow;
}
