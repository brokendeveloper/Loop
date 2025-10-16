using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Loop.Infra.Data.Persistencia.Contexto;

public class LoopContextFactory : IDesignTimeDbContextFactory<LoopContext>
{
    public LoopContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "../Loop.API"))
            .AddJsonFile("appsettings.json")
            .Build();
        
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        
        var optionsBuilder = new DbContextOptionsBuilder<LoopContext>();
        optionsBuilder.UseNpgsql(connectionString);
        
        return new LoopContext(optionsBuilder.Options);
    }
}