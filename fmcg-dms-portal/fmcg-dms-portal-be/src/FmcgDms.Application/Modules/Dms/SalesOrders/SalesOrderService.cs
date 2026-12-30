using FmcgDms.Application.Authorization;
using FmcgDms.Application.Common.Models;
using FmcgDms.Application.DTOs;
using FmcgDms.Application.Interfaces;
using FmcgDms.Domain.Authorization;
using FmcgDms.Domain.Entities;
using FmcgDms.Domain.Exceptions;

namespace FmcgDms.Application.Modules.Dms.SalesOrders;

public interface ISalesOrderService
{
    Task<PagedResult<SalesOrderDto>> SearchAsync(Guid? distributorId, Guid? outletId, int page, int pageSize, CancellationToken ct = default);
    Task<SalesOrderDto> GetAsync(Guid id, CancellationToken ct = default);
    Task<SalesOrderDto> CreateAsync(CreateSalesOrderRequest request, CancellationToken ct = default);
    Task<SalesOrderDto> SubmitAsync(Guid id, CancellationToken ct = default);
    Task<SalesOrderDto> ApproveAsync(Guid id, CancellationToken ct = default);
    Task<SalesOrderDto> CancelAsync(Guid id, CancellationToken ct = default);
}

public sealed class SalesOrderService(
    ISalesOrderRepository orderRepo,
    IOutletRepository outletRepo,
    IDistributorRepository distributorRepo,
    IUnitOfWork uow,
    IAuthorizationGuard guard,
    IDataScopeService scopes,
    ICurrentUser currentUser,
    IAuditService audit) : ISalesOrderService
{
    public async Task<PagedResult<SalesOrderDto>> SearchAsync(Guid? distributorId, Guid? outletId, int page, int pageSize, CancellationToken ct = default)
    {
        guard.RequirePermission(DmsPermissionCatalog.SalesOrderView);
        var tenantId = guard.RequireTenantId();
        var scope = await scopes.GetEffectiveScopesAsync(ct);
        page = Math.Max(1, page); pageSize = Math.Clamp(pageSize, 1, 100);
        var (items, total) = await orderRepo.SearchAsync(
            tenantId, distributorId, outletId,
            scope.IsUnrestricted ? null : scope.DistributorIds, page, pageSize, ct);
        var (dLabels, oLabels) = await Labels(tenantId, items.Select(x => x.DistributorId), items.Select(x => x.OutletId), ct);
        return new PagedResult<SalesOrderDto>
        {
            Items = items.Select(x => Map(x, dLabels, oLabels)).ToList(), Page = page, PageSize = pageSize, TotalCount = total
        };
    }

    public async Task<SalesOrderDto> GetAsync(Guid id, CancellationToken ct = default)
    {
        guard.RequirePermission(DmsPermissionCatalog.SalesOrderView);
        var tenantId = guard.RequireTenantId();
        var entity = await orderRepo.GetByIdAsync(tenantId, id, ct) ?? throw new NotFoundException("SalesOrder", id);
        await scopes.EnsureDistributorAccessAsync(entity.DistributorId, ct);
        return Map(entity);
    }

    public async Task<SalesOrderDto> CreateAsync(CreateSalesOrderRequest request, CancellationToken ct = default)
    {
        guard.RequirePermission(DmsPermissionCatalog.SalesOrderCreate);
        var tenantId = guard.RequireTenantId();
        await scopes.EnsureDistributorAccessAsync(request.DistributorId, ct);
        _ = await distributorRepo.GetByIdAsync(tenantId, request.DistributorId, ct)
            ?? throw new NotFoundException("Distributor", request.DistributorId);
        var outlet = await outletRepo.GetByIdAsync(tenantId, request.OutletId, ct)
            ?? throw new NotFoundException("Outlet", request.OutletId);
        if (outlet.DistributorId != request.DistributorId)
            throw new DomainException("invalid_outlet", "Outlet does not belong to the distributor.");

        var order = SalesOrder.Create(
            tenantId, request.DistributorId, request.OutletId, request.OrderNumber, request.Notes, currentUser.UserId);
        foreach (var line in request.Lines ?? [])
            order.AddLine(line.Sku, line.ProductName, line.Quantity, line.UnitPrice, currentUser.UserId);

        await orderRepo.AddAsync(order, ct);
        await uow.SaveChangesAsync(ct);
        await audit.WriteAsync("sales_order.create", "SalesOrder", order.Id.ToString(), new { order.OrderNumber }, ct);
        return Map(order);
    }

    public async Task<SalesOrderDto> SubmitAsync(Guid id, CancellationToken ct = default)
    {
        guard.RequirePermission(DmsPermissionCatalog.SalesOrderUpdate, DmsPermissionCatalog.SalesOrderCreate);
        var order = await LoadScoped(id, ct);
        order.Submit(guard.RequireUserId());
        await uow.SaveChangesAsync(ct);
        await audit.WriteAsync("sales_order.submit", "SalesOrder", order.Id.ToString(), null, ct);
        return Map(order);
    }

    public async Task<SalesOrderDto> ApproveAsync(Guid id, CancellationToken ct = default)
    {
        guard.RequirePermission(DmsPermissionCatalog.SalesOrderApprove);
        var order = await LoadScoped(id, ct);
        order.Approve(guard.RequireUserId());
        await uow.SaveChangesAsync(ct);
        await audit.WriteAsync("sales_order.approve", "SalesOrder", order.Id.ToString(), null, ct);
        return Map(order);
    }

    public async Task<SalesOrderDto> CancelAsync(Guid id, CancellationToken ct = default)
    {
        guard.RequirePermission(DmsPermissionCatalog.SalesOrderCancel, DmsPermissionCatalog.SalesOrderUpdate);
        var order = await LoadScoped(id, ct);
        order.Cancel(guard.RequireUserId());
        await uow.SaveChangesAsync(ct);
        await audit.WriteAsync("sales_order.cancel", "SalesOrder", order.Id.ToString(), null, ct);
        return Map(order);
    }

    private async Task<SalesOrder> LoadScoped(Guid id, CancellationToken ct)
    {
        var tenantId = guard.RequireTenantId();
        var order = await orderRepo.GetByIdAsync(tenantId, id, ct) ?? throw new NotFoundException("SalesOrder", id);
        await scopes.EnsureDistributorAccessAsync(order.DistributorId, ct);
        return order;
    }

    private static SalesOrderDto Map(SalesOrder o, IReadOnlyDictionary<Guid, string>? dists = null, IReadOnlyDictionary<Guid, string>? outlets = null) => new(
        o.Id, o.OrderNumber, o.DistributorId, o.OutletId, o.Status, o.OrderDateUtc,
        o.TotalAmount, o.Currency, o.Notes,
        o.Lines.Select(l => new SalesOrderLineDto(l.Sku, l.ProductName, l.Quantity, l.UnitPrice, l.LineAmount)).ToList(),
        dists is not null && dists.TryGetValue(o.DistributorId, out var dn) ? dn : null,
        outlets is not null && outlets.TryGetValue(o.OutletId, out var on) ? on : null);

    private async Task<(Dictionary<Guid, string> dists, Dictionary<Guid, string> outlets)> Labels(
        Guid tenantId, IEnumerable<Guid> distIds, IEnumerable<Guid> outletIds, CancellationToken ct)
    {
        var d = new Dictionary<Guid, string>();
        foreach (var id in distIds.Distinct())
        {
            var x = await distributorRepo.GetByIdAsync(tenantId, id, ct);
            if (x is not null) d[id] = x.Code + " — " + x.Name;
        }
        var o = new Dictionary<Guid, string>();
        foreach (var id in outletIds.Distinct())
        {
            var x = await outletRepo.GetByIdAsync(tenantId, id, ct);
            if (x is not null) o[id] = x.Code + " — " + x.Name;
        }
        return (d, o);
    }
}
