using Authentication.Domain.Common;

namespace Authentication.Domain.Entities;

public class LoginAttempt : Entity
{
    public string Email { get; private set; } = null!;
    public Guid? UserId { get; private set; }
    public Guid? TenantId { get; private set; }
    public bool Succeeded { get; private set; }
    public string? FailureReason { get; private set; }
    public string? IpAddress { get; private set; }
    public string? UserAgent { get; private set; }
    public DateTime AttemptedAtUtc { get; private set; } = DateTime.UtcNow;

    private LoginAttempt() { }

    public static LoginAttempt Success(
        string email,
        Guid userId,
        Guid? tenantId,
        string? ipAddress,
        string? userAgent)
    {
        return new LoginAttempt
        {
            Email = email.Trim().ToLowerInvariant(),
            UserId = userId,
            TenantId = tenantId,
            Succeeded = true,
            IpAddress = ipAddress,
            UserAgent = userAgent,
            AttemptedAtUtc = DateTime.UtcNow
        };
    }

    public static LoginAttempt Failure(
        string email,
        string failureReason,
        Guid? userId = null,
        Guid? tenantId = null,
        string? ipAddress = null,
        string? userAgent = null)
    {
        return new LoginAttempt
        {
            Email = email.Trim().ToLowerInvariant(),
            UserId = userId,
            TenantId = tenantId,
            Succeeded = false,
            FailureReason = failureReason,
            IpAddress = ipAddress,
            UserAgent = userAgent,
            AttemptedAtUtc = DateTime.UtcNow
        };
    }
}
