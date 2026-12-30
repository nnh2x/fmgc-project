using Authentication.Domain.Common;
using Authentication.Domain.Exceptions;

namespace Authentication.Domain.Entities;

/// <summary>Tenant-scoped org unit for organization / department hierarchy.</summary>
public class Organization : Entity, ISoftDeletable
{
    public Guid TenantId { get; private set; }
    public Guid? ParentId { get; private set; }
    public string Name { get; private set; } = null!;
    public string Code { get; private set; } = null!;
    public string? Path { get; private set; }
    public bool IsActive { get; private set; } = true;
    public bool IsDeleted { get; private set; }
    public DateTime? DeletedAtUtc { get; private set; }
    public Guid? DeletedBy { get; private set; }

    public Tenant Tenant { get; private set; } = null!;
    public Organization? Parent { get; private set; }

    private Organization() { }

    public static Organization Create(Guid tenantId, string name, string code, Guid? parentId = null, Guid? actorId = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("invalid_org_name", "Organization name is required.");
        if (string.IsNullOrWhiteSpace(code))
            throw new DomainException("invalid_org_code", "Organization code is required.");

        var org = new Organization
        {
            TenantId = tenantId,
            ParentId = parentId,
            Name = name.Trim(),
            Code = code.Trim().ToUpperInvariant(),
            IsActive = true
        };
        org.SetCreated(actorId);
        return org;
    }

    public void Update(string name, string? code = null, Guid? actorId = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("invalid_org_name", "Organization name is required.");
        Name = name.Trim();
        if (!string.IsNullOrWhiteSpace(code))
            Code = code.Trim().ToUpperInvariant();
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
