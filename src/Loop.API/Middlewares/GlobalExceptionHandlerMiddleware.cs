using System.Net;
using System.Reflection; // Para encontrar o HttpStatusCode
using FluentValidation; // Para encontrar a ValidationException
using Loop.Dominio.Exceptions; 

namespace Loop.API.Middlewares;

public class GlobalExceptionHandlerMiddleware
{
     private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionHandlerMiddleware> _logger;

        public GlobalExceptionHandlerMiddleware(RequestDelegate next, ILogger<GlobalExceptionHandlerMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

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

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            if (exception is TargetInvocationException && exception.InnerException != null)
            {
                exception = exception.InnerException;
            }
            context.Response.ContentType = "application/json";
            var response = context.Response;

            
            switch (exception)
            {
                
                case ValidationException validationException:
                    response.StatusCode = (int)HttpStatusCode.BadRequest; // 400
                    
                    var validationErrors = validationException.Errors.Select(e => new { e.PropertyName, e.ErrorMessage });
                    await response.WriteAsJsonAsync(new { errors = validationErrors });
                    break;
                
                case ConflitoDeRecursoException conflitoException:
                    response.StatusCode = (int)HttpStatusCode.Conflict; // 409
                    await response.WriteAsJsonAsync(new { error = conflitoException.Message });
                    break;
                
                

                default:
                    response.StatusCode = (int)HttpStatusCode.InternalServerError; // 500
                    _logger.LogError(exception, "Um erro inesperado ocorreu.");
                    await response.WriteAsJsonAsync(new { error = "Ocorreu um erro inesperado no servidor." });
                    break;
            }
        }
    
}