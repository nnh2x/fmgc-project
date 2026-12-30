namespace Authentication.Application.Common.Exceptions;

public class AppException : Exception
{
    public string Code { get; }
    public int StatusCode { get; }

    public AppException(string code, string message, int statusCode = 400) : base(message)
    {
        Code = code;
        StatusCode = statusCode;
    }
}

public sealed class ValidationAppException : AppException
{
    public IDictionary<string, string[]> Errors { get; }

    public ValidationAppException(IDictionary<string, string[]> errors)
        : base("validation_failed", "One or more validation errors occurred.", 400)
    {
        Errors = errors;
    }
}

public sealed class AuthenticationFailedException : AppException
{
    public AuthenticationFailedException(string message = "Invalid email or password.")
        : base("authentication_failed", message, 401)
    {
    }
}

public sealed class MfaRequiredException : AppException
{
    public string MfaToken { get; }

    public MfaRequiredException(string mfaToken)
        : base("mfa_required", "Multi-factor authentication is required.", 403)
    {
        MfaToken = mfaToken;
    }
}
