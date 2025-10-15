using Loop.Dominio.Entidades;
using Loop.Dominio.Interfaces;
using Loop.Infra.Data.Persistencia.Contexto;
using Microsoft.EntityFrameworkCore;

namespace Loop.Infra.Data.Persistencia.Repositorios;

public class AdminRepositorio : RepositorioBase<Admin>, IAdminRepositorio
{
    public AdminRepositorio(LoopContext context) : base(context){}

    public async Task<Admin> BuscarPorEmailAsync(string email)
    {
       return await _context.Admins
           .FirstOrDefaultAsync(a => a.Email == email);
    }
    
    public async Task<Admin?> BuscarPorIdComGestoresAsync(int id)
    {
        return await _context.Admins
            .Include(a => a.Gestores) // <-- A mágica acontece aqui!
            .FirstOrDefaultAsync(a => a.Id == id);
    }
    
}