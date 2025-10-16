using Loop.Dominio.Entidades;
using Loop.Dominio.Interfaces;
using Loop.Infra.Data.Persistencia.Contexto;
using Microsoft.EntityFrameworkCore;

namespace Loop.Infra.Data.Persistencia.Repositorios;

public class GestorRepositorio : RepositorioBase<Gestor>, IGestorRepositorio
{
    public GestorRepositorio(LoopContext context) : base(context) { }

    public async Task<Gestor> BuscarPorEmailAsync(string email)
    {
        return await _context.Gestores
            .FirstOrDefaultAsync(g => g.Email == email);
    }
}