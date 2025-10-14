namespace Loop.Dominio.Exceptions;

public abstract class DomainException : Exception
{
    protected DomainException(string message) : base(message){ }
}