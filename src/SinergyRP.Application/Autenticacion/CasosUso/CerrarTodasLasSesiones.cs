using SinergyRP.Application.Mediador;
using SinergyRP.Application.Seguridad.Repositorios;

namespace SinergyRP.Application.Autenticacion.CasosUso;

public sealed record CerrarTodasLasSesionsSolicitud(bool ExcluyeUsuarioEjecutor = false);

public sealed record CerrarTodasLasSesionesComando(
    int? IdUsuario
) : ISolicitud<Resultado<bool>>;

public sealed class CerrarTodasLasSesionesManejador
(
    ISesionRepositorio sesionRepositorio
) : IManejadorSolicitud<CerrarTodasLasSesionesComando, Resultado<bool>>
{
    public async Task<Resultado<bool>> Ejecutar(CerrarTodasLasSesionesComando solicitud, CancellationToken ct)
    {
        await sesionRepositorio.RevocarTodasAsync(solicitud.IdUsuario, ct);
        return Resultado<bool>.Ok(true);
    }
}