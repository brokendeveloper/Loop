namespace Loop.Aplicacao.Interfaces.Mediator;

public readonly struct Unit
{
    /// <summary>
    /// Representa um tipo 'void' para uso em contextos genéricos, como o Mediator.
    /// Garante que comandos que não retornam um valor ainda possam cumprir o contrato de IRequest<TResponse>.
    /// </summary>
    public static readonly Unit Value = new();
}