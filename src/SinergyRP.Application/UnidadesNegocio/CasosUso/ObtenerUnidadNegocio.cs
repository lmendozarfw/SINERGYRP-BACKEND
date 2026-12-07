using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.UnidadesNegocio.CasosUso;

public sealed record ObtenerUnidadNegocioConsulta(
    ContextoOperacion Contexto,
    int Id) : ISolicitud<ResultadoOperacion<UnidadNegocioDto>>;

public sealed class ObtenerUnidadNegocioManejador(
    IUnidadNegocioRepositorio repositorio) : IManejadorSolicitud<ObtenerUnidadNegocioConsulta, ResultadoOperacion<UnidadNegocioDto>>
{
    public async Task<ResultadoOperacion<UnidadNegocioDto>> Ejecutar(ObtenerUnidadNegocioConsulta solicitud, CancellationToken ct)
    {
        var unidadNegocio = await repositorio.ObtenerPorIdAsync(solicitud.Id, solicitud.Contexto.OrganizacionId, ct);
        return unidadNegocio is null
            ? ResultadoOperacion<UnidadNegocioDto>.Falla(ErrorOperacion.NoEncontrado, "Unidad de negocio no encontrada.")
            : ResultadoOperacion<UnidadNegocioDto>.Ok(UnidadNegocioDto.Desde(unidadNegocio));
    }
}
