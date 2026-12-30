namespace FmcgDms.Application.Common.Exceptions;

public class AppException : Exception
{
    public int StatusCode { get; }
    public string Code { get; }

    public AppException(int statusCode, string code, string message) : base(message)
    {
        StatusCode = statusCode;
        Code = code;
    }
}

public sealed class ValidationAppException : AppException
{
    public IReadOnlyDictionary<string, string[]> Errors { get; }
    public ValidationAppException(IReadOnlyDictionary<string, string[]> errors)
        : base(400, "validation_failed", "One or more validation errors occurred.")
        => Errors = errors;
}
