using Authentication.Domain.Common;

namespace Authentication.Domain.Entities;

public class AuditLog : Entity
{
    public Guid? TenantId { get; private set; }
    public Guid? UserId { get; private set; }
    public Guid? MembershipId { get; private set; }
    public string Action { get; private set; } = null!;
    public string EntityType { get; private set; } = null!;
    public string? EntityId { get; private set; }
    public string? OldValuesJson { get; private set; }
    public string? NewValuesJson { get; private set; }
    public string? IpAddress { get; private set; }
    public string? UserAgent { get; private set; }
    public DateTime OccurredAtUtc { get; private set; } = DateTime.UtcNow;

    private AuditLog() { }

    public static AuditLog Create(
        string action,
        string entityType,
        string? entityId = null,
        Guid? tenantId = null,
        Guid? userId = null,
        Guid? membershipId = null,
        string? oldValuesJson = null,
        string? newValuesJson = null,
        string? ipAddress = null,
        string? userAgent = null)
    {
        return new AuditLog
        {
            Action = action,
            EntityType = entityType,
            EntityId = entityId,
            TenantId = tenantId,
            UserId = userId,
            MembershipId = membershipId,
            OldValuesJson = oldValuesJson,
            NewValuesJson = newValuesJson,
            IpAddress = ipAddress,
            UserAgent = userAgent,
            OccurredAtUtc = DateTime.UtcNow
        };
    }
}
