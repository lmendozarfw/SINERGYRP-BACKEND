using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.UnidadesNegocio.CasosUso;

public sealed record ObtenerUnidadNegocioConsulta(
    ContextoOperacion Contexto,
    int Id) : ISolicitud<Resultado<UnidadNegocioDto>>;

public sealed class ObtenerUnidadNegocioManejador(
    IUnidadNegocioRepositorio repositorio) : IManejadorSolicitud<ObtenerUnidadNegocioConsulta, Resultado<UnidadNegocioDto>>
{
    public async Task<Resultado<UnidadNegocioDto>> Ejecutar(ObtenerUnidadNegocioConsulta solicitud, CancellationToken ct)
    {
        var unidadNegocio = await repositorio.ObtenerPorIdAsync(solicitud.Id, solicitud.Contexto.OrganizacionId, ct);
        return unidadNegocio is null
            ? Resultado<UnidadNegocioDto>.Falla(ErrorOperacion.NoEncontrado, "Unidad de negocio no encontrada.")
            : Resultado<UnidadNegocioDto>.Ok(UnidadNegocioDto.Desde(unidadNegocio));
    }
}
