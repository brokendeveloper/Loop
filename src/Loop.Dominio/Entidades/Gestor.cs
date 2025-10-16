using Loop.Dominio.Base;
using Loop.Dominio.Enums;
using Loop.Dominio.Exceptions;

namespace Loop.Dominio.Entidades;

/// <summary>
/// Classe que representa um gestor dentro do sistema.
/// O gestor é responsável por gerenciar estagiários e está sempre vinculado a um administrador.
/// Esta classe armazena informações pessoais do gestor, além de manter os relacionamentos necessários para o funcionamento do sistema.
/// </summary>
public class Gestor : EntidadeBase
{
    #region Propriedades

    /// <summary>
    /// Obtém o nome completo do gestor.
    /// Utilizado para identificação do gestor em telas, relatórios e comunicações.
    /// </summary>
    public string Nome { get; private set; }

    /// <summary>
    /// Obtém o endereço de e-mail do gestor.
    /// Fundamental para autenticação, notificações e contato.
    /// </summary>
    public string Email { get; private set; }

    /// <summary>
    /// Obtém o identificador externo do gestor.
    /// Usado para integração com sistemas externos, facilitando a interoperabilidade.
    /// </summary>
    public string IdExterno { get; private set; }

    /// <summary>
    /// Obtém o setor ao qual o gestor pertence.
    /// Permite segmentar gestores por área de atuação dentro da organização.
    /// </summary>
    public string Setor { get; private set; }

    /// <summary>
    /// Obtém o status atual do gestor (ex: Ativo, Inativo).
    /// Controla o acesso e a visibilidade do gestor no sistema.
    /// </summary>
    public StatusUsuario Status { get; private set; }

    #endregion

    #region Relacionamentos

    /// <summary>
    /// Obtém o identificador do administrador ao qual o gestor está vinculado.
    /// Garante que cada gestor esteja associado a um administrador responsável.
    /// </summary>
    public int AdminId { get; private set; }

    /// <summary>
    /// Obtém a referência ao objeto administrador responsável por este gestor.
    /// Permite acessar informações detalhadas do administrador associado.
    /// </summary>
    public virtual Admin Admin { get; private set; }

    /// <summary>
    /// Lista interna de estagiários gerenciados por este gestor.
    /// Utiliza encapsulamento para evitar alterações externas diretas, protegendo a integridade dos dados.
    /// </summary>
    private readonly List<Estagiario> _estagiarios = new();

    /// <summary>
    /// Obtém uma coleção somente leitura dos estagiários vinculados ao gestor.
    /// Garante que a lista de estagiários não seja modificada fora da classe, mantendo o controle interno.
    /// </summary>
    public IReadOnlyCollection<Estagiario> Estagiarios => _estagiarios.AsReadOnly();

    #endregion

    #region Construtores

    /// <summary>
    /// Construtor privado utilizado pelo Entity Framework e mecanismos de serialização.
    /// Impede a criação de instâncias sem fornecer os dados obrigatórios, garantindo a integridade do objeto.
    /// </summary>
    private Gestor() {}

    /// <summary>
    /// Inicializa uma nova instância da classe <see cref="Gestor"/> com os dados obrigatórios.
    /// Define o status inicial como Ativo e vincula o gestor a um administrador.
    /// </summary>
    /// <param name="nome">Nome completo do gestor.</param>
    /// <param name="email">Endereço de e-mail do gestor.</param>
    /// <param name="idExterno">Identificador externo para integrações.</param>
    /// <param name="setor">Setor de atuação do gestor.</param>
    /// <param name="adminId">Identificador do administrador responsável.</param>
    public Gestor(string nome, string email, string idExterno, string setor, int adminId)
    {
        Nome = nome;
        Email = email;
        IdExterno = idExterno;
        Setor = setor;
        AdminId = adminId;
        Status = StatusUsuario.Ativo; // Todo gestor é criado inicialmente como ativo.
    }

    #endregion
    
    #region Métodos de Negócio

    public void AtualizarInformacoes(string novoNome, string novoSetor)
    {
        if (Nome.Equals(novoNome) && Setor.Equals(novoSetor))
        {
            return; // Sai do método sem fazer alterações
        }
        
        if (string.IsNullOrWhiteSpace(novoNome))
        {
            throw new ValidacaoDominioException("O campo Nome é obrigatório");
        }
        
        if (string.IsNullOrWhiteSpace(novoSetor))
        {
            throw new ValidacaoDominioException("O campo Setor é obrigatório");
        }
        
        Nome = novoNome;
        Setor = novoSetor;
        DataAtualizacao = DateTimeOffset.UtcNow;
    }
    
    #endregion
}