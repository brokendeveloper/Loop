using Loop.Dominio.Base;
using Loop.Dominio.Enums;

namespace DefaultNamespace;

public class SolicitacaoAjuste : EntidadeBase
{
    #region Propriedades

    public string Justificativa { get; private set; }
    public DateTimeOffset NovaDataHoraEntrada { get; private set; }
    public DateTimeOffset NovaDataHoraSaida { get; private set; }
    public StatusAjuste Status { get; private set; }

    #endregion

    #region Relacionamentos

    public int EstagiarioId { get; private set; }
    public virtual Estagiario Estagiario { get; private set; }
    
    public int RegistroPontoId { get; private set; }
    public virtual RegistroPonto RegistroPonto { get; private set; }
    
    #endregion

    #region Construtores

    private SolicitacaoAjuste(){}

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

    public void Aprovar()
    {
        // logica de aprovação
        Status = StatusAjuste.Aprovado;
    }

    public void Reprovar()
    {
        // logica de reprovação
        Status = StatusAjuste.Reprovado;
    }

    #endregion
    
}