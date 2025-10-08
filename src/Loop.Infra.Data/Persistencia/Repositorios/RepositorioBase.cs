using Loop.Dominio.Base;
using Loop.Dominio.Interfaces;
using Loop.Infra.Data.Persistencia.Contexto;
using Microsoft.EntityFrameworkCore;

namespace Loop.Infra.Data.Persistencia.Repositorios;

public class RepositorioBase<T> : IRepositorioBase<T> where T : EntidadeBase
{
    protected readonly LoopContext _context;
    
    public RepositorioBase(LoopContext context)
    {
        _context = context;
    }

    public async Task<T> AdicionarAsync(T entidade)
    {
        await _context.Set<T>().AddAsync(entidade);
        await _context.SaveChangesAsync();
        return entidade;
    }

    public async Task<T> AtualizarAsync(T entidade)
    {
        _context.Set<T>().Update(entidade);
        await _context.SaveChangesAsync();
        return entidade;
    }
    
    public async Task<T> BuscarPorIdAsync(int id)
    {
        return await _context.Set<T>().FindAsync(id);
    }

    public async Task<IEnumerable<T>> ListarTodosAsync()
    {
        return await _context.Set<T>().ToListAsync();
    }

    public async Task DeletarAsync(int id)
    {
        var entidade = await BuscarPorIdAsync(id);
        if (entidade != null)
        {
            _context.Set<T>().Remove(entidade);
            await _context.SaveChangesAsync();
        }
    }
}