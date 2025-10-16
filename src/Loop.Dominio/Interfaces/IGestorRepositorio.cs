using Loop.Dominio.Entidades;

namespace Loop.Dominio.Interfaces;

public interface IGestorRepositorio : IRepositorioBase<Gestor>
{
    Task<Gestor> BuscarPorEmailAsync(string email);
}