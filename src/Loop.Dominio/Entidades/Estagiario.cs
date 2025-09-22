using Loop.Dominio.Base;

namespace DefaultNamespace;

public class Estagiario : EntidadeBase
{
    #region Propriedades

    public string Nome { get; private set; }
    public string Email { get; private set; }
    public string IdExterno { get; private set; }
    public string Setor { get; private set; }

    #endregion

    #region Relacionamentos

    public int GestorId { get; private set; }
    public virtual Gestor Gestor { get; private set; }
    
    private readonly List<RegistroPonto> _registrosDePontos = new();
    public IReadOnlyCollection<RegistroPonto> RegistrosDePontos => _registrosDePontos.AsReadOnly();
    
    private readonly List<SolicitacaoAjuste> _solicitacoesDeAjustes = new();
    public IReadOnlyCollection<SolicitacaoAjuste> SolicitacoesDeAjustes => _solicitacoesDeAjustes.AsReadOnly();
    
    
    #endregion

    #region Construtores

    private Estagiario(){}
    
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