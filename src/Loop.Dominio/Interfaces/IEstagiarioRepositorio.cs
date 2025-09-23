using Loop.Dominio.Entidades;

namespace Loop.Dominio.Interfaces;

public interface IEstagiarioRepositorio : IRepositorioBase<Estagiario>
{
    // metodo de exemplo de busca por email
    Task<Estagiario> BuscarPorEmailAsync (string email);
}