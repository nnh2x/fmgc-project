namespace Authentication.Application.Interfaces;

public interface ITenantContext
{
    Guid? TenantId { get; }
    Guid? UserId { get; }
    Guid? MembershipId { get; }
    Guid? SessionId { get; }
    bool IsAuthenticated { get; }
    IReadOnlyCollection<string> Roles { get; }
    IReadOnlyCollection<string> Permissions { get; }
    bool HasPermission(string permission);
}

public interface ITenantContextAccessor
{
    ITenantContext Current { get; }
}

public interface ITenantContextSetter
{
    void Set(Guid userId, Guid? tenantId, Guid? membershipId, Guid? sessionId, IEnumerable<string>? roles = null, IEnumerable<string>? permissions = null);
    void Clear();
}
