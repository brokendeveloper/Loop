namespace Loop.Dominio.Exceptions;

public class ConflitoDeRecursoException : DomainException
{
    public ConflitoDeRecursoException(string message) : base(message) { }
}