using Authentication.Domain.Common;
using Authentication.Domain.Enums;
using Authentication.Domain.Exceptions;

namespace Authentication.Domain.Entities;

public class TenantInvitation : Entity
{
    public Guid TenantId { get; private set; }
    public string Email { get; private set; } = null!;
    public string NormalizedEmail { get; private set; } = null!;
    public string TokenHash { get; private set; } = null!;
    public InvitationStatus Status { get; private set; } = InvitationStatus.Pending;
    public Guid? RoleId { get; private set; }
    public Guid InvitedByUserId { get; private set; }
    public DateTime ExpiresAtUtc { get; private set; }
    public DateTime? AcceptedAtUtc { get; private set; }
    public Guid? AcceptedByUserId { get; private set; }

    public Tenant Tenant { get; private set; } = null!;
    public Role? Role { get; private set; }

    private TenantInvitation() { }

    public static TenantInvitation Create(
        Guid tenantId,
        string email,
        string tokenHash,
        Guid invitedByUserId,
        DateTime expiresAtUtc,
        Guid? roleId = null)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new DomainException("invalid_email", "Email is required.");
        if (string.IsNullOrWhiteSpace(tokenHash))
            throw new DomainException("invalid_token", "Token hash is required.");

        var invitation = new TenantInvitation
        {
            TenantId = tenantId,
            Email = email.Trim().ToLowerInvariant(),
            NormalizedEmail = email.Trim().ToUpperInvariant(),
            TokenHash = tokenHash,
            InvitedByUserId = invitedByUserId,
            ExpiresAtUtc = expiresAtUtc,
            RoleId = roleId,
            Status = InvitationStatus.Pending
        };
        invitation.SetCreated(invitedByUserId);
        return invitation;
    }

    public void Accept(Guid userId)
    {
        EnsurePending();
        Status = InvitationStatus.Accepted;
        AcceptedAtUtc = DateTime.UtcNow;
        AcceptedByUserId = userId;
        SetUpdated(userId);
    }

    public void Revoke(Guid? actorId = null)
    {
        if (Status != InvitationStatus.Pending)
            throw new ConflictException("Only pending invitations can be revoked.");
        Status = InvitationStatus.Revoked;
        SetUpdated(actorId);
    }

    public void MarkExpired()
    {
        if (Status == InvitationStatus.Pending)
            Status = InvitationStatus.Expired;
    }

    public bool IsExpired() => DateTime.UtcNow >= ExpiresAtUtc;

    public void EnsurePending()
    {
        if (Status != InvitationStatus.Pending)
            throw new ConflictException("Invitation is no longer pending.");
        if (IsExpired())
        {
            MarkExpired();
            throw new ConflictException("Invitation has expired.");
        }
    }
}
