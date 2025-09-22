namespace DefaultNamespace;

public class Gestor
{
    #region Propriedades

    public string Nome { get; set; }
    public string Email { get; set; }
    public string IdExterno { get; set; }

    #endregion

    #region Relacionamentos

    public int AdminId { get; private set; }
    public virtual Admin Admin { get; private set; }
    
    private readonly List<Estagiario> _estagiarios = new();
    public IReadOnlyCollection<Estagiario> Estagiarios => _estagiarios.AsReadOnly();

    #endregion
    
    #region Construtores
    
    private Gestor(){}
    
    public Gestor(string nome, string email, string idExterno, int adminId)
    {
        Nome = nome;
        Email = email;
        IdExterno = idExterno;
        AdminId = adminId;
    }
    
    #endregion
}