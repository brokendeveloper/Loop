using Loop.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Loop.Infra.Data.Persistencia.Configuracoes;

public class AdminConfiguracao : IEntityTypeConfiguration<Admin>
{
    public void Configure(EntityTypeBuilder<Admin> builder)
    {
        builder.HasKey(a => a.Id);
        
        builder.Property(a => a.Nome)
            .IsRequired()
            .HasMaxLength(150);
        
        builder.Property(a => a.Email)
            .IsRequired()
            .HasMaxLength(256);
        
        builder.Property(a => a.IdExterno)
            .IsRequired()
            .HasMaxLength(100);
        
        builder.HasIndex(a => a.Email).IsUnique();
        
        builder.HasIndex(a => a.IdExterno).IsUnique();
        
    }
}