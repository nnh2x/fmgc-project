using Authentication.Domain.Common;
using Authentication.Domain.Enums;
using Authentication.Domain.Exceptions;

namespace Authentication.Domain.Entities;

public class Tenant : Entity, ISoftDeletable
{
    public string Name { get; private set; } = null!;
    public string Slug { get; private set; } = null!;
    public TenantStatus Status { get; private set; } = TenantStatus.Pending;
    public bool IsDeleted { get; private set; }
    public DateTime? DeletedAtUtc { get; private set; }
    public Guid? DeletedBy { get; private set; }

    public TenantSettings? Settings { get; private set; }

    private readonly List<TenantMembership> _memberships = [];
    public IReadOnlyCollection<TenantMembership> Memberships => _memberships.AsReadOnly();

    private readonly List<Role> _roles = [];
    public IReadOnlyCollection<Role> Roles => _roles.AsReadOnly();

    private Tenant() { }

    public static Tenant Create(string name, string slug, Guid? actorId = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("invalid_tenant_name", "Tenant name is required.");
        if (string.IsNullOrWhiteSpace(slug))
            throw new DomainException("invalid_tenant_slug", "Tenant slug is required.");

        var tenant = new Tenant
        {
            Name = name.Trim(),
            Slug = NormalizeSlug(slug),
            Status = TenantStatus.Active
        };
        tenant.SetCreated(actorId);
        return tenant;
    }

    public void Update(string name, string? slug = null, Guid? actorId = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("invalid_tenant_name", "Tenant name is required.");

        Name = name.Trim();
        if (!string.IsNullOrWhiteSpace(slug))
            Slug = NormalizeSlug(slug);
        SetUpdated(actorId);
    }

    public void Activate(Guid? actorId = null)
    {
        Status = TenantStatus.Active;
        SetUpdated(actorId);
    }

    public void Deactivate(Guid? actorId = null)
    {
        Status = TenantStatus.Inactive;
        SetUpdated(actorId);
    }

    public void Suspend(Guid? actorId = null)
    {
        Status = TenantStatus.Suspended;
        SetUpdated(actorId);
    }

    public bool IsOperational() =>
        !IsDeleted && Status == TenantStatus.Active;

    public void SoftDelete(Guid? actorId = null)
    {
        IsDeleted = true;
        DeletedAtUtc = DateTime.UtcNow;
        DeletedBy = actorId;
        Status = TenantStatus.Inactive;
        SetUpdated(actorId);
    }

    public void Restore()
    {
        IsDeleted = false;
        DeletedAtUtc = null;
        DeletedBy = null;
        SetUpdated();
    }

    private static string NormalizeSlug(string slug) =>
        slug.Trim().ToLowerInvariant()
            .Replace(' ', '-')
            .Replace('_', '-');
}
