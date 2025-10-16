using System.Net;
using System.Reflection;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;
using Loop.Dominio.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Loop.API.Middlewares;

/// <summary>
/// Middleware responsável pelo tratamento centralizado de exceções não tratadas na pipeline HTTP.
/// </summary>
/// <remarks>
/// Responsabilidades principais:
/// - Interceptar exceções não tratadas que ocorram durante o processamento de uma requisição HTTP.
/// - Traduzir exceções específicas em respostas HTTP apropriadas (códigos de status e payloads JSON).
/// - Garantir que erros inesperados sejam logados para diagnóstico sem vazar detalhes sensíveis ao cliente.
/// - Normalizar a forma das respostas de erro para que camadas superiores (clientes front-end / APIs) tenham contrato previsível.
///
/// Justificativas de design:
/// - Centralizar o tratamento de exceções evita duplicação de lógica de erro em vários locais do código.
/// - Mapear exceções de domínio/validação para códigos HTTP permite que a API comunique corretamente a natureza do erro (400, 404, 409, etc.).
/// - Desembrulhar `TargetInvocationException` é necessário porque frameworks/reflection frequentemente empacotam a exceção real dentro dela; queremos a causa raiz.
/// - Uso de `WriteAsJsonAsync` mantém a resposta consistente e com Content-Type correto para clientes que esperam JSON.
/// </remarks>
public class GlobalExceptionHandlerMiddleware
{
    /// <summary>
    /// Delegate para invocar o próximo componente na pipeline de requisição.
    /// </summary>
    /// <remarks>
    /// A pipeline do ASP.NET Core é composta por middlewares encadeados; este campo armazena o próximo middleware que deve ser executado.
    /// </remarks>
    private readonly RequestDelegate _next;

    /// <summary>
    /// Logger para registrar informações de erro e alertas operacionais.
    /// </summary>
    /// <remarks>
    /// Utilizado para gravar a stack trace e contexto da exceção quando ocorrer um erro inesperado.
    /// Logs são importantes para investigação sem expor detalhes sensíveis ao cliente.
    /// </remarks>
    private readonly ILogger<GlobalExceptionHandlerMiddleware> _logger;

    /// <summary>
    /// Inicializa uma nova instância de <see cref="GlobalExceptionHandlerMiddleware"/>.
    /// </summary>
    /// <param name="next">Próximo middleware na pipeline. Deve ser fornecido pelo host.</param>
    /// <param name="logger">Instância de logger para registrar eventos e exceções.</param>
    /// <remarks>
    /// As dependências são injetadas pelo container de DI do ASP.NET Core (composition root).
    /// </remarks>
    public GlobalExceptionHandlerMiddleware(RequestDelegate next, ILogger<GlobalExceptionHandlerMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    /// <summary>
    /// Ponto de entrada do middleware que executa o próximo componente e captura exceções.
    /// </summary>
    /// <param name="context">Contexto HTTP atual. Não deve ser nulo quando invocado pelo framework.</param>
    /// <returns>Uma <see cref="Task"/> que representa a conclusão assíncrona da execução do middleware.</returns>
    /// <remarks>
    /// Fluxo de execução:
    /// 1. Tenta executar o próximo middleware com await _next(context).
    /// 2. Se ocorrer qualquer exceção, captura-a e delega o mapeamento/serialização para <see cref="HandleExceptionAsync"/>.
    ///
    /// Justificativa:
    /// - O uso de try/catch aqui garante que todas as exceções ocorridas mais abaixo na pipeline possam ser tratadas centralmente.
    /// - O método é assíncrono para suportar handlers I/O-bound e evitar bloqueio de threads.
    /// </remarks>
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    /// <summary>
    /// Mapeia exceções específicas para respostas HTTP apropriadas e escreve o payload JSON.
    /// </summary>
    /// <param name="context">Contexto HTTP da requisição atual.</param>
    /// <param name="exception">Exceção capturada que deve ser tratada e traduzida para resposta HTTP.</param>
    /// <returns>Uma <see cref="Task"/> que representa a operação assíncrona de escrita da resposta.</returns>
    /// <exception cref="ArgumentNullException">Se <paramref name="context"/> ou <paramref name="exception"/> forem nulos.</exception>
    /// <remarks>
    /// Comportamento detalhado:
    /// - Se a exceção for um <see cref="TargetInvocationException"/>, desempacota <see cref="Exception.InnerException"/>
    ///   porque frameworks que executam métodos por reflexão embalarem frequentemente a exceção real dentro dele.
    /// - Define o Content-Type como "application/json" para garantir que o cliente interprete corretamente a resposta.
    /// - Faz correspondência por tipo de exceção:
    ///   * <see cref="ValidationException"/> -> 400 Bad Request com lista de erros (propName e message).
    ///   * <see cref="ConflitoDeRecursoException"/> -> 409 Conflict com mensagem do conflito.
    ///   * <see cref="RecursoNaoEncontradoException"/> -> 404 Not Found com mensagem de recurso não encontrado.
    ///   * Qualquer outro tipo -> 500 Internal Server Error; o erro é logado e uma mensagem genérica é retornada para o cliente.
    ///
    /// Justificativas de segurança e usabilidade:
    /// - Erros inesperados retornam mensagem genérica ao cliente para evitar exposição de detalhes sensíveis (stack trace, dados internos).
    /// - Erros de validação retornam detalhes úteis para que o integrador/cliente corrija a requisição.
    /// </remarks>
    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        if (context == null) throw new ArgumentNullException(nameof(context));
        if (exception == null) throw new ArgumentNullException(nameof(exception));

        // Se a exceção veio de reflexão, usamos a causa raiz para um mapeamento mais preciso.
        if (exception is TargetInvocationException && exception.InnerException != null)
        {
            exception = exception.InnerException;
        }

        context.Response.ContentType = "application/json";
        var response = context.Response;

        switch (exception)
        {
            case ValidationException validationException:
                // 400: Erro de validação de entrada; retornamos as propriedades e mensagens para correção do cliente.
                response.StatusCode = (int)HttpStatusCode.BadRequest;
                var validationErrors = validationException.Errors
                    .Select(e => new { Property = e.PropertyName, Error = e.ErrorMessage });
                await response.WriteAsJsonAsync(new { errors = validationErrors });
                break;
            
            case ValidacaoDominioException domainValidationException:
                // 400: Erro de validação no dominio; retornamos as propriedades e mensagens para correção do cliente.
                response.StatusCode = (int)HttpStatusCode.BadRequest; 
                await response.WriteAsJsonAsync(new { error = domainValidationException.Message });
                break;

            case ConflitoDeRecursoException conflitoException:
                // 409: Conflito de recurso (por exemplo, tentativa de criar recurso duplicado).
                response.StatusCode = (int)HttpStatusCode.Conflict;
                await response.WriteAsJsonAsync(new { error = conflitoException.Message });
                break;

            case RecursoNaoEncontradoException notFoundException:
                // 404: Recurso solicitado não encontrado.
                response.StatusCode = (int)HttpStatusCode.NotFound;
                await response.WriteAsJsonAsync(new { error = notFoundException.Message });
                break;

            default:
                // 500: Erro inesperado - logamos detalhes e retornamos mensagem genérica ao cliente.
                response.StatusCode = (int)HttpStatusCode.InternalServerError;
                _logger.LogError(exception, "Um erro inesperado ocorreu durante o processamento da requisição.");
                await response.WriteAsJsonAsync(new { error = "Ocorreu um erro inesperado no servidor." });
                break;
        }
    }
}