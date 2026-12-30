using Authentication.Domain.Common;

namespace Authentication.Domain.Entities;

public class MemberRole : Entity
{
    public Guid MembershipId { get; private set; }
    public Guid RoleId { get; private set; }
    public DateTime AssignedAtUtc { get; private set; } = DateTime.UtcNow;
    public Guid? AssignedBy { get; private set; }

    public TenantMembership Membership { get; private set; } = null!;
    public Role Role { get; private set; } = null!;

    private MemberRole() { }

    public static MemberRole Create(Guid membershipId, Guid roleId, Guid? assignedBy = null)
    {
        return new MemberRole
        {
            MembershipId = membershipId,
            RoleId = roleId,
            AssignedAtUtc = DateTime.UtcNow,
            AssignedBy = assignedBy
        };
    }
}
