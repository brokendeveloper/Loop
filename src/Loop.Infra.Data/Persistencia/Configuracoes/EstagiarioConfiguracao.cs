using Loop.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Loop.Infra.Data.Persistencia.Configuracoes;

public class EstagiarioConfiguracao : IEntityTypeConfiguration<Estagiario>
{
    public void Configure(EntityTypeBuilder<Estagiario> builder)
    {
        builder.HasKey(e => e.Id);
        
        builder.Property(e => e.Nome)
            .IsRequired()
            .HasMaxLength(150);
        
        builder.Property(e => e.Email)
            .IsRequired()
            .HasMaxLength(256);
        
        builder.Property(e => e.IdExterno)
            .IsRequired()
            .HasMaxLength(100);
        
        builder.Property(e => e.Setor)
            .IsRequired()
            .HasMaxLength(100);
        
        builder.HasIndex(e => e.Email).IsUnique();
        
        builder.HasIndex(e => e.IdExterno).IsUnique();

        builder.HasOne(e => e.Gestor)
            .WithMany(g => g.Estagiarios)
            .HasForeignKey(e => e.GestorId);
        
        builder.HasMany(e => e.RegistrosDePontos)
            .WithOne(p => p.Estagiario)
            .HasForeignKey(p => p.EstagiarioId);
        
        builder.HasMany(e => e.SolicitacoesDeAjustes)
            .WithOne(s => s.Estagiario)
            .HasForeignKey(s => s.EstagiarioId);
    }
}