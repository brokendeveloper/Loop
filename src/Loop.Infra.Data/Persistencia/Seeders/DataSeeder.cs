using Loop.Dominio.Entidades;
using Loop.Infra.Data.Persistencia.Contexto;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Loop.Infra.Data.Persistencia.Seeders;

public class DataSeeder
{
    private readonly LoopContext _context;
    private readonly IConfiguration _configuration;

    public DataSeeder(LoopContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    public async Task SeedInitialAdminAsync()
    {
        await _context.Database.MigrateAsync();

        if (!await _context.Admins.AnyAsync())
        {
            var adminSection = _configuration.GetSection("InitialAdmin");

            var primeiroAdmin = new Admin(
                nome: adminSection["Nome"],
                email: adminSection["Email"],
                idExterno: adminSection["IdExterno"]
            );
            
            await _context.Admins.AddAsync(primeiroAdmin);
            await _context.SaveChangesAsync();
        }
    }
}