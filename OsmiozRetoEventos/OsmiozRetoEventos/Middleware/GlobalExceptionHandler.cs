using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using OsmiozRetoEventos.Domain.Exceptions;

namespace OsmiozRetoEventos.Api.Middleware;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        int statusCode;
        string title;
        string detail;

        if (exception is DomainException domainEx)
        {
            statusCode = domainEx.StatusCode;
            title = statusCode switch
            {
                StatusCodes.Status400BadRequest => "Solicitud inválida",
                StatusCodes.Status401Unauthorized => "No autenticado",
                StatusCodes.Status403Forbidden => "Acceso denegado",
                StatusCodes.Status404NotFound => "Recurso no encontrado",
                StatusCodes.Status409Conflict => "Conflicto de negocio",
                _ => "Error de dominio"
            };
            detail = domainEx.Message;

            _logger.LogWarning(
                "Error controlado ({StatusCode}) en {Method} {Path}: {Message}",
                statusCode,
                httpContext.Request.Method,
                httpContext.Request.Path,
                domainEx.Message);
        }
        else
        {
            statusCode = StatusCodes.Status500InternalServerError;
            title = "Error interno del servidor";
            detail = "Ocurrió un error inesperado al procesar la solicitud.";

            _logger.LogError(
                exception,
                "Excepción no controlada en {Method} {Path}",
                httpContext.Request.Method,
                httpContext.Request.Path);
        }

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = httpContext.Request.Path
        };
        problemDetails.Extensions["traceId"] = httpContext.TraceIdentifier;

        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

        return true;
    }
}
