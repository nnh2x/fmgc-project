namespace Authentication.Domain.Exceptions;

public sealed class ConflictException : DomainException
{
    public ConflictException(string message)
        : base("conflict", message)
    {
    }
}
