using FmcgDms.Domain.Common;
using FmcgDms.Domain.Enums;
using FmcgDms.Domain.Exceptions;

namespace FmcgDms.Domain.Entities;

public sealed class Outlet : Entity, ISoftDeletable
{
    public Guid TenantId { get; private set; }
    public Guid DistributorId { get; private set; }
    public string Code { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public string? Phone { get; private set; }
    public string? Address { get; private set; }
    public string? RegionCode { get; private set; }
    public string? AreaCode { get; private set; }
    public double? Latitude { get; private set; }
    public double? Longitude { get; private set; }
    public EntityStatus Status { get; private set; } = EntityStatus.Active;
    public bool IsDeleted { get; private set; }
    public DateTime? DeletedAtUtc { get; private set; }

    private Outlet() { }

    public static Outlet Create(
        Guid tenantId,
        Guid distributorId,
        string code,
        string name,
        string? phone = null,
        string? address = null,
        string? regionCode = null,
        string? areaCode = null,
        double? latitude = null,
        double? longitude = null,
        Guid? actorId = null)
    {
        if (tenantId == Guid.Empty) throw new DomainException("invalid_tenant", "Tenant is required.");
        if (distributorId == Guid.Empty) throw new DomainException("invalid_distributor", "Distributor is required.");
        if (string.IsNullOrWhiteSpace(code)) throw new DomainException("invalid_code", "Code is required.");
        if (string.IsNullOrWhiteSpace(name)) throw new DomainException("invalid_name", "Name is required.");

        var o = new Outlet
        {
            TenantId = tenantId,
            DistributorId = distributorId,
            Code = code.Trim().ToUpperInvariant(),
            Name = name.Trim(),
            Phone = phone?.Trim(),
            Address = address?.Trim(),
            RegionCode = regionCode?.Trim().ToUpperInvariant(),
            AreaCode = areaCode?.Trim().ToUpperInvariant(),
            Latitude = latitude,
            Longitude = longitude,
            Status = EntityStatus.Active
        };
        o.SetCreated(actorId);
        return o;
    }

    public void Update(
        string name,
        string? phone,
        string? address,
        string? regionCode,
        string? areaCode,
        double? latitude,
        double? longitude,
        Guid? actorId = null)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new DomainException("invalid_name", "Name is required.");
        Name = name.Trim();
        Phone = phone?.Trim();
        Address = address?.Trim();
        RegionCode = regionCode?.Trim().ToUpperInvariant();
        AreaCode = areaCode?.Trim().ToUpperInvariant();
        Latitude = latitude;
        Longitude = longitude;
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
