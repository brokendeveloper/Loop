using Loop.Dominio.Base;

namespace Loop.Dominio.Interfaces;

public interface IRepositorioBase<T> where T : EntidadeBase
{
    public interface IRepositorioBase<T> where T : EntidadeBase
    {
        Task<T> AdicionarAsync(T entidade);
        Task<T> AtualizarAsync(T entidade);
        Task<T> BuscarPorIdAsync(int id);
        Task<IEnumerable<T>> ListarTodosAsync();
        Task DeletarAsync(int id);
    }
}