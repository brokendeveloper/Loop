using Loop.Dominio.Base;

namespace Loop.Dominio.Entidades;

/// <summary>
/// Representa um estagiário do sistema.
/// Responsável por armazenar informações pessoais, setor de atuação,
/// gestor responsável e registros de ponto e solicitações de ajuste.
/// Herda propriedades e comportamentos básicos de <see cref="EntidadeBase"/>.
/// </summary>
public class Estagiario : EntidadeBase
{
    #region Propriedades

    /// <summary>
    /// Nome completo do estagiário.
    /// </summary>
    public string Nome { get; private set; }

    /// <summary>
    /// Endereço de e-mail do estagiário.
    /// Utilizado para autenticação e comunicação.
    /// </summary>
    public string Email { get; private set; }

    /// <summary>
    /// Identificador externo do estagiário.
    /// Pode ser utilizado para integração com sistemas externos.
    /// </summary>
    public string IdExterno { get; private set; }

    /// <summary>
    /// Nome do setor onde o estagiário atua.
    /// Importante para organização interna e alocação de tarefas.
    /// </summary>
    public string Setor { get; private set; }

    #endregion

    #region Relacionamentos

    /// <summary>
    /// Identificador do gestor responsável pelo estagiário.
    /// Utilizado para associar o estagiário ao seu gestor direto.
    /// </summary>
    public int GestorId { get; private set; }

    /// <summary>
    /// Referência ao objeto Gestor responsável.
    /// Permite acesso aos dados do gestor associado.
    /// </summary>
    public virtual Gestor Gestor { get; private set; }

    /// <summary>
    /// Lista interna de registros de ponto do estagiário.
    /// Utiliza encapsulamento para proteger a lista de modificações externas.
    /// </summary>
    private readonly List<RegistroPonto> _registrosDePontos = new();

    /// <summary>
    /// Coleção somente leitura dos registros de ponto do estagiário.
    /// Garante que a lista não seja alterada fora da classe.
    /// </summary>
    public IReadOnlyCollection<RegistroPonto> RegistrosDePontos => _registrosDePontos.AsReadOnly();

    /// <summary>
    /// Lista interna de solicitações de ajuste feitas pelo estagiário.
    /// Utiliza encapsulamento para proteger a lista de modificações externas.
    /// </summary>
    private readonly List<SolicitacaoAjuste> _solicitacoesDeAjustes = new();

    /// <summary>
    /// Coleção somente leitura das solicitações de ajuste do estagiário.
    /// Garante que a lista não seja alterada fora da classe.
    /// </summary>
    public IReadOnlyCollection<SolicitacaoAjuste> SolicitacoesDeAjustes => _solicitacoesDeAjustes.AsReadOnly();

    #endregion

    #region Construtores

    /// <summary>
    /// Construtor privado utilizado pelo Entity Framework ou mecanismos de serialização.
    /// Impede a criação de instâncias sem fornecer os dados obrigatórios.
    /// </summary>
    private Estagiario(){}

    /// <summary>
    /// Cria uma nova instância de <see cref="Estagiario"/> com os dados obrigatórios.
    /// </summary>
    /// <param name="nome">Nome completo do estagiário.</param>
    /// <param name="email">E-mail do estagiário.</param>
    /// <param name="idExterno">Identificador externo para integrações.</param>
    /// <param name="setor">Setor de atuação do estagiário.</param>
    /// <param name="gestorId">Identificador do gestor responsável.</param>
    public Estagiario(string nome, string email, string idExterno, string setor, int gestorId)
    {
        Nome = nome;
        Email = email;
        IdExterno = idExterno;
        Setor = setor;
        GestorId = gestorId;
    }

    #endregion
}
