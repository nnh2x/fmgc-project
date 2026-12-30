namespace Authentication.Domain.Exceptions;

public sealed class ForbiddenException : DomainException
{
    public ForbiddenException(string message = "Forbidden.")
        : base("forbidden", message)
    {
    }
}
