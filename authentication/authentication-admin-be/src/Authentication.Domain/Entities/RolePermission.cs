using Authentication.Domain.Common;

namespace Authentication.Domain.Entities;

public class RolePermission : Entity
{
    public Guid RoleId { get; private set; }
    public Guid PermissionId { get; private set; }
    public DateTime AssignedAtUtc { get; private set; } = DateTime.UtcNow;
    public Guid? AssignedBy { get; private set; }

    public Role Role { get; private set; } = null!;
    public Permission Permission { get; private set; } = null!;

    private RolePermission() { }

    public static RolePermission Create(Guid roleId, Guid permissionId, Guid? assignedBy = null)
    {
        return new RolePermission
        {
            RoleId = roleId,
            PermissionId = permissionId,
            AssignedAtUtc = DateTime.UtcNow,
            AssignedBy = assignedBy
        };
    }
}
