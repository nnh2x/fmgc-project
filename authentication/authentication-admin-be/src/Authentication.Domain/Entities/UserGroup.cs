using Authentication.Domain.Common;
using Authentication.Domain.Exceptions;

namespace Authentication.Domain.Entities;

public class UserGroup : Entity, ISoftDeletable
{
    public Guid TenantId { get; private set; }
    public string Name { get; private set; } = null!;
    public string NormalizedName { get; private set; } = null!;
    public string? Description { get; private set; }
    public bool IsActive { get; private set; } = true;
    public bool IsDeleted { get; private set; }
    public DateTime? DeletedAtUtc { get; private set; }
    public Guid? DeletedBy { get; private set; }

    public Tenant Tenant { get; private set; } = null!;

    private readonly List<UserGroupMember> _members = [];
    public IReadOnlyCollection<UserGroupMember> Members => _members.AsReadOnly();

    private UserGroup() { }

    public static UserGroup Create(Guid tenantId, string name, string? description = null, Guid? actorId = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("invalid_group_name", "Group name is required.");

        var group = new UserGroup
        {
            TenantId = tenantId,
            Name = name.Trim(),
            NormalizedName = name.Trim().ToUpperInvariant(),
            Description = description?.Trim(),
            IsActive = true
        };
        group.SetCreated(actorId);
        return group;
    }

    public void Update(string name, string? description, Guid? actorId = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("invalid_group_name", "Group name is required.");
        Name = name.Trim();
        NormalizedName = name.Trim().ToUpperInvariant();
        Description = description?.Trim();
        SetUpdated(actorId);
    }

    public void SetActive(bool active, Guid? actorId = null)
    {
        IsActive = active;
        SetUpdated(actorId);
    }

    public void SoftDelete(Guid? actorId = null)
    {
        IsDeleted = true;
        DeletedAtUtc = DateTime.UtcNow;
        DeletedBy = actorId;
        IsActive = false;
        SetUpdated(actorId);
    }

    public void Restore()
    {
        IsDeleted = false;
        DeletedAtUtc = null;
        DeletedBy = null;
        IsActive = true;
        SetUpdated();
    }
}
