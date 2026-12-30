using FmcgDms.Domain.Common;
using FmcgDms.Domain.Enums;
using FmcgDms.Domain.Exceptions;

namespace FmcgDms.Domain.Entities;

public sealed class Distributor : Entity, ISoftDeletable
{
    public Guid TenantId { get; private set; }
    public string Code { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public string? TaxCode { get; private set; }
    public string? Phone { get; private set; }
    public string? Email { get; private set; }
    public string? Address { get; private set; }
    public string? RegionCode { get; private set; }
    public EntityStatus Status { get; private set; } = EntityStatus.Active;
    public bool IsDeleted { get; private set; }
    public DateTime? DeletedAtUtc { get; private set; }

    private Distributor() { }

    public static Distributor Create(
        Guid tenantId,
        string code,
        string name,
        string? taxCode = null,
        string? phone = null,
        string? email = null,
        string? address = null,
        string? regionCode = null,
        Guid? actorId = null)
    {
        if (tenantId == Guid.Empty) throw new DomainException("invalid_tenant", "Tenant is required.");
        if (string.IsNullOrWhiteSpace(code)) throw new DomainException("invalid_code", "Code is required.");
        if (string.IsNullOrWhiteSpace(name)) throw new DomainException("invalid_name", "Name is required.");

        var d = new Distributor
        {
            TenantId = tenantId,
            Code = code.Trim().ToUpperInvariant(),
            Name = name.Trim(),
            TaxCode = taxCode?.Trim(),
            Phone = phone?.Trim(),
            Email = email?.Trim().ToLowerInvariant(),
            Address = address?.Trim(),
            RegionCode = regionCode?.Trim().ToUpperInvariant(),
            Status = EntityStatus.Active
        };
        d.SetCreated(actorId);
        return d;
    }

    public void Update(
        string name,
        string? taxCode,
        string? phone,
        string? email,
        string? address,
        string? regionCode,
        Guid? actorId = null)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new DomainException("invalid_name", "Name is required.");
        Name = name.Trim();
        TaxCode = taxCode?.Trim();
        Phone = phone?.Trim();
        Email = email?.Trim().ToLowerInvariant();
        Address = address?.Trim();
        RegionCode = regionCode?.Trim().ToUpperInvariant();
        SetUpdated(actorId);
    }

    public void SetStatus(EntityStatus status, Guid? actorId = null)
    {
        Status = status;
        SetUpdated(actorId);
    }

    public void SoftDelete(Guid? actorId = null)
    {
        if (IsDeleted) return;
        IsDeleted = true;
        DeletedAtUtc = DateTime.UtcNow;
        Status = EntityStatus.Inactive;
        SetUpdated(actorId);
    }
}
