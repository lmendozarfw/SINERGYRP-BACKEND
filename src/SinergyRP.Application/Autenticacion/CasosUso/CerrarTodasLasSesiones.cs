using SinergyRP.Application.Mediador;
using SinergyRP.Application.Seguridad.Repositorios;

namespace SinergyRP.Application.Autenticacion.CasosUso;

public sealed record CerrarTodasLasSesiones(

) : ISolicitud<Resultado<bool>>;

public sealed class CerrarTodasLasSesionesManejador
(
    ISesionRepositorio sesionRepositorio
) : IManejadorSolicitud<CerrarTodasLasSesiones, Resultado<bool>>
{
    public async Task<Resultado<bool>> Ejecutar(CerrarTodasLasSesiones solicitud, CancellationToken ct)
    {
        await sesionRepositorio.RevocarTodasAsync(ct);
        return Resultado<bool>.Ok(true);
    }
}