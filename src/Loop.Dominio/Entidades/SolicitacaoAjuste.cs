using Loop.Dominio.Base;
using Loop.Dominio.Enums;

namespace Loop.Dominio.Entidades;

/// <summary>
/// Representa uma solicitação de ajuste de ponto feita por um estagiário.
/// Permite que o estagiário solicite a correção dos horários de entrada e saída registrados.
/// Armazena justificativa, novos horários propostos, status da solicitação e relacionamentos com estagiário e registro de ponto.
/// Herda propriedades e comportamentos básicos de <see cref="EntidadeBase"/>.
/// </summary>
public class SolicitacaoAjuste : EntidadeBase
{
    #region Propriedades

    /// <summary>
    /// Justificativa fornecida pelo estagiário para o ajuste solicitado.
    /// Essencial para análise e decisão sobre a aprovação ou reprovação do ajuste.
    /// </summary>
    public string Justificativa { get; private set; }

    /// <summary>
    /// Novo horário de entrada proposto pelo estagiário.
    /// Utilizado para corrigir o registro de ponto original.
    /// </summary>
    public DateTimeOffset NovaDataHoraEntrada { get; private set; }

    /// <summary>
    /// Novo horário de saída proposto pelo estagiário.
    /// Utilizado para corrigir o registro de ponto original.
    /// </summary>
    public DateTimeOffset NovaDataHoraSaida { get; private set; }

    /// <summary>
    /// Status atual da solicitação de ajuste.
    /// Indica se a solicitação está pendente, aprovada ou reprovada.
    /// </summary>
    public StatusAjuste Status { get; private set; }

    #endregion

    #region Relacionamentos

    /// <summary>
    /// Identificador do estagiário que realizou a solicitação.
    /// Garante a associação correta entre a solicitação e o estagiário.
    /// </summary>
    public int EstagiarioId { get; private set; }

    /// <summary>
    /// Referência ao objeto estagiário que realizou a solicitação.
    /// Permite acesso aos dados do estagiário associado.
    /// </summary>
    public virtual Estagiario Estagiario { get; private set; }

    /// <summary>
    /// Identificador do registro de ponto a ser ajustado.
    /// Garante o vínculo entre a solicitação e o registro de ponto original.
    /// </summary>
    public int RegistroPontoId { get; private set; }

    /// <summary>
    /// Referência ao objeto registro de ponto relacionado à solicitação.
    /// Permite acesso aos dados do registro de ponto a ser ajustado.
    /// </summary>
    public virtual RegistroPonto RegistroPonto { get; private set; }

    #endregion

    #region Construtores

    /// <summary>
    /// Construtor privado utilizado pelo Entity Framework ou mecanismos de serialização.
    /// Impede a criação de instâncias sem fornecer os dados obrigatórios.
    /// </summary>
    private SolicitacaoAjuste(){}

    /// <summary>
    /// Cria uma nova instância de <see cref="SolicitacaoAjuste"/> com os dados obrigatórios.
    /// Inicializa a solicitação com status pendente.
    /// </summary>
    /// <param name="justificativa">Justificativa do ajuste.</param>
    /// <param name="novaEntrada">Novo horário de entrada proposto.</param>
    /// <param name="novaSaida">Novo horário de saída proposto.</param>
    /// <param name="estagiarioId">Identificador do estagiário solicitante.</param>
    /// <param name="registroPontoId">Identificador do registro de ponto a ser ajustado.</param>
    public SolicitacaoAjuste(
        string justificativa, DateTimeOffset novaEntrada, DateTimeOffset novaSaida,
        int estagiarioId, int registroPontoId
    )
    {
        Justificativa = justificativa;
        NovaDataHoraEntrada = novaEntrada;
        NovaDataHoraSaida = novaSaida;
        EstagiarioId = estagiarioId;
        RegistroPontoId = registroPontoId;
        Status = StatusAjuste.Pendente;
    }

    #endregion

    #region Métodos

    /// <summary>
    /// Aprova a solicitação de ajuste.
    /// Atualiza o status para <see cref="StatusAjuste.Aprovado"/>.
    /// </summary>
    public void Aprovar()
    {
        // Atualiza o status para aprovado.
        Status = StatusAjuste.Aprovado;
    }

    /// <summary>
    /// Reprova a solicitação de ajuste.
    /// Atualiza o status para <see cref="StatusAjuste.Reprovado"/>.
    /// </summary>
    public void Reprovar()
    {
        // Atualiza o status para reprovado.
        Status = StatusAjuste.Reprovado;
    }

    #endregion
}
