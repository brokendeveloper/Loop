using Loop.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Loop.Infra.Data.Persistencia.Configuracoes;

public class SolicitacaoAjusteConfiguracao : IEntityTypeConfiguration<SolicitacaoAjuste>
{
    public void Configure(EntityTypeBuilder<SolicitacaoAjuste> builder)
    {
        builder.HasKey(s => s.Id);

        builder.Property(s => s.Justificativa)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(s => s.NovaDataHoraEntrada)
            .IsRequired();
        
        builder.Property(s => s.NovaDataHoraSaida)
            .IsRequired();
        
        builder.Property(s => s.Status)
            .IsRequired();
    }
}