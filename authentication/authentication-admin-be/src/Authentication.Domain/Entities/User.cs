using Authentication.Domain.Common;
using Authentication.Domain.Enums;
using Authentication.Domain.Exceptions;

namespace Authentication.Domain.Entities;

public class User : Entity, ISoftDeletable
{
    public string Email { get; private set; } = null!;
    public string NormalizedEmail { get; private set; } = null!;
    public bool EmailConfirmed { get; private set; }
    public UserStatus Status { get; private set; } = UserStatus.Pending;
    /// <summary>Account classification — does not replace Role/Permission.</summary>
    public AccountType AccountType { get; private set; } = AccountType.Internal;
    public bool MustChangePassword { get; private set; }
    public DateTime? LastLoginAtUtc { get; private set; }
    public int AccessFailedCount { get; private set; }
    public DateTime? LockoutEndUtc { get; private set; }
    public bool IsDeleted { get; private set; }
    public DateTime? DeletedAtUtc { get; private set; }
    public Guid? DeletedBy { get; private set; }

    public UserCredential? Credential { get; private set; }
    public UserProfile? Profile { get; private set; }
    public UserMfa? Mfa { get; private set; }

    private readonly List<TenantMembership> _memberships = [];
    public IReadOnlyCollection<TenantMembership> Memberships => _memberships.AsReadOnly();

    private readonly List<UserSession> _sessions = [];
    public IReadOnlyCollection<UserSession> Sessions => _sessions.AsReadOnly();

    private User() { }

    public static User Create(string email, Guid? actorId = null)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new DomainException("invalid_email", "Email is required.");

        var normalized = email.Trim().ToUpperInvariant();
        var user = new User
        {
            Email = email.Trim().ToLowerInvariant(),
            NormalizedEmail = normalized,
            Status = UserStatus.Pending,
            EmailConfirmed = false
        };
        user.SetCreated(actorId);
        return user;
    }

    public void ConfirmEmail()
    {
        EmailConfirmed = true;
        if (Status == UserStatus.Pending)
            Status = UserStatus.Active;
        SetUpdated();
    }

    public void Activate(Guid? actorId = null)
    {
        Status = UserStatus.Active;
        AccessFailedCount = 0;
        LockoutEndUtc = null;
        SetUpdated(actorId);
    }

    public void Suspend(Guid? actorId = null)
    {
        Status = UserStatus.Suspended;
        SetUpdated(actorId);
    }

    public void Deactivate(Guid? actorId = null)
    {
        Status = UserStatus.Inactive;
        SetUpdated(actorId);
    }

    public void RecordSuccessfulLogin()
    {
        LastLoginAtUtc = DateTime.UtcNow;
        AccessFailedCount = 0;
        LockoutEndUtc = null;
        if (Status == UserStatus.Locked)
            Status = UserStatus.Active;
        SetUpdated();
    }

    public void RecordFailedLogin(int maxFailedAttempts, TimeSpan lockoutDuration)
    {
        AccessFailedCount++;
        if (AccessFailedCount >= maxFailedAttempts)
        {
            Status = UserStatus.Locked;
            LockoutEndUtc = DateTime.UtcNow.Add(lockoutDuration);
        }
        SetUpdated();
    }

    public bool IsLockedOut()
    {
        if (LockoutEndUtc is null)
            return Status == UserStatus.Locked;

        if (LockoutEndUtc > DateTime.UtcNow)
            return true;

        // Lockout expired
        if (Status == UserStatus.Locked)
        {
            Status = UserStatus.Active;
            AccessFailedCount = 0;
            LockoutEndUtc = null;
        }

        return false;
    }

    public bool CanAuthenticate()
    {
        if (IsDeleted) return false;
        if (IsLockedOut()) return false;
        return Status is UserStatus.Active or UserStatus.Pending;
    }

    public void SoftDelete(Guid? actorId = null)
    {
        IsDeleted = true;
        DeletedAtUtc = DateTime.UtcNow;
        DeletedBy = actorId;
        Status = UserStatus.Inactive;
        SetUpdated(actorId);
    }

    public void Restore()
    {
        IsDeleted = false;
        DeletedAtUtc = null;
        DeletedBy = null;
        SetUpdated();
    }

    public void SetAccountType(AccountType accountType, Guid? actorId = null)
    {
        AccountType = accountType;
        SetUpdated(actorId);
    }

    public void Unlock(Guid? actorId = null)
    {
        AccessFailedCount = 0;
        LockoutEndUtc = null;
        if (Status == UserStatus.Locked)
            Status = UserStatus.Active;
        SetUpdated(actorId);
    }

    public void RequirePasswordChange(bool required = true, Guid? actorId = null)
    {
        MustChangePassword = required;
        SetUpdated(actorId);
    }
}
