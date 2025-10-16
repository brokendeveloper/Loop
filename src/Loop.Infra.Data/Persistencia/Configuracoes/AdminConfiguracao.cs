using Loop.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Loop.Infra.Data.Persistencia.Configuracoes;

/// <summary>
/// Configuração de persistência para a entidade <see cref="Admin"/> no Entity Framework Core.
/// </summary>
/// <remarks>
/// Propósito:
/// <para>
/// Centralizar e explicitamente declarar como a entidade <see cref="Admin"/> é representada no banco
/// de dados: chave primária, restrições de colunas e índices. Essas regras complementam, mas não
/// substituem, as validações do domínio.
/// </para>
///
/// Justificativa de design:
/// <para>
/// - Ter configurações explícitas evita comportamentos implícitos do EF Core que podem variar entre
///   versões e facilita a leitura do modelo por qualquer desenvolvedor.
/// - Limitar tamanhos e marcar campos como obrigatórios protege contra dados inválidos e controla
///   o espaço em disco e performance.
/// - Índices únicos no banco garantem unicidade a nível persistente, protegendo contra condições de
///   corrida e falhas de validação em memória.
/// </para>
///
/// Uso:
/// <para>
/// - Mantenha aqui apenas mapeamento de persistência (sem lógica de negócio).
/// - Ao alterar valores como <c>HasMaxLength</c>, registre migrações e comunique dependentes.
/// </para>
/// </remarks>
public class AdminConfiguracao : IEntityTypeConfiguration<Admin>
{
    /// <summary>
    /// Aplica as configurações de mapeamento para a entidade <see cref="Admin"/>.
    /// </summary>
    /// <param name="builder">
    /// <see cref="EntityTypeBuilder{Admin}"/> fornecido pelo EF Core para configurar propriedades,
    /// chaves, índices e relacionamentos.
    /// </param>
    /// <remarks>
    /// Ordem e razão das operações:
    /// 1. Declaração da chave primária para identificar a entidade.
    /// 2. Configuração de propriedades (requerido, tamanho) para garantir integridade básica.
    /// 3. Aplicação de índices/constraints para garantir unicidade e performance.
    /// </remarks>
    public void Configure(EntityTypeBuilder<Admin> builder)
    {
        // 1. Chave primária: define a identidade da entidade no banco.
        //    Justificativa: essenciais para operações CRUD e integridade referencial.
        builder.HasKey(a => a.Id);

        // 2. Propriedades com restrições: evitam persistir dados inválidos.
        //    - Nome: obrigatório e com tamanho máximo razoável para evitar textos excessivamente longos.
        //      Justificativa: limita uso de storage e evita problemas de exibição.
        builder.Property(a => a.Nome)
            .IsRequired()
            .HasMaxLength(150);

        //    - Email: obrigatório e com comprimento compatível com padrões comuns.
        //      Justificativa: email é usado para identificação/contato; tamanho 256 cobre formatos e domínios longos.
        builder.Property(a => a.Email)
            .IsRequired()
            .HasMaxLength(256);

        //    - IdExterno: obrigatório para integração com sistemas terceiros; limite evita colisoes de armazenamento.
        //      Justificativa: garante consistência ao referenciar identificadores externos.
        builder.Property(a => a.IdExterno)
            .IsRequired()
            .HasMaxLength(100);

        // 3. Índices e unicidade: garantem unicidade ao nível do banco e melhoram performance de busca.
        //    - Email: índice único para prevenir múltiplos administradores com mesmo e‑mail.
        //      Justificativa: regra de negócio comum e proteção contra concorrência.
        builder.HasIndex(a => a.Email).IsUnique();

        //    - IdExterno: índice único para evitar colisões com integrações externas.
        //      Justificativa: mantém integridade ao sincronizar entidades entre sistemas.
        builder.HasIndex(a => a.IdExterno).IsUnique();

        // Observação final:
        // - Não colocar lógica de negócio aqui. Qualquer regra adicional que afete dados deve ser refletida
        //   também nas validações do domínio e acompanhada de migrações quando alterar o esquema.
    }
}