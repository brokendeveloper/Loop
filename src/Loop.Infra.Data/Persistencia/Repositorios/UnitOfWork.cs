using Loop.Dominio.Interfaces;
using Loop.Infra.Data.Persistencia.Contexto;

namespace Loop.Infra.Data.Persistencia.Repositorios;

public class UnitOfWork : IUnitOfWork
{
    private readonly LoopContext _context;
    
    public UnitOfWork(LoopContext context)
    {
        _context = context;
    }
    
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }
}