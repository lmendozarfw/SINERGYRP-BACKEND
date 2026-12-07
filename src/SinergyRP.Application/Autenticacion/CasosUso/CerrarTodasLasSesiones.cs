using SinergyRP.Application.Mediador;
using SinergyRP.Application.Seguridad.Repositorios;

namespace SinergyRP.Application.Autenticacion.CasosUso;

public sealed record CerrarTodasLasSesiones(

) : ISolicitud<ResultadoOperacion<bool>>;

public sealed class CerrarTodasLasSesionesManejador
(
    ISesionRepositorio sesionRepositorio
) : IManejadorSolicitud<CerrarTodasLasSesiones, ResultadoOperacion<bool>>
{
    public async Task<ResultadoOperacion<bool>> Ejecutar(CerrarTodasLasSesiones solicitud, CancellationToken ct)
    {
        await sesionRepositorio.RevocarTodasAsync(ct);
        return ResultadoOperacion<bool>.Ok(true);
    }
}