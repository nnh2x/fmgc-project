using Authentication.Domain.Common;
using Authentication.Domain.Enums;

namespace Authentication.Domain.Entities;

public class SecurityEvent : Entity
{
    public SecurityEventType EventType { get; private set; }
    public Guid? UserId { get; private set; }
    public Guid? TenantId { get; private set; }
    public Guid? SessionId { get; private set; }
    public string Severity { get; private set; } = "Info";
    public string Message { get; private set; } = null!;
    public string? MetadataJson { get; private set; }
    public string? IpAddress { get; private set; }
    public string? UserAgent { get; private set; }
    public DateTime OccurredAtUtc { get; private set; } = DateTime.UtcNow;

    private SecurityEvent() { }

    public static SecurityEvent Create(
        SecurityEventType eventType,
        string message,
        string severity = "Info",
        Guid? userId = null,
        Guid? tenantId = null,
        Guid? sessionId = null,
        string? metadataJson = null,
        string? ipAddress = null,
        string? userAgent = null)
    {
        return new SecurityEvent
        {
            EventType = eventType,
            Message = message,
            Severity = severity,
            UserId = userId,
            TenantId = tenantId,
            SessionId = sessionId,
            MetadataJson = metadataJson,
            IpAddress = ipAddress,
            UserAgent = userAgent,
            OccurredAtUtc = DateTime.UtcNow
        };
    }
}
