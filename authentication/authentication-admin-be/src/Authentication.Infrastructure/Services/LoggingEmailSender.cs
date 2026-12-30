using Authentication.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace Authentication.Infrastructure.Services;

/// <summary>
/// Development email sender that logs messages. Replace with SMTP/SendGrid in production.
/// </summary>
public sealed class LoggingEmailSender(ILogger<LoggingEmailSender> logger) : IEmailSender
{
    public Task SendAsync(string to, string subject, string htmlBody, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("EMAIL to={To} subject={Subject} body={Body}", to, subject, htmlBody);
        return Task.CompletedTask;
    }
}
