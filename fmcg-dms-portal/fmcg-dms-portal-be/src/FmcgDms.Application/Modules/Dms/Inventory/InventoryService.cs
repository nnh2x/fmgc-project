using FmcgDms.Application.Authorization;
using FmcgDms.Application.Common.Models;
using FmcgDms.Application.DTOs;
using FmcgDms.Application.Interfaces;
using FmcgDms.Domain.Authorization;
using FmcgDms.Domain.Entities;
using FmcgDms.Domain.Exceptions;

namespace FmcgDms.Application.Modules.Dms.Inventory;

public interface IInventoryService
{
    Task<PagedResult<InventoryBalanceDto>> SearchAsync(Guid? distributorId, string? search, int page, int pageSize, CancellationToken ct = default);
    Task<InventoryBalanceDto> UpsertAsync(UpsertInventoryRequest request, CancellationToken ct = default);
    Task<InventoryBalanceDto> AdjustAsync(Guid id, AdjustInventoryRequest request, CancellationToken ct = default);
}

public sealed class InventoryService(
    IInventoryRepository inventoryRepo,
    IDistributorRepository distributorRepo,
    IUnitOfWork uow,
    IAuthorizationGuard guard,
    IDataScopeService scopes,
    ICurrentUser currentUser,
    IAuditService audit) : IInventoryService
{
    public async Task<PagedResult<InventoryBalanceDto>> SearchAsync(Guid? distributorId, string? search, int page, int pageSize, CancellationToken ct = default)
    {
        guard.RequirePermission(DmsPermissionCatalog.InventoryView);
        var tenantId = guard.RequireTenantId();
        var scope = await scopes.GetEffectiveScopesAsync(ct);
        page = Math.Max(1, page); pageSize = Math.Clamp(pageSize, 1, 100);
        var (items, total) = await inventoryRepo.SearchAsync(
            tenantId, distributorId, search,
            scope.IsUnrestricted ? null : scope.DistributorIds, page, pageSize, ct);
        var dLabels = new Dictionary<Guid, string>();
        foreach (var id in items.Select(x => x.DistributorId).Distinct())
        {
            var d = await distributorRepo.GetByIdAsync(tenantId, id, ct);
            if (d is not null) dLabels[id] = d.Code + " — " + d.Name;
        }
        return new PagedResult<InventoryBalanceDto>
        {
            Items = items.Select(x => Map(x, dLabels)).ToList(), Page = page, PageSize = pageSize, TotalCount = total
        };
    }

    public async Task<InventoryBalanceDto> UpsertAsync(UpsertInventoryRequest request, CancellationToken ct = default)
    {
        guard.RequirePermission(DmsPermissionCatalog.InventoryAdjust);
        var tenantId = guard.RequireTenantId();
        await scopes.EnsureDistributorAccessAsync(request.DistributorId, ct);
        _ = await distributorRepo.GetByIdAsync(tenantId, request.DistributorId, ct)
            ?? throw new NotFoundException("Distributor", request.DistributorId);

        var existing = await inventoryRepo.GetBySkuAsync(tenantId, request.DistributorId, request.Sku, ct);
        if (existing is null)
        {
            existing = InventoryBalance.Create(
                tenantId, request.DistributorId, request.Sku, request.ProductName,
                request.OnHandQty, request.Uom ?? "EA", currentUser.UserId);
            await inventoryRepo.AddAsync(existing, ct);
        }
        else
        {
            existing.SetOnHand(request.OnHandQty, currentUser.UserId);
        }

        await uow.SaveChangesAsync(ct);
        await audit.WriteAsync("inventory.upsert", "InventoryBalance", existing.Id.ToString(),
            new { existing.Sku, existing.OnHandQty }, ct);
        return Map(existing);
    }

    public async Task<InventoryBalanceDto> AdjustAsync(Guid id, AdjustInventoryRequest request, CancellationToken ct = default)
    {
        guard.RequirePermission(DmsPermissionCatalog.InventoryAdjust);
        var tenantId = guard.RequireTenantId();
        var item = await inventoryRepo.GetByIdAsync(tenantId, id, ct) ?? throw new NotFoundException("InventoryBalance", id);
        await scopes.EnsureDistributorAccessAsync(item.DistributorId, ct);
        item.Adjust(request.Delta, currentUser.UserId);
        await uow.SaveChangesAsync(ct);
        await audit.WriteAsync("inventory.adjust", "InventoryBalance", item.Id.ToString(),
            new { request.Delta, item.OnHandQty }, ct);
        return Map(item);
    }

    private static InventoryBalanceDto Map(InventoryBalance i, IReadOnlyDictionary<Guid, string>? dists = null) => new(
        i.Id, i.DistributorId, i.Sku, i.ProductName, i.OnHandQty, i.ReservedQty, i.AvailableQty, i.Uom,
        dists is not null && dists.TryGetValue(i.DistributorId, out var n) ? n : null);
}
