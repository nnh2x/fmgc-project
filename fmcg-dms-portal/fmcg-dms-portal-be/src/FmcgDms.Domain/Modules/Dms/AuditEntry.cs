using FmcgDms.Domain.Common;

namespace FmcgDms.Domain.Entities;

public sealed class AuditEntry : Entity
{
    public Guid TenantId { get; private set; }
    public Guid? ActorUserId { get; private set; }
    public string Action { get; private set; } = null!;
    public string ResourceType { get; private set; } = null!;
    public string? ResourceId { get; private set; }
    public string? DetailJson { get; private set; }
    public string? IpAddress { get; private set; }

    private AuditEntry() { }

    public static AuditEntry Create(
        Guid tenantId,
        Guid? actorUserId,
        string action,
        string resourceType,
        string? resourceId,
        string? detailJson = null,
        string? ipAddress = null)
    {
        return new AuditEntry
        {
            TenantId = tenantId,
            ActorUserId = actorUserId,
            Action = action,
            ResourceType = resourceType,
            ResourceId = resourceId,
            DetailJson = detailJson,
            IpAddress = ipAddress
        };
    }
}
