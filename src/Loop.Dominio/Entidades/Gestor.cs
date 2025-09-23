using Loop.Dominio.Base;

namespace Loop.Dominio.Entidades;

/// <summary>
/// Representa um gestor do sistema.
/// Responsável por gerenciar estagiários e estar vinculado a um administrador.
/// Armazena informações pessoais e relacionamentos essenciais para o funcionamento do sistema.
/// </summary>
public class Gestor : EntidadeBase
{
    #region Propriedades

    /// <summary>
    /// Nome completo do gestor.
    /// Utilizado para identificação e exibição em telas do sistema.
    /// </summary>
    public string Nome { get; set; }

    /// <summary>
    /// Endereço de e-mail do gestor.
    /// Utilizado para autenticação e comunicação.
    /// </summary>
    public string Email { get; set; }

    /// <summary>
    /// Identificador externo do gestor.
    /// Pode ser utilizado para integração com sistemas externos.
    /// </summary>
    public string IdExterno { get; set; }

    #endregion

    #region Relacionamentos

    /// <summary>
    /// Identificador do administrador ao qual o gestor está vinculado.
    /// Garante a associação correta entre gestor e administrador.
    /// </summary>
    public int AdminId { get; private set; }

    /// <summary>
    /// Referência ao objeto administrador responsável.
    /// Permite acesso aos dados do administrador associado.
    /// </summary>
    public virtual Admin Admin { get; private set; }

    /// <summary>
    /// Lista interna de estagiários gerenciados por este gestor.
    /// Utiliza encapsulamento para proteger a lista de modificações externas.
    /// </summary>
    private readonly List<Estagiario> _estagiarios = new();

    /// <summary>
    /// Coleção somente leitura dos estagiários vinculados ao gestor.
    /// Garante que a lista não seja alterada fora da classe.
    /// </summary>
    public IReadOnlyCollection<Estagiario> Estagiarios => _estagiarios.AsReadOnly();

    #endregion

    #region Construtores

    /// <summary>
    /// Construtor privado utilizado pelo Entity Framework ou mecanismos de serialização.
    /// Impede a criação de instâncias sem fornecer os dados obrigatórios.
    /// </summary>
    private Gestor(){}

    /// <summary>
    /// Cria uma nova instância de <see cref="Gestor"/> com os dados obrigatórios.
    /// </summary>
    /// <param name="nome">Nome completo do gestor.</param>
    /// <param name="email">E-mail do gestor.</param>
    /// <param name="idExterno">Identificador externo para integrações.</param>
    /// <param name="adminId">Identificador do administrador responsável.</param>
    public Gestor(string nome, string email, string idExterno, int adminId)
    {
        Nome = nome;
        Email = email;
        IdExterno = idExterno;
        AdminId = adminId;
    }

    #endregion
}
