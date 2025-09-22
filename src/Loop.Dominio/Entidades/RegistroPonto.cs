using Loop.Dominio.Base;

namespace DefaultNamespace;

public class RegistroPonto : EntidadeBase
{
    #region Propriedades

    public DateTimeOffset DataHoraEntrada { get; private set; }
    public DateTimeOffset? DataHoraSaida { get; private set; }
    
    #endregion

    #region Relacionamentos

    private readonly List<SolicitacaoAjuste> _solicitacoesDeAjustes = new();
    public IReadOnlyCollection<SolicitacaoAjuste> SolicitacoesDeAjustes => _solicitacoesDeAjustes.AsReadOnly();

    #endregion
    
    #region Construtores
    
    private RegistroPonto(){}

    public RegistroPonto(DateTimeOffset dataHoraEntrada, int estagiarioId)
    {
        DataHoraEntrada = dataHoraEntrada;
        EstagiarioId = estagiarioId;
    }
    
    #endregion

    #region Métodos

    public void RegistrarSaida(DateTimeOffset dataHoraSaida)
    {
        // lógica para registrar a saida deve ser adicionada
        DataHoraSaida = dataHoraSaida;
    }

    #endregion
}