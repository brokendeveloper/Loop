using Loop.Dominio.Base;

namespace DefaultNamespace;

public class Admin : EntidadeBase
{
    #region Propriedades
    public string Nome { get; set; }
    public string Email { get; set; }
    public string IdExterno { get; set; }
    
    #endregion

    #region Relacionamentos

    private readonly List<Gestor> _gestores = new();
    public IReadOnlyCollection<Gestor> Gestores => _gestores.AsReadOnly();

    #endregion

    #region Construtores
    
    private Admin(){}
    
    public Admin(string nome, string email, string idExterno)
    {
        Nome = nome;
        Email = email;
        IdExterno = idExterno;
    }

    #endregion
    
    
   
}