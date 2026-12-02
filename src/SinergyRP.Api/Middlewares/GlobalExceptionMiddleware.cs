using Microsoft.AspNetCore.Mvc;
using SinergyRP.Domain.Excepciones;

namespace SinergyRP.Api.Middlewares;

/// <summary>
/// Captura excepciones no controladas y devuelve una respuesta ProblemDetails consistente.
/// Los errores de negocio esperados deben modelarse con ResultPattern, no con excepciones.
/// </summary>
public sealed class GlobalExceptionMiddleware(
    RequestDelegate next,
    ILogger<GlobalExceptionMiddleware> logger,
    IHostEnvironment environment)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            logger.LogDebug("La solicitud fue cancelada. TraceId: {TraceId}", context.TraceIdentifier);
            if (!context.Response.HasStarted)
            {
                context.Response.StatusCode = 499;
            }
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        if (context.Response.HasStarted)
        {
            logger.LogWarning(exception, "La respuesta ya inició; no se pudo escribir el error. TraceId: {TraceId}", context.TraceIdentifier);
            return;
        }

        var (statusCode, title) = exception switch
        {
            ExcepcionDominio ex => ((int)ex.Tipo, ex.Message),
            ArgumentException => (StatusCodes.Status400BadRequest, "Solicitud inválida."),
            KeyNotFoundException => (StatusCodes.Status404NotFound, "Recurso no encontrado."),
            UnauthorizedAccessException ex => (StatusCodes.Status403Forbidden, ex.Message ?? "No autorizado."),
            InvalidOperationException => (StatusCodes.Status409Conflict, "La operación no es válida en el estado actual."),
            _ => (StatusCodes.Status500InternalServerError, "Ocurrió un error interno en el servidor.")
        };

        if (statusCode >= 500)
            logger.LogError(exception, "Error no controlado. TraceId: {TraceId}", context.TraceIdentifier);
        else
            logger.LogWarning(exception, "Excepción controlada por middleware. TraceId: {TraceId}", context.TraceIdentifier);

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Instance = context.Request.Path
        };

        problemDetails.Extensions["traceId"] = context.TraceIdentifier;

        if (environment.IsDevelopment() && statusCode >= 500)
        {
            problemDetails.Detail = exception.Message;
        }

        context.Response.Clear();
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/problem+json";
        await context.Response.WriteAsJsonAsync(problemDetails, context.RequestAborted);
    }
}
