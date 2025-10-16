using Loop.Dominio.Base;

namespace Loop.Dominio.Entidades;

/// <summary>
/// Representa o registro de ponto de um estagiário.
/// Armazena informações sobre o horário de entrada, saída e solicitações de ajuste.
/// Permite o controle de presença e jornada do estagiário no sistema.
/// Herda propriedades e comportamentos básicos de <see cref="EntidadeBase"/>.
/// </summary>
public class RegistroPonto : EntidadeBase
{
    #region Propriedades

    /// <summary>
    /// Data e hora em que o estagiário registrou a entrada.
    /// Essencial para o cálculo da jornada diária.
    /// </summary>
    public DateTimeOffset DataHoraEntrada { get; private set; }

    /// <summary>
    /// Data e hora em que o estagiário registrou a saída.
    /// Pode ser nulo caso a saída ainda não tenha sido registrada.
    /// </summary>
    public DateTimeOffset? DataHoraSaida { get; private set; }
    
    #endregion

    #region Relacionamentos

    /// <summary>
    /// Identificador do estagiário ao qual este registro de ponto pertence.
    /// Garante a associação correta entre registro e estagiário.
    /// </summary>
    public int EstagiarioId { get; private set; }

    /// <summary>
    /// Referência ao objeto estagiário associado a este registro de ponto.
    /// Permite acesso aos dados do estagiário vinculado.
    /// </summary>
    public virtual Estagiario Estagiario { get; private set; }

    /// <summary>
    /// Lista interna de solicitações de ajuste relacionadas a este registro de ponto.
    /// Utiliza encapsulamento para proteger a lista de modificações externas.
    /// </summary>
    private readonly List<SolicitacaoAjuste> _solicitacoesDeAjustes = new();

    /// <summary>
    /// Coleção somente leitura das solicitações de ajuste deste registro de ponto.
    /// Garante que a lista não seja alterada fora da classe.
    /// </summary>
    public IReadOnlyCollection<SolicitacaoAjuste> SolicitacoesDeAjustes => _solicitacoesDeAjustes.AsReadOnly();

    #endregion
    
    #region Construtores

    /// <summary>
    /// Construtor privado utilizado pelo Entity Framework ou mecanismos de serialização.
    /// Impede a criação de instâncias sem fornecer os dados obrigatórios.
    /// </summary>
    private RegistroPonto(){}

    /// <summary>
    /// Cria uma nova instância de <see cref="RegistroPonto"/> com os dados obrigatórios.
    /// </summary>
    /// <param name="dataHoraEntrada">Data e hora da entrada do estagiário.</param>
    /// <param name="estagiarioId">Identificador do estagiário associado.</param>
    public RegistroPonto(DateTimeOffset dataHoraEntrada, int estagiarioId)
    {
        DataHoraEntrada = dataHoraEntrada;
        EstagiarioId = estagiarioId;
    }
    
    #endregion

    #region Métodos

    /// <summary>
    /// Registra a data e hora de saída do estagiário.
    /// Atualiza a propriedade <see cref="DataHoraSaida"/> com o valor informado.
    /// </summary>
    /// <param name="dataHoraSaida">Data e hora da saída a ser registrada.</param>
    public void RegistrarSaida(DateTimeOffset dataHoraSaida)
    {
        // Atualiza a saída do estagiário neste registro de ponto.
        DataHoraSaida = dataHoraSaida;
    }

    #endregion
}
