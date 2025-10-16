using Loop.Aplicacao.Interfaces.Mediator;

namespace Loop.Aplicacao.Comandos.GestorComandos.AtualizarGestor
{
    /// <summary>
    /// Comando que representa a intenção de atualizar um gestor no sistema.
    /// </summary>
    /// <remarks>
    /// Propósito:
    /// - Este tipo é um DTO simples usado pelo padrão Mediator para transportar dados do controlador até o handler.
    /// - Não aplica validações complexas de negócio; validações devem ser realizadas no handler ou na entidade de domínio.
    ///
    /// Justificativas de design:
    /// - Manter o comando simples e serializável facilita a integração com camadas de transporte (HTTP, mensageria).
    /// - Documentar expectativas (por exemplo, que o <see cref="Id"/> venha da rota) evita ambiguidade para consumidores da API.
    /// - Propriedades mutáveis (get/set) são apropriadas aqui porque frameworks de binding/serialização precisam atribuir valores.
    /// </remarks>
    public class AtualizarGestorCommand : IRequest<Unit>
    {
        /// <summary>
        /// Identificador do gestor a ser atualizado.
        /// </summary>
        /// <value>Deve ser um inteiro positivo (> 0). O valor normalmente é definido a partir da rota HTTP no controlador.</value>
        /// <remarks>
        /// Justificativa:
        /// - O comando exige o Id para que o handler saiba qual entidade alterar.
        /// - É responsabilidade do controlador garantir que o Id de rota prevaleça sobre qualquer valor enviado no corpo.
        /// - O handler deve validar que o Id é válido e que o recurso existe; o comando apenas transporta o valor.
        /// </remarks>
        public int Id { get; set; }

        /// <summary>
        /// Novo nome do gestor.
        /// </summary>
        /// <value>Texto livre; não deve ser nulo, vazio ou composto apenas por espaços em branco quando submetido para atualização.</value>
        /// <remarks>
        /// Justificativa:
        /// - O comando aceita o campo como string simples porque formatos de validação (por exemplo, tamanho, pattern)
        ///   pertencem à camada de aplicação ou ao domínio.
        /// - O handler/entidade é responsável por rejeitar valores inválidos e lançar exceções de validação apropriadas.
        /// </remarks>
        public string Nome { get; set; }

        /// <summary>
        /// Novo setor do gestor.
        /// </summary>
        /// <value>Texto livre; não deve ser nulo, vazio ou composto apenas por espaços em branco quando submetido para atualização.</value>
        /// <remarks>
        /// Justificativa:
        /// - O setor é usado para segmentação e regras de autorização; portanto, precisa ser transportado pelo comando.
        /// - Validações (por exemplo, pertencimento a um conjunto de setores válidos) devem ocorrer no handler ou domínio.
        /// </remarks>
        public string Setor { get; set; }
    }
}