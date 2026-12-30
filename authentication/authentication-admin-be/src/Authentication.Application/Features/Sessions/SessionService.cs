using Authentication.Application.Common.Exceptions;
using Authentication.Application.DTOs;
using Authentication.Application.Interfaces;
using Authentication.Domain.Enums;

namespace Authentication.Application.Features.Sessions;

public interface ISessionService
{
    Task<IReadOnlyList<SessionDto>> ListAsync(Guid userId, string? currentSessionId, CancellationToken ct = default);
    Task RevokeAsync(Guid userId, Guid sessionId, CancellationToken ct = default);
}

public sealed class SessionService : ISessionService
{
    private readonly ISessionRepository _sessions;
    private readonly ISecurityEventRepository _securityEvents;
    private readonly IUnitOfWork _uow;

    public SessionService(
        ISessionRepository sessions,
        ISecurityEventRepository securityEvents,
        IUnitOfWork uow)
    {
        _sessions = sessions;
        _securityEvents = securityEvents;
        _uow = uow;
    }

    public async Task<IReadOnlyList<SessionDto>> ListAsync(Guid userId, string? currentSessionId, CancellationToken ct = default)
    {
        var sessions = await _sessions.GetActiveByUserIdAsync(userId, ct);
        return sessions.Select(s => new SessionDto(
            s.Id,
            s.SessionId,
            s.TenantId,
            s.DeviceName,
            s.IpAddress,
            s.LastActivityAtUtc,
            s.ExpiresAtUtc,
            currentSessionId is not null && s.SessionId == currentSessionId)).ToList();
    }

    public async Task RevokeAsync(Guid userId, Guid sessionId, CancellationToken ct = default)
    {
        var session = await _sessions.GetByIdAsync(sessionId, ct)
            ?? throw new AppException("not_found", "Session not found.", 404);

        if (session.UserId != userId)
            throw new AppException("not_found", "Session not found.", 404);

        session.Revoke("user_revoked");
        _sessions.Update(session);

        await _securityEvents.AddAsync(Domain.Entities.SecurityEvent.Create(
            SecurityEventType.SessionRevoked,
            "Session revoked by user.",
            userId: userId,
            sessionId: session.Id), ct);

        await _uow.SaveChangesAsync(ct);
    }
}
