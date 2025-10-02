using System.Reflection;
using Loop.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;

namespace Loop.Infra.Data.Persistencia.Contexto;

public class LoopContext : DbContext
{
    public LoopContext(DbContextOptions<LoopContext> options) : base(options){}
    
    public DbSet<Admin> Admins { get; set; }
    public DbSet<Gestor> Gestores { get; set; }
    public DbSet<Estagiario> Estagiarios { get; set; }
    public DbSet<RegistroPonto> RegistroDePontos { get; set; }
    public DbSet<SolicitacaoAjuste> SolicitacoesDeAjuste { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}