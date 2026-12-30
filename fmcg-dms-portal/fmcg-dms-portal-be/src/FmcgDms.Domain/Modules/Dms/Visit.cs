using FmcgDms.Domain.Common;
using FmcgDms.Domain.Enums;
using FmcgDms.Domain.Exceptions;

namespace FmcgDms.Domain.Entities;

public sealed class Visit : Entity
{
    public Guid TenantId { get; private set; }
    public Guid DistributorId { get; private set; }
    public Guid OutletId { get; private set; }
    public Guid? SalesRouteId { get; private set; }
    public Guid SalesRepUserId { get; private set; }
    public DateTime PlannedAtUtc { get; private set; }
    public DateTime? CheckInAtUtc { get; private set; }
    public DateTime? CheckOutAtUtc { get; private set; }
    public VisitStatus Status { get; private set; } = VisitStatus.Planned;
    public string? Notes { get; private set; }
    public double? CheckInLatitude { get; private set; }
    public double? CheckInLongitude { get; private set; }

    private Visit() { }

    public static Visit Create(
        Guid tenantId, Guid distributorId, Guid outletId, Guid salesRepUserId,
        DateTime plannedAtUtc, Guid? salesRouteId = null, string? notes = null, Guid? actorId = null)
    {
        if (tenantId == Guid.Empty) throw new DomainException("invalid_tenant", "Tenant is required.");
        if (salesRepUserId == Guid.Empty) throw new DomainException("invalid_rep", "Sales rep is required.");

        var v = new Visit
        {
            TenantId = tenantId,
            DistributorId = distributorId,
            OutletId = outletId,
            SalesRouteId = salesRouteId,
            SalesRepUserId = salesRepUserId,
            PlannedAtUtc = plannedAtUtc,
            Notes = notes?.Trim(),
            Status = VisitStatus.Planned
        };
        v.SetCreated(actorId);
        return v;
    }

    public void CheckIn(double? lat, double? lng, Guid actorId)
    {
        if (Status is not VisitStatus.Planned)
            throw new DomainException("invalid_status", "Only planned visits can be checked in.");
        Status = VisitStatus.InProgress;
        CheckInAtUtc = DateTime.UtcNow;
        CheckInLatitude = lat;
        CheckInLongitude = lng;
        SetUpdated(actorId);
    }

    public void Complete(string? notes, Guid actorId)
    {
        if (Status is not (VisitStatus.Planned or VisitStatus.InProgress))
            throw new DomainException("invalid_status", "Visit cannot be completed in current status.");
        Status = VisitStatus.Completed;
        CheckOutAtUtc = DateTime.UtcNow;
        if (!string.IsNullOrWhiteSpace(notes)) Notes = notes.Trim();
        SetUpdated(actorId);
    }

    public void Skip(string? reason, Guid actorId)
    {
        if (Status is VisitStatus.Completed or VisitStatus.Cancelled)
            throw new DomainException("invalid_status", "Visit cannot be skipped.");
        Status = VisitStatus.Skipped;
        Notes = reason?.Trim() ?? Notes;
        SetUpdated(actorId);
    }

    public void Cancel(Guid actorId)
    {
        if (Status is VisitStatus.Completed)
            throw new DomainException("invalid_status", "Completed visit cannot be cancelled.");
        Status = VisitStatus.Cancelled;
        SetUpdated(actorId);
    }
}
