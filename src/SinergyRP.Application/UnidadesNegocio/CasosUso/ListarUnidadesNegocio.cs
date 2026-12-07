using SinergyRP.Application.Comun.Paginacion;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.UnidadesNegocio.CasosUso;

public sealed record ListarUnidadesNegocioConsulta(
    ContextoOperacion Contexto,
    PaginacionDto Paginacion) : ISolicitud<IResultadoPaginado<UnidadNegocioDto>>;

public sealed class ListarUnidadesNegocioManejador(
    IUnidadNegocioRepositorio repositorio) : IManejadorSolicitud<ListarUnidadesNegocioConsulta, IResultadoPaginado<UnidadNegocioDto>>
{
    public async Task<IResultadoPaginado<UnidadNegocioDto>> Ejecutar(ListarUnidadesNegocioConsulta solicitud, CancellationToken ct)
    {
        var resultado = await repositorio.ObtenerAsync(solicitud.Contexto, solicitud.Paginacion, ct);
        return resultado.Mapear(UnidadNegocioDto.Desde);
    }
}
