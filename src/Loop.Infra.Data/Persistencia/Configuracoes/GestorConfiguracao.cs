using Loop.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Loop.Infra.Data.Persistencia.Configuracoes;

public class GestorConfiguracao : IEntityTypeConfiguration<Gestor>
{
    public void Configure(EntityTypeBuilder<Gestor> builder)
    {
        builder.HasKey(g => g.Id);
        
        builder.Property(g => g.Nome)
            .IsRequired()
            .HasMaxLength(150);
        
        builder.Property(g => g.Email)
            .IsRequired()
            .HasMaxLength(256);
        
        builder.Property(g => g.IdExterno)
            .IsRequired()
            .HasMaxLength(100);
        
        builder.HasIndex(g => g.Email).IsUnique();
        
        builder.HasIndex(g => g.IdExterno).IsUnique();

        builder.HasOne(g => g.Admin)
            .WithMany(a => a.Gestores)
            .HasForeignKey(g => g.AdminId);
    }
}