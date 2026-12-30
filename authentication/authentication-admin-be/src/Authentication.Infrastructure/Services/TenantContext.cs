using Authentication.Application.Interfaces;

namespace Authentication.Infrastructure.Services;

public sealed class TenantContext : ITenantContext, ITenantContextAccessor, ITenantContextSetter
{
    private Guid? _tenantId;
    private Guid? _userId;
    private Guid? _membershipId;
    private Guid? _sessionId;
    private IReadOnlyCollection<string> _roles = Array.Empty<string>();
    private IReadOnlyCollection<string> _permissions = Array.Empty<string>();

    public Guid? TenantId => _tenantId;
    public Guid? UserId => _userId;
    public Guid? MembershipId => _membershipId;
    public Guid? SessionId => _sessionId;
    public bool IsAuthenticated => _userId.HasValue;
    public IReadOnlyCollection<string> Roles => _roles;
    public IReadOnlyCollection<string> Permissions => _permissions;

    public ITenantContext Current => this;

    public bool HasPermission(string permission) =>
        _permissions.Contains(permission, StringComparer.OrdinalIgnoreCase);

    public void Set(
        Guid userId,
        Guid? tenantId,
        Guid? membershipId,
        Guid? sessionId,
        IEnumerable<string>? roles = null,
        IEnumerable<string>? permissions = null)
    {
        _userId = userId;
        _tenantId = tenantId;
        _membershipId = membershipId;
        _sessionId = sessionId;
        _roles = roles?.ToArray() ?? Array.Empty<string>();
        _permissions = permissions?.ToArray() ?? Array.Empty<string>();
    }

    public void Clear()
    {
        _userId = null;
        _tenantId = null;
        _membershipId = null;
        _sessionId = null;
        _roles = Array.Empty<string>();
        _permissions = Array.Empty<string>();
    }
}
