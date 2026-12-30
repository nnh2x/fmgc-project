using Authentication.Domain.Common;

namespace Authentication.Domain.Entities;

public class UserGroupMember : Entity
{
    public Guid GroupId { get; private set; }
    public Guid MembershipId { get; private set; }
    public DateTime JoinedAtUtc { get; private set; } = DateTime.UtcNow;
    public Guid? AddedBy { get; private set; }

    public UserGroup Group { get; private set; } = null!;
    public TenantMembership Membership { get; private set; } = null!;

    private UserGroupMember() { }

    public static UserGroupMember Create(Guid groupId, Guid membershipId, Guid? addedBy = null)
    {
        var m = new UserGroupMember
        {
            GroupId = groupId,
            MembershipId = membershipId,
            JoinedAtUtc = DateTime.UtcNow,
            AddedBy = addedBy
        };
        m.SetCreated(addedBy);
        return m;
    }
}
