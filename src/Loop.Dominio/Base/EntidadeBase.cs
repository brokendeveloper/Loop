namespace Loop.Dominio.Base;

/// <summary>
/// Classe base abstrata para entidades do domínio.
/// Fornece propriedades comuns como identificador único e controle de datas.
/// Deve ser herdada por todas as entidades do domínio.
/// </summary>
public abstract class EntidadeBase
{
    /// <summary>
    /// Identificador único da entidade.
    /// Utilizado para diferenciar cada instância no banco de dados.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Data e hora em que a entidade foi criada.
    /// Definida automaticamente no momento da construção do objeto.
    /// Não pode ser alterada fora da classe ou de suas derivadas.
    /// </summary>
    public DateTimeOffset DataCriacao { get; protected set; }

    /// <summary>
    /// Data e hora da última atualização da entidade.
    /// Pode ser nula caso a entidade nunca tenha sido atualizada.
    /// Só pode ser alterada pela própria classe ou por classes derivadas.
    /// </summary>
    public DateTimeOffset? DataAtualizacao { get; protected set; }

    /// <summary>
    /// Construtor protegido que inicializa a data de criação da entidade.
    /// Garante que toda entidade criada registre o momento de sua criação.
    /// </summary>
    protected EntidadeBase()
    {
        DataCriacao = DateTimeOffset.UtcNow;
    }
}
