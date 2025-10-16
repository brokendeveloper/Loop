namespace Loop.Dominio.Exceptions
{
    /// <summary>
    /// Exceção lançada quando ocorre um conflito de recurso no domínio.
    /// </summary>
    /// <remarks>
    /// Propósito:
    /// <para>
    /// Representa uma condição de erro onde a operação solicitada não pode ser completada
    /// porque ela conflita com o estado atual do sistema ou de um recurso (por exemplo:
    /// tentativa de criar um registro duplicado, violação de regra de unicidade, ou operação
    /// concorrente que torna a ação inválida).
    /// </para>
    /// Justificativa de design:
    /// <para>
    /// - Encapsular conflitos de recurso em uma exceção especializada facilita o mapeamento
    ///   desses erros para um código HTTP apropriado (tipicamente 409 Conflict) nas camadas
    ///   superiores (API / presentation).
    /// - Nomear explicitamente a exceção torna o código mais legível e evita o uso de
    ///   mensagens mágicas ou verificação por texto.
    /// </para>
    /// Uso recomendado:
    /// <para>
    /// - Lance esta exceção em regras de domínio quando uma operação violar uma restrição
    ///   de negócio relativa a conciliação de estado entre entidades (por exemplo: tentativa
    ///   de adicionar um usuário com e‑mail já existente sob a mesma razão social).
    /// - A camada de aplicação/infraestrutura deverá capturá‑la e convertê‑la em uma resposta
    ///   adequada ao cliente (ex.: HTTP 409) sem expor detalhes sensíveis.
    /// </para>
    /// Observações de implementação:
    /// <para>
    /// - A classe herda de <see cref="DomainException"/> para manter a semântica de exceções
    ///   do domínio centralizada; a tradução para representações técnicas (códigos HTTP, logs)
    ///   deve ocorrer fora do domínio.
    /// - Mantenha a mensagem orientada ao desenvolvedor/integrador; não inclua dados sensíveis
    ///   que possam vazar para logs ou respostas externas sem sanitização.
    /// </para>
    /// </remarks>
    /// <seealso cref="DomainException"/>
    public class ConflitoDeRecursoException : DomainException
    {
        /// <summary>
        /// Inicializa uma nova instância de <see cref="ConflitoDeRecursoException"/> com uma mensagem descritiva.
        /// </summary>
        /// <param name="message">
        /// Mensagem que descreve o conflito. Deve ser clara, curta e orientada ao desenvolvedor
        /// ou integrador que receberá a exceção (por exemplo: "Usuário com e‑mail já existe.").
        /// </param>
        /// <remarks>
        /// Justificativa:
        /// <para>
        /// Fornecer uma mensagem específica facilita diagnóstico e mapeamento para respostas ao cliente.
        /// Evite mensagens que exponham dados sensíveis ou internos do sistema.
        /// </para>
        /// </remarks>
        public ConflitoDeRecursoException(string message) : base(message) { }
    }
}