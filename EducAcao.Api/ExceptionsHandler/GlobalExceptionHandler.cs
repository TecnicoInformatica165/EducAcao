using EducAcao.Api.Exceptions;
using EducAcao.Core.Exceptions;
using Microsoft.AspNetCore.Diagnostics;

namespace EducAcao.Api.ExceptionsHandler;

public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (statusCode, message) = exception switch
        {
            CoreException core => (StatusCodes.Status400BadRequest, core.Message),
            ResourceAlreadyExistsException duplicate => (StatusCodes.Status409Conflict, duplicate.Message),
            BadHttpRequestException badRequest => (StatusCodes.Status400BadRequest, "O corpo da requisição é obrigatório."),
            _ => (StatusCodes.Status500InternalServerError, "Ocorreu um erro inesperado.")
        };

        if (statusCode == StatusCodes.Status500InternalServerError)
            logger.LogError(exception, "Erro inesperado capturado pelo middleware.");

        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(new { Message = message }, cancellationToken);
        return true;
    }
}