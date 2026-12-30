using Authentication.Domain.Common;
using Authentication.Domain.Exceptions;

namespace Authentication.Domain.Entities;

/// <summary>
/// Permission naming convention: MODULE.RESOURCE.ACTION (e.g. USER.PROFILE.READ)
/// </summary>
public class Permission : Entity
{
    public string Code { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public string? Description { get; private set; }
    public string Module { get; private set; } = null!;
    public string Resource { get; private set; } = null!;
    public string Action { get; private set; } = null!;
    public bool IsSystem { get; private set; }
    public bool IsActive { get; private set; } = true;

    private readonly List<RolePermission> _rolePermissions = [];
    public IReadOnlyCollection<RolePermission> RolePermissions => _rolePermissions.AsReadOnly();

    private Permission() { }

    public static Permission Create(string code, string name, string? description = null, bool isSystem = true)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new DomainException("invalid_permission", "Permission code is required.");

        var parts = code.Trim().ToUpperInvariant().Split('.', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length != 3)
            throw new DomainException("invalid_permission", "Permission code must be MODULE.RESOURCE.ACTION.");

        var permission = new Permission
        {
            Code = string.Join('.', parts),
            Name = name.Trim(),
            Description = description?.Trim(),
            Module = parts[0],
            Resource = parts[1],
            Action = parts[2],
            IsSystem = isSystem,
            IsActive = true
        };
        permission.SetCreated();
        return permission;
    }

    public void UpdateMetadata(string name, string? description, Guid? actorId = null)
    {
        if (!string.IsNullOrWhiteSpace(name))
            Name = name.Trim();
        Description = description?.Trim();
        SetUpdated(actorId);
    }

    public void SetActive(bool active, Guid? actorId = null)
    {
        IsActive = active;
        SetUpdated(actorId);
    }
}
