namespace Authentication.Domain.Exceptions;

public sealed class UnauthorizedDomainException : DomainException
{
    public UnauthorizedDomainException(string message = "Unauthorized.")
        : base("unauthorized", message)
    {
    }
}
