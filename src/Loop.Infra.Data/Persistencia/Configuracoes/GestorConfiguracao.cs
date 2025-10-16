using Loop.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Loop.Infra.Data.Persistencia.Configuracoes
{
    /// <summary>
    /// Configuração de persistência da entidade <see cref="Gestor"/> para o Entity Framework Core.
    /// </summary>
    /// <remarks>
    /// Responsabilidade:
    /// - Mapear a entidade \`Gestor\` para o esquema do banco de dados, aplicando chaves, restrições
    ///   de colunas e índices que refletem regras de integridade e performance.
    ///
    /// Objetivos principais:
    /// - Tornar explícito como cada propriedade é armazenada (obrigatoriedade, tamanho),
    ///   evitando valores mágicos espalhados pelo código.
    /// - Garantir unicidade e índices onde a regra de negócio exige (ex.: Email, IdExterno).
    /// - Declarar relacionamentos e chaves estrangeiras de forma clara para o EF Core.
    ///
    /// Justificativas de design:
    /// - Definir a chave primária explicitamente evita ambiguidade e melhora leitura do modelo.
    /// - Limitar tamanhos de strings protege o armazenamento e evita dados excessivamente longos.
    /// - Índices únicos no banco protegem contra concorrência e inconsistência que validações em memória
    ///   não conseguem assegurar sozinhas.
    /// - Configurações de persistência complementam (não substituem) as validações do domínio:
    ///   o domínio é responsável por regras de negócio; a configuração aplica restrições técnicas.
    ///
    /// Observações práticas:
    /// - Evite colocar lógica de negócio neste tipo; este arquivo apenas descreve como os dados são armazenados.
    /// - Ao alterar valores (ex.: \`HasMaxLength\`), documente a mudança e considere migrações de banco.
    /// - Considere mapear enums e valores complexos explicitamente se for necessário controle sobre o formato.
    /// </remarks>
    public class GestorConfiguracao : IEntityTypeConfiguration<Gestor>
    {
        /// <summary>
        /// Aplica as configurações de mapeamento para a entidade <see cref="Gestor"/>.
        /// </summary>
        /// <param name="builder">
        /// Fornece a API do EF Core para configurar propriedades, chaves, índices e relacionamentos.
        /// </param>
        /// <remarks>
        /// Ordem das operações e motivações:
        /// 1. Declarar a chave primária primeiro para que o EF conheça a identidade da entidade.
        /// 2. Configurar propriedades (required, max length) para prevenir persistência de dados inválidos.
        /// 3. Definir índices/constraints para garantir unicidade e otimizar consultas.
        /// 4. Declarar relacionamentos (HasOne/WithMany/HasForeignKey) para explicitar dependências entre tabelas.
        ///
        /// Cada seção abaixo possui uma justificativa curta para facilitar entendimento por desenvolvedores iniciantes.
        /// </remarks>
        public void Configure(EntityTypeBuilder<Gestor> builder)
        {
            // 1. Chave primária: identifica unicamente cada registro de Gestor.
            //    Justificativa: necessária para operações CRUD e integridade referencial.
            builder.HasKey(g => g.Id);

            // 2. Propriedades com restrições: garantem integridade básica de dados no nível do banco.
            //    - Nome: obrigatório, tamanho limitado para evitar campos excessivamente longos.
            builder.Property(g => g.Nome)
                .IsRequired()
                .HasMaxLength(150);

            //    - Email: obrigatório, tamanho limitado para compatibilidade com formatos e storage.
            builder.Property(g => g.Email)
                .IsRequired()
                .HasMaxLength(256);

            //    - IdExterno: obrigatório, limite para identidades externas (ex.: sistemas terceiros).
            builder.Property(g => g.IdExterno)
                .IsRequired()
                .HasMaxLength(100);

            // 3. Índices e unicidade: previnem duplicidade e aceleram consultas por essas colunas.
            //    - Email deve ser único para evitar múltiplos gestores com o mesmo e‑mail.
            builder.HasIndex(g => g.Email).IsUnique();

            //    - IdExterno único para prevenir colisões quando integrado a sistemas externos.
            builder.HasIndex(g => g.IdExterno).IsUnique();

            // 4. Relacionamento com Admin:
            //    - Um Gestor pertence a um Admin; um Admin pode ter muitos Gestores.
            //    - A foreign key \`AdminId\` garante integridade referencial no banco.
            //    Observação: não colocar lógica de negócio aqui; apenas declarar como o relacionamento é armazenado.
            builder.HasOne(g => g.Admin)
                .WithMany(a => a.Gestores)
                .HasForeignKey(g => g.AdminId);
        }
    }
}