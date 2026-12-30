using FmcgDms.Domain.Entities;
using FmcgDms.Domain.Enums;

namespace FmcgDms.Application.Interfaces;

public interface IDistributorRepository
{
    Task<Distributor?> GetByIdAsync(Guid tenantId, Guid id, CancellationToken ct = default);
    Task<Distributor?> GetByCodeAsync(Guid tenantId, string code, CancellationToken ct = default);
    Task<(IReadOnlyList<Distributor> Items, long Total)> SearchAsync(
        Guid tenantId, string? search, IReadOnlyCollection<Guid>? distributorFilter,
        IReadOnlyCollection<string>? regionFilter, int page, int pageSize, CancellationToken ct = default);
    Task AddAsync(Distributor entity, CancellationToken ct = default);
}

public interface IOutletRepository
{
    Task<Outlet?> GetByIdAsync(Guid tenantId, Guid id, CancellationToken ct = default);
    Task<Outlet?> GetByCodeAsync(Guid tenantId, string code, CancellationToken ct = default);
    Task<(IReadOnlyList<Outlet> Items, long Total)> SearchAsync(
        Guid tenantId, Guid? distributorId, string? search,
        IReadOnlyCollection<Guid>? distributorFilter, IReadOnlyCollection<string>? regionFilter,
        int page, int pageSize, CancellationToken ct = default);
    Task AddAsync(Outlet entity, CancellationToken ct = default);
}

public interface ISalesOrderRepository
{
    Task<SalesOrder?> GetByIdAsync(Guid tenantId, Guid id, CancellationToken ct = default);
    Task<(IReadOnlyList<SalesOrder> Items, long Total)> SearchAsync(
        Guid tenantId, Guid? distributorId, Guid? outletId,
        IReadOnlyCollection<Guid>? distributorFilter, int page, int pageSize, CancellationToken ct = default);
    Task AddAsync(SalesOrder entity, CancellationToken ct = default);
}

public interface ISalesRouteRepository
{
    Task<SalesRoute?> GetByIdAsync(Guid tenantId, Guid id, CancellationToken ct = default);
    Task<SalesRoute?> GetByCodeAsync(Guid tenantId, string code, CancellationToken ct = default);
    Task<(IReadOnlyList<SalesRoute> Items, long Total)> SearchAsync(
        Guid tenantId, Guid? distributorId, IReadOnlyCollection<Guid>? distributorFilter,
        int page, int pageSize, CancellationToken ct = default);
    Task AddAsync(SalesRoute entity, CancellationToken ct = default);
}

public interface IVisitRepository
{
    Task<Visit?> GetByIdAsync(Guid tenantId, Guid id, CancellationToken ct = default);
    Task<(IReadOnlyList<Visit> Items, long Total)> SearchAsync(
        Guid tenantId, Guid? distributorId, Guid? outletId, Guid? salesRepUserId,
        VisitStatus? status, IReadOnlyCollection<Guid>? distributorFilter,
        int page, int pageSize, CancellationToken ct = default);
    Task AddAsync(Visit entity, CancellationToken ct = default);
}

public interface IInventoryRepository
{
    Task<InventoryBalance?> GetByIdAsync(Guid tenantId, Guid id, CancellationToken ct = default);
    Task<InventoryBalance?> GetBySkuAsync(Guid tenantId, Guid distributorId, string sku, CancellationToken ct = default);
    Task<(IReadOnlyList<InventoryBalance> Items, long Total)> SearchAsync(
        Guid tenantId, Guid? distributorId, string? search,
        IReadOnlyCollection<Guid>? distributorFilter, int page, int pageSize, CancellationToken ct = default);
    Task AddAsync(InventoryBalance entity, CancellationToken ct = default);
}

public interface IUserDataScopeRepository
{
    Task<IReadOnlyList<UserDataScope>> ListActiveForUserAsync(Guid tenantId, Guid userId, CancellationToken ct = default);
    Task AddAsync(UserDataScope entity, CancellationToken ct = default);
    Task<UserDataScope?> GetByIdAsync(Guid tenantId, Guid id, CancellationToken ct = default);
    Task<(IReadOnlyList<UserDataScope> Items, long Total)> ListByUserAsync(
        Guid tenantId, Guid userId, int page, int pageSize, CancellationToken ct = default);
}

public interface IAuditRepository
{
    Task AddAsync(AuditEntry entry, CancellationToken ct = default);
    Task<(IReadOnlyList<AuditEntry> Items, long Total)> SearchAsync(
        Guid tenantId, string? action, string? resourceType, int page, int pageSize, CancellationToken ct = default);
}
