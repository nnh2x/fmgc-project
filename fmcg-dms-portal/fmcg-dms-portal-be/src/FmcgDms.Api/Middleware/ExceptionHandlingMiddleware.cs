using System.Net;
using System.Text.Json;
using FluentValidation;
using FmcgDms.Application.Common.Exceptions;
using FmcgDms.Application.Common.Models;
using FmcgDms.Domain.Exceptions;

namespace FmcgDms.Api.Middleware;

public sealed class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task InvokeAsync(HttpContext context)
    {
        try { await next(context); }
        catch (Exception ex) { await WriteErrorAsync(context, ex); }
    }

    private async Task WriteErrorAsync(HttpContext context, Exception exception)
    {
        var traceId = context.TraceIdentifier;
        var (status, code, message, errors) = Map(exception);
        if (status >= 500) logger.LogError(exception, "Unhandled {TraceId}", traceId);
        else logger.LogWarning(exception, "Handled {Code} {TraceId}", code, traceId);

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = status;
        await context.Response.WriteAsync(JsonSerializer.Serialize(ApiResponse<object>.Fail(message, errors, traceId), JsonOptions));
    }

    private static (int, string, string, IReadOnlyList<ApiError>?) Map(Exception ex) => ex switch
    {
        ValidationException fv => (400, "validation_failed", "Validation failed.",
            fv.Errors.Select(e => ApiError.Create("validation_failed", e.ErrorMessage, e.PropertyName)).ToList()),
        ValidationAppException va => (va.StatusCode, va.Code, va.Message,
            va.Errors.SelectMany(kv => kv.Value.Select(m => ApiError.Create(va.Code, m, kv.Key))).ToList()),
        AppException app => (app.StatusCode, app.Code, app.Message, [ApiError.Create(app.Code, app.Message)]),
        UnauthorizedDomainException u => (401, u.Code, u.Message, [ApiError.Create(u.Code, u.Message)]),
        ForbiddenException f => (403, f.Code, f.Message, [ApiError.Create(f.Code, f.Message)]),
        NotFoundException n => (404, n.Code, n.Message, [ApiError.Create(n.Code, n.Message)]),
        ConflictException c => (409, c.Code, c.Message, [ApiError.Create(c.Code, c.Message)]),
        DomainException d => (400, d.Code, d.Message, [ApiError.Create(d.Code, d.Message)]),
        _ => (500, "internal_error", "An unexpected error occurred.", null)
    };
}
