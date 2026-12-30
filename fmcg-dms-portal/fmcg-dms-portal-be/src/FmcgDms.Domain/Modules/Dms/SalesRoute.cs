using FmcgDms.Domain.Common;
using FmcgDms.Domain.Enums;
using FmcgDms.Domain.Exceptions;

namespace FmcgDms.Domain.Entities;

/// <summary>Sales route / territory path for field force.</summary>
public sealed class SalesRoute : Entity, ISoftDeletable
{
    public Guid TenantId { get; private set; }
    public Guid DistributorId { get; private set; }
    public string Code { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public string? RegionCode { get; private set; }
    public Guid? AssignedSalesRepUserId { get; private set; }
    public EntityStatus Status { get; private set; } = EntityStatus.Active;
    public bool IsDeleted { get; private set; }
    public DateTime? DeletedAtUtc { get; private set; }

    private readonly List<SalesRouteOutlet> _outlets = [];
    public IReadOnlyCollection<SalesRouteOutlet> Outlets => _outlets;

    private SalesRoute() { }

    public static SalesRoute Create(
        Guid tenantId, Guid distributorId, string code, string name,
        string? regionCode = null, Guid? salesRepUserId = null, Guid? actorId = null)
    {
        if (tenantId == Guid.Empty) throw new DomainException("invalid_tenant", "Tenant is required.");
        if (distributorId == Guid.Empty) throw new DomainException("invalid_distributor", "Distributor is required.");
        if (string.IsNullOrWhiteSpace(code)) throw new DomainException("invalid_code", "Code is required.");
        if (string.IsNullOrWhiteSpace(name)) throw new DomainException("invalid_name", "Name is required.");

        var r = new SalesRoute
        {
            TenantId = tenantId,
            DistributorId = distributorId,
            Code = code.Trim().ToUpperInvariant(),
            Name = name.Trim(),
            RegionCode = regionCode?.Trim().ToUpperInvariant(),
            AssignedSalesRepUserId = salesRepUserId,
            Status = EntityStatus.Active
        };
        r.SetCreated(actorId);
        return r;
    }

    public void Update(string name, string? regionCode, Guid? salesRepUserId, Guid? actorId = null)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new DomainException("invalid_name", "Name is required.");
        Name = name.Trim();
        RegionCode = regionCode?.Trim().ToUpperInvariant();
        AssignedSalesRepUserId = salesRepUserId;
        SetUpdated(actorId);
    }

    public void AssignOutlet(Guid outletId, int sequence, Guid? actorId = null)
    {
        if (_outlets.Any(o => o.OutletId == outletId))
            throw new ConflictException("Outlet already on this route.");
        _outlets.Add(SalesRouteOutlet.Create(Id, outletId, sequence));
        SetUpdated(actorId);
    }

    public void ReplaceOutlets(IReadOnlyList<Guid> outletIds, Guid? actorId = null)
    {
        _outlets.Clear();
        var seq = 1;
        foreach (var oid in outletIds.Distinct())
            _outlets.Add(SalesRouteOutlet.Create(Id, oid, seq++));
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

public sealed class SalesRouteOutlet : Entity
{
    public Guid SalesRouteId { get; private set; }
    public Guid OutletId { get; private set; }
    public int Sequence { get; private set; }

    private SalesRouteOutlet() { }

    internal static SalesRouteOutlet Create(Guid routeId, Guid outletId, int sequence) => new()
    {
        SalesRouteId = routeId,
        OutletId = outletId,
        Sequence = sequence
    };
}
