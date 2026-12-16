using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using SinergyRP.Application.Seguridad.Repositorios;

public sealed class ValidarSesionMiddleware(RequestDelegate siguiente)
{
    public async Task InvokeAsync(HttpContext contexto, ISesionRepositorio repositorio)
    {
        var metadata = contexto.GetEndpoint()?.Metadata;
        var requiereAuth = metadata?.OfType<IAuthorizeData>().Any() == true
                           && metadata.OfType<IAllowAnonymous>().Any() != true;
        if (!requiereAuth)
        {
            await siguiente(contexto);
            return;
        }

        if (contexto.User.Identity?.IsAuthenticated != true)
        {
            await siguiente(contexto);
            return;
        }

        var idSesionClaim = contexto.User.FindFirstValue("sesionId");
        if (idSesionClaim is null)
        {
            contexto.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return;
        }
        var idSesion = Guid.Parse(idSesionClaim);
        var sesion = await repositorio.ObtenerPorIdAsync(idSesion);
        if (sesion is null)
        {
            contexto.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return;
        }
        if (sesion.EstaCaducada)
        {
            contexto.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return;
        }
        await siguiente(contexto);
    }
}