using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;
using SinergyRP.Application.Seguridad.Repositorios;

namespace SinergyRP.Application.Autenticacion.CasosUso;

public sealed record CerrarSesionSolicitud(
    ContextoOperacion Contexto
) : ISolicitud<ResultadoOperacion<bool>>;

public sealed class CerrarSesionManejador(
    ISesionRepositorio sesionRepositorio,
    IUnitOfWork unitOfWork
) : IManejadorSolicitud<CerrarSesionSolicitud, ResultadoOperacion<bool>>
{
    public async Task<ResultadoOperacion<bool>> Ejecutar(CerrarSesionSolicitud solicitud, CancellationToken ct)
    {
        // se obiene la sesion
        var idSesion = solicitud.Contexto.idSesion;
        var sesion = await sesionRepositorio.ObtenerPorIdAsync(idSesion, ct);
        if (sesion is null)
        {
            return ResultadoOperacion<bool>.Falla(ErrorOperacion.NoEncontrado, "No se ha encontrado la sesión del usuario.");
        }
        // caducar sesion
        sesion.Revocar();
        await unitOfWork.SaveChangesAsync(ct);
        return ResultadoOperacion<bool>.Ok(true);
    }
}