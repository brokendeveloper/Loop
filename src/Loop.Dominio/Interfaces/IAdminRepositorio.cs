using DefaultNamespace;

namespace Loop.Dominio.Interfaces;

public interface IAdminRepositorio : IRepositorioBase<Admin>
{
    // metodo de exemplo de busca por email
    Task<Admin> BuscarPorEmailAsync(string email);
}