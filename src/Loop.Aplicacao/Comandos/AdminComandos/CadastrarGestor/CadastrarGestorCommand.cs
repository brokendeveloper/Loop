using Loop.Aplicacao.Interfaces.Mediator;

namespace Loop.Aplicacao.Comandos.AdminComandos.CadastrarGestor;



/// <summary>
/// Representa o comando para um Admin cadastrar um novo Gestor.
/// Carrega todos os dados necessários para a operação.
/// </summary>
public class CadastrarGestorCommand : IRequest<int>
{
    #region Propriedades

    /// <summary>
    /// Nome do novo gestor.
    /// </summary>
    public string Nome { get; set; }
    
    /// <summary>
    /// Email do novo gestor. Deve ser um usuário válido no serviço de autenticação.
    /// </summary>
    public string Email { get; set; }
    
    public string Setor { get; set; }
    
    /// <summary>
    /// ID do Admin que está realizando a operação.
    /// Em um cenário real, esta informação virá do token do usuário logado.
    /// </summary>
    public int AdminId { get; set; }

    #endregion
}