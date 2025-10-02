using Loop.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Loop.Infra.Data.Persistencia.Configuracoes;

public class RegistroPontoConfiguracao : IEntityTypeConfiguration<RegistroPonto>
{
    public void Configure(EntityTypeBuilder<RegistroPonto> builder)
    {
        builder.HasKey(r => r.Id);

        builder.Property(r => r.DataHoraEntrada)
            .IsRequired();

        builder.Property(r => r.DataHoraSaida)
            .IsRequired(false);
        
        builder.HasMany(r => r.SolicitacoesDeAjustes)
            .WithOne(s => s.RegistroPonto)
            .HasForeignKey(s => s.RegistroPontoId);
    }
}