using Loop.Aplicacao.Interfaces.Mediator;

namespace Loop.Aplicacao.Comandos.GestorComandos.AtualizarGestor;

public class AtualizarGestorCommand : IRequest<Unit>
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public string Setor { get; set; }
}