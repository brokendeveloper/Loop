using Loop.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Loop.Infra.Data.Persistencia.Configuracoes;

/// <summary>
/// Configuração de persistência para a entidade <see cref="SolicitacaoAjuste"/> usada pelo Entity Framework Core.
/// </summary>
/// <remarks>
/// Propósito:
/// - Centralizar e documentar explicitamente como <see cref="SolicitacaoAjuste"/> é mapeada ao esquema do banco:
///   chave primária, restrições de coluna e requisitos de integridade mínima.
///
/// Responsabilidades:
/// - Garantir que propriedades essenciais sejam obrigatórias no nível do banco para evitar estados inválidos.
/// - Limitar tamanhos de texto quando apropriado para controlar uso de armazenamento e compatibilidade.
/// - Servir como documentação técnica para desenvolvedores iniciantes e avançados, justificando cada escolha.
///
/// Justificativas de design (resumidas):
/// - Definir a chave primária explicitamente torna óbvia a identidade da entidade e evita ambiguidade do modelo.
/// - Marcar campos como obrigatórios previne persistência de registros incompletos que quebrariam relatórios ou fluxos.
/// - Restringir comprimento de textos (HasMaxLength) protege contra entradas inesperadas que podem causar truncamento ou uso excessivo de espaço.
/// - Esta classe NÃO deve conter lógica de negócio; apenas definir como os dados são armazenados.
/// </remarks>
public class SolicitacaoAjusteConfiguracao : IEntityTypeConfiguration<SolicitacaoAjuste>
{
    /// <summary>
    /// Aplica as configurações de mapeamento para a entidade <see cref="SolicitacaoAjuste"/>.
    /// </summary>
    /// <param name="builder">
    /// Instância de <see cref="EntityTypeBuilder{SolicitacaoAjuste}"/> fornecida pelo EF Core para configurar propriedades,
    /// chaves, índices e relacionamentos.
    /// </param>
    /// <remarks>
    /// Ordem aplicada e motivos:
    /// 1. Declarar a chave primária para definir a identidade da entidade (essencial para CRUD e integridade).
    /// 2. Configurar propriedades críticas como obrigatórias para evitar persistência de estados inválidos.
    /// 3. Aplicar limites de tamanho quando relevante para controlar armazenamento e compatibilidade.
    /// </remarks>
    public void Configure(EntityTypeBuilder<SolicitacaoAjuste> builder)
    {
        // 1. Chave primária:
        //    - Define qual propriedade identifica unicamente uma Solicitação de Ajuste no banco.
        //    - Justificativa: necessária para operações de atualização, exclusão e para respeitar relacionamentos.
        builder.HasKey(s => s.Id);

        // 2. Propriedade Justificativa:
        //    - Obrigatória: uma solicitação sem justificativa não faz sentido no fluxo de negócio.
        //    - HasMaxLength(500): límite para evitar texto excessivamente longo que pode prejudicar pesquisa/storage.
        //    - Justificativa técnica: mantém consistência de dados e previne abuso de campo de texto livre.
        builder.Property(s => s.Justificativa)
            .IsRequired()
            .HasMaxLength(500);

        // 3. Propriedade NovaDataHoraEntrada:
        //    - Obrigatória: a solicitação deve informar qual é a nova data/hora de entrada proposta.
        //    - Justificativa técnica: relatórios e regras que calculem diferenças dependem desse valor existir.
        builder.Property(s => s.NovaDataHoraEntrada)
            .IsRequired();

        // 4. Propriedade NovaDataHoraSaida:
        //    - Obrigatória: assim como a entrada, a saída proposta é necessária para cálculos de jornada e validação.
        //    - Observação: se o domínio admitir solicitações apenas de entrada ou apenas de saída, essas restrições
        //      devem ser refletidas também no domínio; aqui documentamos e aplicamos a restrição técnica atual.
        builder.Property(s => s.NovaDataHoraSaida)
            .IsRequired();

        // 5. Propriedade Status:
        //    - Obrigatória: status representa o estado do fluxo (ex.: Pendente, Aprovado, Rejeitado) e não pode ser nulo.
        //    - Justificativa técnica: evita ambiguidade no processamento e nos relatórios que dependem do status.
        builder.Property(s => s.Status)
            .IsRequired();

        // Observação final:
        // - Se alterações posteriores forem necessárias (ex.: tornar uma data opcional), documente a razão,
        //   atualize validações de domínio e gere migrações de banco correspondentes.
    }
}