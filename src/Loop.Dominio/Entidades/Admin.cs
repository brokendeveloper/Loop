using Loop.Dominio.Base;

namespace Loop.Dominio.Entidades;

/// <summary>
/// Representa um administrador do sistema, responsável por gerenciar usuários do tipo Gestor.
/// Herda propriedades e comportamentos básicos de <see cref="EntidadeBase"/>.
/// </summary>
public class Admin : EntidadeBase
{
    #region Propriedades

    /// <summary>
    /// Nome completo do administrador.
    /// </summary>
    public string Nome { get; set; }

    /// <summary>
    /// Endereço de e-mail do administrador.
    /// Utilizado para autenticação e comunicação.
    /// </summary>
    public string Email { get; set; }

    /// <summary>
    /// Identificador externo do administrador.
    /// Pode ser utilizado para integração com sistemas externos.
    /// </summary>
    public string IdExterno { get; set; }

    #endregion

    #region Relacionamentos

    /// <summary>
    /// Lista interna de gestores associados a este administrador.
    /// Utiliza encapsulamento para proteger a lista de modificações externas.
    /// </summary>
    private readonly List<Gestor> _gestores = new();

    /// <summary>
    /// Coleção somente leitura de gestores vinculados ao administrador.
    /// Garante que a lista não seja alterada fora da classe.
    /// </summary>
    public IReadOnlyCollection<Gestor> Gestores => _gestores.AsReadOnly();

    #endregion

    #region Construtores

    /// <summary>
    /// Construtor privado utilizado pelo Entity Framework ou mecanismos de serialização.
    /// Impede a criação de instâncias sem fornecer os dados obrigatórios.
    /// </summary>
    private Admin() {}

    /// <summary>
    /// Cria uma nova instância de <see cref="Admin"/> com os dados obrigatórios.
    /// </summary>
    /// <param name="nome">Nome completo do administrador.</param>
    /// <param name="email">E-mail do administrador.</param>
    /// <param name="idExterno">Identificador externo para integrações.</param>
    public Admin(string nome, string email, string idExterno)
    {
        Nome = nome;
        Email = email;
        IdExterno = idExterno;
    }

    #endregion
}
