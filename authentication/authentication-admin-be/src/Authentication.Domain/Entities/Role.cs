using Authentication.Domain.Common;
using Authentication.Domain.Enums;
using Authentication.Domain.Exceptions;

namespace Authentication.Domain.Entities;

public class Role : Entity
{
    public string Name { get; private set; } = null!;
    public string NormalizedName { get; private set; } = null!;
    public string? Description { get; private set; }
    public RoleScope Scope { get; private set; }
    public Guid? TenantId { get; private set; }
    public bool IsSystem { get; private set; }
    public bool IsDefault { get; private set; }
    public bool IsActive { get; private set; } = true;

    public Tenant? Tenant { get; private set; }

    private readonly List<RolePermission> _rolePermissions = [];
    public IReadOnlyCollection<RolePermission> RolePermissions => _rolePermissions.AsReadOnly();

    private readonly List<MemberRole> _memberRoles = [];
    public IReadOnlyCollection<MemberRole> MemberRoles => _memberRoles.AsReadOnly();

    private Role() { }

    public static Role CreateSystem(string name, string? description = null, bool isDefault = false)
    {
        return CreateInternal(name, description, RoleScope.System, tenantId: null, isSystem: true, isDefault);
    }

    public static Role CreateTenant(Guid tenantId, string name, string? description = null, bool isDefault = false)
    {
        return CreateInternal(name, description, RoleScope.Tenant, tenantId, isSystem: false, isDefault);
    }

    private static Role CreateInternal(
        string name,
        string? description,
        RoleScope scope,
        Guid? tenantId,
        bool isSystem,
        bool isDefault)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("invalid_role_name", "Role name is required.");
        if (scope == RoleScope.Tenant && tenantId is null)
            throw new DomainException("invalid_role_tenant", "Tenant roles require a tenant id.");
        if (scope == RoleScope.System && tenantId is not null)
            throw new DomainException("invalid_role_tenant", "System roles cannot have a tenant id.");

        var role = new Role
        {
            Name = name.Trim(),
            NormalizedName = name.Trim().ToUpperInvariant(),
            Description = description?.Trim(),
            Scope = scope,
            TenantId = tenantId,
            IsSystem = isSystem,
            IsDefault = isDefault,
            IsActive = true
        };
        role.SetCreated();
        return role;
    }

    public void Update(string name, string? description, Guid? actorId = null)
    {
        if (IsSystem)
            throw new ForbiddenException("System roles cannot be modified.");
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("invalid_role_name", "Role name is required.");

        Name = name.Trim();
        NormalizedName = name.Trim().ToUpperInvariant();
        Description = description?.Trim();
        SetUpdated(actorId);
    }

    /// <summary>System seed may refresh description without renaming.</summary>
    public void UpdateDescription(string? description, Guid? actorId = null)
    {
        Description = description?.Trim();
        SetUpdated(actorId);
    }

    public void SetActive(bool active, Guid? actorId = null)
    {
        if (IsSystem && !active)
            throw new ForbiddenException("System roles cannot be deactivated.");
        IsActive = active;
        SetUpdated(actorId);
    }

    public void SetDefault(bool isDefault, Guid? actorId = null)
    {
        IsDefault = isDefault;
        SetUpdated(actorId);
    }

    public void EnsureNotSystem()
    {
        if (IsSystem)
            throw new ForbiddenException("System roles cannot be deleted or reassigned permissions arbitrarily.");
    }

    public Role CloneAsTenantRole(Guid tenantId, string? newName = null, Guid? actorId = null)
    {
        var clone = CreateTenant(tenantId, newName ?? $"{Name} (Copy)", Description);
        clone.SetCreated(actorId);
        return clone;
    }
}
