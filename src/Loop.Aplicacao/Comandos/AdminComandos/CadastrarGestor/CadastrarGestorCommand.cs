namespace Loop.Aplicacao.Comandos.AdminComandos.CadastrarGestor;

using MediatR;

public class CadastrarGestorCommand : IRequest<int>
{
    #region Propriedades

    public string Nome { get; set; }
    
    public string Email { get; set; }
    
    public int AdminId { get; set; }

    #endregion
}