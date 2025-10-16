using Loop.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Loop.Infra.Data.Persistencia.Configuracoes;

/// <summary>
/// Configuração de persistência da entidade <see cref="RegistroPonto"/> para o Entity Framework Core.
/// </summary>
/// <remarks>
/// Responsabilidade:
/// - Mapear a entidade <see cref="RegistroPonto"/> para o esquema do banco: chave primária,
///   restrições de colunas e relacionamentos.
/// - Documentar decisões técnicas para que desenvolvedores iniciantes entendam por que cada
///   configuração existe.
///
/// Justificativas de design:
/// - Declarar explicitamente a chave primária evita ambiguidade e garante operações CRUD corretas.
/// - Marcar <see cref="RegistroPonto.DataHoraEntrada"/> como obrigatório garante que um registro de ponto
///   sempre tenha um momento de entrada válido.
/// - Manter <see cref="RegistroPonto.DataHoraSaida"/> opcional (IsRequired(false)) permite modelar
///   registros em aberto (por exemplo, turno ainda em andamento).
/// - Definir relacionamentos e chaves estrangeiras documenta a integridade referencial e facilita
///   consultas com joins no banco de dados.
/// 
/// Observação prática:
/// - Esta classe é exclusivamente para mapeamento de persistência. Regras de validação de negócio
///   devem permanecer no domínio; alterações aqui que impactem o esquema exigem migrações.
/// </remarks>
public class RegistroPontoConfiguracao : IEntityTypeConfiguration<RegistroPonto>
{
    /// <summary>
    /// Aplica as configurações de mapeamento para a entidade <see cref="RegistroPonto"/>.
    /// </summary>
    /// <param name="builder">
    /// API do EF Core usada para configurar propriedades, chaves, índices e relacionamentos da entidade.
    /// </param>
    public void Configure(EntityTypeBuilder<RegistroPonto> builder)
    {
        // Chave primária: identifica unicamente cada registro de ponto no banco.
        // Justificativa: essencial para operações de atualização/exclusão e para a integridade referencial.
        builder.HasKey(r => r.Id);

        // DataHoraEntrada: obrigatório porque um registro de ponto deve ter um momento de entrada.
        // Justificativa: previne persistência de registros incompletos que dificultariam relatórios e cálculos.
        builder.Property(r => r.DataHoraEntrada)
            .IsRequired();

        // DataHoraSaida: opcional para suportar registros ainda não finalizados (por exemplo, colaborador ainda no expediente).
        // Justificativa: permite modelar estados transitórios sem forçar um valor placeholder.
        builder.Property(r => r.DataHoraSaida)
            .IsRequired(false);

        // Relacionamento com Solicitações de Ajustes:
        // - Um RegistroPonto pode ter várias SolicitacoesDeAjustes.
        // - A chave estrangeira RegistroPontoId garante integridade referencial entre as tabelas.
        // Justificativa: declara explicitamente a dependência entre registros e seus pedidos de correção,
        // facilitando consultas e mantendo consistência no banco.
        builder.HasMany(r => r.SolicitacoesDeAjustes)
            .WithOne(s => s.RegistroPonto)
            .HasForeignKey(s => s.RegistroPontoId);
    }
}