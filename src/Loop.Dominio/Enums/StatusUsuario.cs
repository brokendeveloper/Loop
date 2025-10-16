using System;

namespace Loop.Dominio.Enums
{
    /// <summary>
    /// Representa o estado corrente de um usuário no sistema.
    /// </summary>
    /// <remarks>
    /// Propósito:
    /// - Fornecer um conjunto pequeno e explícito de estados possíveis para usuários, facilitando decisões condicionais e mapeamento para persistência/DTOs.
    ///
    /// Justificativas de design:
    /// - Usar um enum garante valores restritos e legíveis em vez de strings mágicas.
    /// - Manter poucos valores (Ativo/Inativo) melhora a previsibilidade do fluxo de autorização/autenticação.
    /// - Caso seja necessário estender estados no futuro (ex.: Suspenso, Pendente), adicionar novos membros com documentação correspondente.
    ///
    /// Observações sobre persistência/serialização:
    /// - Ao serializar/armazenar, padronizar como inteiros ou strings conforme contrato do repositório/API.
    /// - Se o mapeamento for por inteiro, documentar a convenção de valores para evitar breaking changes ao adicionar novos membros.
    /// </remarks>
    public enum StatusUsuario
    {
        /// <summary>
        /// Indica que o usuário está ativo e pode autenticar/usar recursos conforme suas permissões.
        /// </summary>
        /// <remarks>
        /// Uso típico:
        /// - Permitir login.
        /// - Incluir em consultas ativas e relatórios operacionais.
        /// - Aplicar regras de negócio que dependam de disponibilidade do usuário.
        /// </remarks>
        Ativo = 0,

        /// <summary>
        /// Indica que o usuário está inativo e não deve poder autenticar ou acessar recursos.
        /// </summary>
        /// <remarks>
        /// Uso típico:
        /// - Bloquear autenticação.
        /// - Evitar inclusão em listas públicas ou ativações automáticas.
        /// - Pode representar usuário desativado manualmente, excluído logicamente ou temporariamente suspenso (separar conceitos quando necessário).
        /// </remarks>
        Inativo = 1
    }
}