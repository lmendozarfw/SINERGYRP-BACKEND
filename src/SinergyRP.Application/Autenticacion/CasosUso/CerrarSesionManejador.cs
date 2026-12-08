using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;
using SinergyRP.Application.Seguridad.Repositorios;

namespace SinergyRP.Application.Autenticacion.CasosUso;

public sealed record CerrarSesionSolicitud(
    ContextoOperacion Contexto
) : ISolicitud<Resultado<bool>>;

public sealed class CerrarSesionManejador(
    ISesionRepositorio sesionRepositorio,
    IUnitOfWork unitOfWork
) : IManejadorSolicitud<CerrarSesionSolicitud, Resultado<bool>>
{
    public async Task<Resultado<bool>> Ejecutar(CerrarSesionSolicitud solicitud, CancellationToken ct)
    {
        // se obiene la sesion
        var idSesion = solicitud.Contexto.idSesion;
        var sesion = await sesionRepositorio.ObtenerPorIdAsync(idSesion, ct);
        if (sesion is null)
        {
            return Resultado<bool>.Falla(ErrorOperacion.NoEncontrado, "No se ha encontrado la sesión del usuario.");
        }
        // caducar sesion
        sesion.Revocar();
        await unitOfWork.SaveChangesAsync(ct);
        return Resultado<bool>.Ok(true);
    }
}