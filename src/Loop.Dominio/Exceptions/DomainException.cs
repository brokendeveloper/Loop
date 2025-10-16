using System;
using System.Runtime.Serialization;

namespace Loop.Dominio.Exceptions;

/// <summary>
/// Exceção base abstrata para erros de negócio do domínio.
/// </summary>
/// <remarks>
/// Propósito:
/// - Fornecer uma raiz semântica para todas as exceções que representam violações de regras de domínio,
///   permitindo mapeamento consistente para camadas superiores (por exemplo: API -> HTTP 4xx/5xx).
///
/// Justificativas de design:
/// - Ter uma exceção base específica (em vez de lançar <see cref="System.Exception"/> ou mensagens mágicas)
///   melhora a expressividade do código e facilita tratamento centralizado.
/// - Tornar a classe <see cref="SerializableAttribute"/> e expor o construtor de desserialização
///   permite suportar cenários onde exceções são transmitidas entre domínios/processos (por exemplo: logging remoto,
///   distribuição em filas de mensagens) sem perder informações essenciais.
/// - Expor construtores que aceitam <see cref="Exception.InnerException"/> permite encadear causas-reais,
///   o que é útil para diagnóstico sem violar a abstração do domínio.
///
/// Uso recomendado:
/// - Herdar desta classe para representar erros de negócio específicos (por exemplo: <see cref="ConflitoDeRecursoException"/>).
/// - Mensagens devem ser claras e orientadas a desenvolvedores/integradores; evitar incluir dados sensíveis.
/// - Camadas de aplicação/infra devem traduzir instâncias em respostas apropriadas (logs, códigos HTTP, etc.).
/// </remarks>
[Serializable]
public abstract class DomainException : Exception
{
    /// <summary>
    /// Inicializa uma nova instância de <see cref="DomainException"/> com a mensagem informada.
    /// </summary>
    /// <param name="message">Descrição legível do erro de domínio; deve ser concisa e informativa.</param>
    protected DomainException(string message) : base(message) { }

    /// <summary>
    /// Inicializa uma nova instância de <see cref="DomainException"/> com mensagem e exceção interna.
    /// </summary>
    /// <param name="message">Mensagem descritiva do erro de domínio.</param>
    /// <param name="innerException">Exceção que causou esta exceção, para preservação da cadeia de causa.</param>
    protected DomainException(string message, Exception innerException) : base(message, innerException) { }

    /// <summary>
    /// Construtor usado pela infraestrutura de desserialização para recriar a exceção a partir de dados serializados.
    /// </summary>
    /// <param name="info">Dados de serialização.</param>
    /// <param name="context">Contexto de streaming da serialização.</param>
    protected DomainException(SerializationInfo info, StreamingContext context) : base(info, context) { }
}