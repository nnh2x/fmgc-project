using System.Net;
using System.Text.Json;
using FluentValidation;
using Authentication.Application.Common.Exceptions;
using Authentication.Application.Common.Models;
using Authentication.Domain.Exceptions;

namespace Authentication.Api.Middleware;

public sealed class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            await WriteErrorAsync(context, ex);
        }
    }

    private async Task WriteErrorAsync(HttpContext context, Exception exception)
    {
        var traceId = context.TraceIdentifier;
        var (status, code, message, errors) = Map(exception);

        if (status >= 500)
            logger.LogError(exception, "Unhandled exception {TraceId}", traceId);
        else
            logger.LogWarning(exception, "Handled exception {Code} {TraceId}", code, traceId);

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = status;

        var body = ApiResponse<object>.Fail(message, errors, traceId);
        await context.Response.WriteAsync(JsonSerializer.Serialize(body, JsonOptions));
    }

    private static (int Status, string Code, string Message, IReadOnlyList<ApiError>? Errors) Map(Exception ex) =>
        ex switch
        {
            ValidationException fv => (
                (int)HttpStatusCode.BadRequest,
                "validation_failed",
                "One or more validation errors occurred.",
                fv.Errors.Select(e => ApiError.Create("validation_failed", e.ErrorMessage, e.PropertyName)).ToList()),
            ValidationAppException va => (
                va.StatusCode,
                va.Code,
                va.Message,
                va.Errors.SelectMany(kv => kv.Value.Select(m => ApiError.Create(va.Code, m, kv.Key))).ToList()),
            MfaRequiredException mfa => (
                mfa.StatusCode,
                mfa.Code,
                mfa.Message,
                [ApiError.Create(mfa.Code, mfa.MfaToken, "mfaToken")]),
            AppException app => (app.StatusCode, app.Code, app.Message, [ApiError.Create(app.Code, app.Message)]),
            UnauthorizedDomainException u => (401, u.Code, u.Message, [ApiError.Create(u.Code, u.Message)]),
            ForbiddenException f => (403, f.Code, f.Message, [ApiError.Create(f.Code, f.Message)]),
            NotFoundException n => (404, n.Code, n.Message, [ApiError.Create(n.Code, n.Message)]),
            ConflictException c => (409, c.Code, c.Message, [ApiError.Create(c.Code, c.Message)]),
            DomainException d => (400, d.Code, d.Message, [ApiError.Create(d.Code, d.Message)]),
            _ => (500, "internal_error", "An unexpected error occurred.", null)
        };
}
