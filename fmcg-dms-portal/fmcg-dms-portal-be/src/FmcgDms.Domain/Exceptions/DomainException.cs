namespace FmcgDms.Domain.Exceptions;

public class DomainException : Exception
{
    public string Code { get; }
    public DomainException(string code, string message) : base(message) => Code = code;
}

public sealed class NotFoundException : DomainException
{
    public NotFoundException(string message) : base("not_found", message) { }
    public NotFoundException(string entity, object key) : base("not_found", $"{entity} '{key}' was not found.") { }
}

public sealed class ConflictException : DomainException
{
    public ConflictException(string message) : base("conflict", message) { }
}

public sealed class ForbiddenException : DomainException
{
    public ForbiddenException(string message = "Access denied.") : base("forbidden", message) { }
}

public sealed class UnauthorizedDomainException : DomainException
{
    public UnauthorizedDomainException(string message = "Unauthorized.") : base("unauthorized", message) { }
}
