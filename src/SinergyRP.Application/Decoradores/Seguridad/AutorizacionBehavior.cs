using System.Reflection;
using SinergyRP.Application.Comun.Interfaces;

namespace SinergyRP.Application.Decoradores.Seguridad;

public class AutorizacionBehavior<TSolicitud, TResponse>(IAutorizacionServicio autorizacionServicio): IComportamientoSolicitud<TSolicitud, TResponse>
{
    public async Task<TResponse> Ejecutar(
        TSolicitud solicitud,
        Func<Task<TResponse>> siguiente,
        CancellationToken ct)
    {
        var atributo = typeof(TSolicitud).GetCustomAttribute<RequierePermisosAttribute>();

        // Si no requiere permisos, continuar.
        if (atributo is null)
        {
            return await siguiente();
        }

        // Validar los permisos requeridos.
        var autorizado = await autorizacionServicio.TienePermisosAsync(atributo.Permisos, ct);

        // Interrumpir si no está autorizado.
        if (!autorizado)
        {
            throw new UnauthorizedAccessException("El usuario no tiene los permisos necesarios para ejecutar esta acción.");
        }

        // Continuar con la ejecución.
        return await siguiente();
    }
}