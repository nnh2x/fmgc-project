using System.Text.Json;
using FmcgDms.Application.Interfaces;
using FmcgDms.Domain.Entities;
using Microsoft.AspNetCore.Http;

namespace FmcgDms.Infrastructure.Modules.Platform;

public sealed class AuditService(
    IAuditRepository auditRepo,
    IUnitOfWork uow,
    ICurrentUser currentUser,
    ITenantContext tenantContext,
    IHttpContextAccessor http) : IAuditService
{
    public async Task WriteAsync(string action, string resourceType, string? resourceId, object? detail = null, CancellationToken ct = default)
    {
        var tenantId = tenantContext.TenantId ?? currentUser.TenantId ?? Guid.Empty;
        if (tenantId == Guid.Empty) return;

        var entry = AuditEntry.Create(
            tenantId,
            currentUser.UserId,
            action,
            resourceType,
            resourceId,
            detail is null ? null : JsonSerializer.Serialize(detail),
            http.HttpContext?.Connection.RemoteIpAddress?.ToString());

        await auditRepo.AddAsync(entry, ct);
        await uow.SaveChangesAsync(ct);
    }
}
