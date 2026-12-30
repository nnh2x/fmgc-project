using Authentication.Domain.Common;
using Authentication.Domain.Enums;
using Authentication.Domain.Exceptions;

namespace Authentication.Domain.Entities;

public class TenantMembership : Entity
{
    public Guid TenantId { get; private set; }
    public Guid UserId { get; private set; }
    public MembershipStatus Status { get; private set; } = MembershipStatus.Pending;
    public bool IsDefault { get; private set; }
    public DateTime? JoinedAtUtc { get; private set; }
    public DateTime? SuspendedAtUtc { get; private set; }

    public Tenant Tenant { get; private set; } = null!;
    public User User { get; private set; } = null!;

    private readonly List<MemberRole> _memberRoles = [];
    public IReadOnlyCollection<MemberRole> MemberRoles => _memberRoles.AsReadOnly();

    private TenantMembership() { }

    public static TenantMembership Create(Guid tenantId, Guid userId, bool isDefault = false, MembershipStatus status = MembershipStatus.Active)
    {
        var membership = new TenantMembership
        {
            TenantId = tenantId,
            UserId = userId,
            Status = status,
            IsDefault = isDefault,
            JoinedAtUtc = status == MembershipStatus.Active ? DateTime.UtcNow : null
        };
        membership.SetCreated();
        return membership;
    }

    public void Activate(Guid? actorId = null)
    {
        Status = MembershipStatus.Active;
        JoinedAtUtc ??= DateTime.UtcNow;
        SuspendedAtUtc = null;
        SetUpdated(actorId);
    }

    public void Suspend(Guid? actorId = null)
    {
        Status = MembershipStatus.Suspended;
        SuspendedAtUtc = DateTime.UtcNow;
        SetUpdated(actorId);
    }

    public void Deactivate(Guid? actorId = null)
    {
        Status = MembershipStatus.Inactive;
        SetUpdated(actorId);
    }

    public void SetDefault(bool isDefault)
    {
        IsDefault = isDefault;
        SetUpdated();
    }

    public bool IsActive() => Status == MembershipStatus.Active;

    public void EnsureActive()
    {
        if (!IsActive())
            throw new ForbiddenException("Membership is not active.");
    }
}
