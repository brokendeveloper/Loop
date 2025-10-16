using Loop.Aplicacao.Interfaces.Mediator;

namespace Loop.Aplicacao.Behaviors;

public interface IPipelineBehavior<in TRequest, TResponse> where TRequest : IRequest<TResponse>
{
    Task<TResponse> Handle(TRequest request, CancellationToken cancellationToken,
        RequestHandlerDelegate<TResponse> next);
}