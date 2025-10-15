using Loop.Dominio.Entidades;

namespace Loop.Dominio.Interfaces;

public interface IAdminRepositorio : IRepositorioBase<Admin>
{
    // metodo de exemplo de busca por email
    Task<Admin?> BuscarPorEmailAsync(string email);
    
    Task<Admin?> BuscarPorIdAsync(int id);
    
    Task<Admin?> BuscarPorIdComGestoresAsync(int id);
}