using Loop.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Loop.Infra.Data.Persistencia.Configuracoes;

/// <summary>
/// Configuração de persistência da entidade <see cref="Estagiario"/> para o Entity Framework Core.
/// </summary>
/// <remarks>
/// Propósito:
/// - Mapear explicitamente como a entidade <see cref="Estagiario"/> é representada no banco de dados:
///   chave primária, restrições de colunas, índices e relacionamentos.
///
/// Diretrizes e justificativas:
/// - Declare a chave primária primeiro para definir a identidade da entidade e permitir operações CRUD corretas.
/// - Marque propriedades essenciais como <c>IsRequired()</c> para evitar gravação de estados inválidos no banco.
/// - Aplique <c>HasMaxLength</c> para controlar tamanho físico das colunas e evitar dados excessivos.
/// - Crie índices únicos em campos como <c>Email</c> e <c>IdExterno</c> para garantir unicidade a nível de persistência
///   (proteção contra condições de corrida e inconsistências que validações em memória não previnem).
/// - Defina relacionamentos explicitamente para documentar integridade referencial e comportamento de navegação.
///
/// Observação prática:
/// - Este arquivo é exclusivamente para mapeamento de persistência. Validações de regras de negócio devem permanecer
///   no domínio; alterações aqui que impactem o esquema requerem migrações de banco de dados.
/// </remarks>
public class EstagiarioConfiguracao : IEntityTypeConfiguration<Estagiario>
{
    /// <summary>
    /// Aplica as configurações de mapeamento para a entidade <see cref="Estagiario"/>.
    /// </summary>
    /// <param name="builder">
    /// Fornece a API do EF Core para configurar propriedades, chaves, índices e relacionamentos da entidade.
    /// </param>
    /// <remarks>
    /// Ordem recomendada das operações:
    /// 1. Declarar a chave primária.
    /// 2. Configurar propriedades (obrigatoriedade e limites de tamanho).
    /// 3. Declarar índices/constraints.
    /// 4. Definir relacionamentos (HasOne/WithMany, HasMany/WithOne, HasForeignKey).
    /// Cada etapa abaixo contém uma justificativa curta para facilitar o entendimento.
    /// </remarks>
    public void Configure(EntityTypeBuilder<Estagiario> builder)
    {
        // 1. Chave primária: identifica unicamente cada Estagiario no banco.
        //    Justificativa: necessária para operações de atualização, exclusão e integridade referencial.
        builder.HasKey(e => e.Id);

        // 2. Propriedades com restrições: prevenir persistência de dados incompletos ou excessivamente longos.
        //    - Nome: obrigatório, tamanho limitado para evitar texto excessivo que prejudique exibição e performance.
        builder.Property(e => e.Nome)
            .IsRequired()
            .HasMaxLength(150);

        //    - Email: obrigatório, tamanho definido para cobrir endereços válidos sem desperdício de storage.
        //      Justificativa: usado frequentemente para identificação/contato; proteger unicidade por índice.
        builder.Property(e => e.Email)
            .IsRequired()
            .HasMaxLength(256);

        //    - IdExterno: obrigatório quando a entidade é sincronizada com sistemas externos.
        //      Justificativa: limita o tamanho de identificadores externos e evita dados inesperados.
        builder.Property(e => e.IdExterno)
            .IsRequired()
            .HasMaxLength(100);

        //    - Setor: obrigatório, com limite razoável para categorização de área.
        //      Justificativa: útil para filtragens e relatórios; tamanho controla armazenamento.
        builder.Property(e => e.Setor)
            .IsRequired()
            .HasMaxLength(100);

        // 3. Índices e unicidade: garantem unicidade no nível do banco e aceleram consultas frequentes.
        //    - Email: índice único para impedir múltiplos cadastros com o mesmo e‑mail.
        builder.HasIndex(e => e.Email).IsUnique();

        //    - IdExterno: índice único para evitar colisões ao integrar dados externos.
        builder.HasIndex(e => e.IdExterno).IsUnique();

        // 4. Relacionamentos: declarar dependências entre tabelas e chaves estrangeiras para integridade referencial.
        //    - Um Estagiario pertence a um Gestor; um Gestor pode ter muitos Estagiarios.
        //      Justificativa: define como as entidades se relacionam no banco e permite consultas com joins corretos.
        builder.HasOne(e => e.Gestor)
            .WithMany(g => g.Estagiarios)
            .HasForeignKey(e => e.GestorId);

        //    - RegistrosDePontos: um Estagiario tem muitos registros; cada registro referencia um Estagiario.
        //      Justificativa: permite modelar histórico de ponto com integridade referencial.
        builder.HasMany(e => e.RegistrosDePontos)
            .WithOne(p => p.Estagiario)
            .HasForeignKey(p => p.EstagiarioId);

        //    - SolicitacoesDeAjustes: um Estagiario pode ter várias solicitações de ajuste.
        //      Justificativa: modela fluxos de correção/historico associados ao Estagiario.
        builder.HasMany(e => e.SolicitacoesDeAjustes)
            .WithOne(s => s.Estagiario)
            .HasForeignKey(s => s.EstagiarioId);

        // Observação final:
        // - Não insira lógica de negócio aqui. Qualquer regra adicional que afete dados deve ser refletida no domínio
        //   e acompanhada de migrações quando modificar o esquema.
    }
}