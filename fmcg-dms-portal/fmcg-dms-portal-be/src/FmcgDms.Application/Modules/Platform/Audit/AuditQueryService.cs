using FmcgDms.Application.Authorization;
using FmcgDms.Application.Common.Models;
using FmcgDms.Application.DTOs;
using FmcgDms.Application.Interfaces;
using FmcgDms.Domain.Authorization;

namespace FmcgDms.Application.Modules.Platform.Audit;

public interface IAuditQueryService
{
    Task<PagedResult<AuditEntryDto>> SearchAsync(string? action, string? resourceType, int page, int pageSize, CancellationToken ct = default);
}

public sealed class AuditQueryService(
    IAuditRepository auditRepo,
    IAuthorizationGuard guard) : IAuditQueryService
{
    public async Task<PagedResult<AuditEntryDto>> SearchAsync(string? action, string? resourceType, int page, int pageSize, CancellationToken ct = default)
    {
        guard.RequirePermission(DmsPermissionCatalog.AuditView, DmsPermissionCatalog.ReportView, DmsPermissionCatalog.AdminFull);
        var tenantId = guard.RequireTenantId();
        page = Math.Max(1, page); pageSize = Math.Clamp(pageSize, 1, 100);
        var (items, total) = await auditRepo.SearchAsync(tenantId, action, resourceType, page, pageSize, ct);
        return new PagedResult<AuditEntryDto>
        {
            Items = items.Select(a => new AuditEntryDto(
                a.Id, a.ActorUserId, a.Action, a.ResourceType, a.ResourceId, a.DetailJson, a.CreatedAtUtc)).ToList(),
            Page = page, PageSize = pageSize, TotalCount = total
        };
    }
}
