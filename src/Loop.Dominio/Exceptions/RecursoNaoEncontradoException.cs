using System;
using System.Runtime.Serialization;

namespace Loop.Dominio.Exceptions
{
    /// <summary>
    /// Exceção lançada quando um recurso solicitado não é encontrado no contexto do domínio.
    /// </summary>
    /// <remarks>
    /// Propósito:
    /// - Representar uma condição de ausência de recurso (por exemplo: entidade não existe no repositório).
    ///
    /// Justificativas de design:
    /// - Ter uma exceção específica permite que camadas superiores (aplicação/infra/API) façam mapeamento
    ///   semântica para respostas (por exemplo, HTTP 404 Not Found) e logs mais claros.
    /// - Disponibilizar construtor com <see cref="Exception.InnerException"/> facilita preservação da causa original
    ///   quando a exceção é gerada a partir de outra falha.
    /// - Suportar o construtor de desserialização permite uso seguro em cenários que envolvem transporte/serialização
    ///   de exceções (logs distribuídos, filas, etc.).
    ///
    /// Uso recomendado:
    /// - Lance esta exceção nas regras de aplicação/infraestrutura quando uma requisição referir um recurso inexistente
    ///   (por exemplo: "Administrador não encontrado" ao buscar por id).
    /// - Camadas de apresentação devem capturá‑la e traduzir para resposta apropriada ao cliente (ex.: HTTP 404).
    /// </remarks>
    /// <seealso cref="DomainException"/>
    [Serializable]
    public class RecursoNaoEncontradoException : DomainException
    {
        /// <summary>
        /// Inicializa uma nova instância de <see cref="RecursoNaoEncontradoException"/> com uma mensagem descritiva.
        /// </summary>
        /// <param name="message">Mensagem que descreve qual recurso não foi encontrado (ex.: "Administrador não encontrado.").</param>
        public RecursoNaoEncontradoException(string message) : base(message) { }

        /// <summary>
        /// Inicializa uma nova instância de <see cref="RecursoNaoEncontradoException"/> com mensagem e exceção interna.
        /// </summary>
        /// <param name="message">Mensagem que descreve o erro.</param>
        /// <param name="innerException">Exceção original que causou este erro, preservando a cadeia de causa para diagnóstico.</param>
        public RecursoNaoEncontradoException(string message, Exception innerException) : base(message, innerException) { }

        /// <summary>
        /// Construtor para desserialização, usado pela infraestrutura de serialização para recriar a exceção.
        /// </summary>
        /// <param name="info">Dados de serialização.</param>
        /// <param name="context">Contexto de streaming da serialização.</param>
        protected RecursoNaoEncontradoException(SerializationInfo info, StreamingContext context) : base(info, context) { }
    }
}