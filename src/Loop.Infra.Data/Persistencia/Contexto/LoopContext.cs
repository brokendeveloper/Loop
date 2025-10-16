using System.Linq;
using System.Reflection;
using Loop.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Loop.Infra.Data.Persistencia.Contexto
{
    public class LoopContext : DbContext
    {
        public LoopContext(DbContextOptions<LoopContext> options) : base(options) { }

        public DbSet<Admin> Admins { get; set; }
        public DbSet<Gestor> Gestores { get; set; }
        public DbSet<Estagiario> Estagiarios { get; set; }
        public DbSet<RegistroPonto> RegistrosDePontos { get; set; }
        public DbSet<SolicitacaoAjuste> SolicitacoesDeAjuste { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. Aplica as configurações específicas de cada entidade que criamos 
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            // 2. Itera sobre todas as entidades mapeadas para aplicar convenções globais
            foreach (var entity in modelBuilder.Model.GetEntityTypes().ToList())
            {
                // CONVENÇÃO DE NOMES DE TABELA: Adicionar prefixo "tb_"
                var tableName = entity.GetTableName();
                // Verifica se a tabela é uma tabela de junção (relacional).
                var isJoinTable = entity.FindPrimaryKey()?.Properties.All(p => p.IsForeignKey()) ?? false;
                if (tableName != null && !tableName.StartsWith("tb_") && !tableName.StartsWith("rtb_"))
                    entity.SetTableName(isJoinTable ? "rtb_" + tableName : "tb_" + tableName);

                // CONVENÇÃO DE NOMES DE COLUNA: Adicionar prefixo por tipo de dado
                foreach (var property in entity.GetProperties())
                {
                    var clrType = property.ClrType;
                    var propertyName = property.Name;
                    var columnName = property.GetColumnName(StoreObjectIdentifier.Table(entity.GetTableName(), null));

                    // Define o prefixo baseado no tipo C#
                    var prefix = clrType == typeof(string) ? "s" :
                                 clrType == typeof(int) || clrType.IsEnum ? "i" :
                                 clrType == typeof(int?) ? "i" :
                                 clrType == typeof(DateTimeOffset) || clrType == typeof(DateTimeOffset?) ? "dt" :
                                 "";
                    
                    // Aplica o prefixo, garantindo que não seja duplicado
                    if (!string.IsNullOrEmpty(prefix) && !columnName.StartsWith(prefix))
                    {
                        property.SetColumnName(prefix + columnName);
                    }

                    // REGRA DE SEGURANÇA: Garante que toda string tenha um tamanho máximo
                    if (clrType == typeof(string) && property.GetMaxLength() == null)
                    {
                        property.SetMaxLength(256); // Um valor padrão seguro
                    }
                }
            }
        }
    }
}