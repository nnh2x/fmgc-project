namespace Authentication.Application.Interfaces;

public interface IPermissionService
{
    Task<IReadOnlyCollection<string>> GetEffectivePermissionsAsync(
        Guid membershipId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<string>> GetRoleNamesAsync(
        Guid membershipId,
        CancellationToken cancellationToken = default);

    Task<bool> HasPermissionAsync(
        Guid membershipId,
        string permissionCode,
        CancellationToken cancellationToken = default);
}
