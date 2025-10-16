using Loop.Aplicacao.Interfaces.Mediator;
using Loop.Dominio.Exceptions;
using Loop.Dominio.Interfaces;

namespace Loop.Aplicacao.Comandos.GestorComandos.AtualizarGestor;

public class AtualizarGestorCommandHandler : IRequestHandler<AtualizarGestorCommand, Unit>
{
    private readonly IGestorRepositorio _gestorRepositorio;
    private readonly IUnitOfWork _unitOfWork;

    public AtualizarGestorCommandHandler(IGestorRepositorio gestorRepositorio, IUnitOfWork unitOfWork)
    {
        _gestorRepositorio = gestorRepositorio;
        _unitOfWork = unitOfWork;
    }

    public async Task<Unit> Handle(AtualizarGestorCommand request, CancellationToken cancellationToken)
    {
        var gestor = await _gestorRepositorio.BuscarPorIdAsync(request.Id);
        if (gestor == null)
        {
            throw new RecursoNaoEncontradoException("Gestor não encontrado.");
        }
        
        gestor.AtualizarInformacoes(request.Nome, request.Setor);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        return Unit.Value;
    }
}