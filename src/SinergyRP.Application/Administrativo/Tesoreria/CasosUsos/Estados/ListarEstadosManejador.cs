using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Comun.Paginacion;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.Estados;

public sealed record ListarEstadosConsulta(
    ContextoOperacion Contexto,
    PaginacionDto Paginacion
) : ISolicitud<Resultado<IResultadoPaginado<EstadoDto>>>;

public sealed class ListarEstadosManejador(IEstadoRepositorio repositorio) : IManejadorSolicitud<ListarEstadosConsulta, Resultado<IResultadoPaginado<EstadoDto>>>
{
    public async Task<Resultado<IResultadoPaginado<EstadoDto>>> Ejecutar(ListarEstadosConsulta solicitud, CancellationToken ct)
    {
        var resultado = await repositorio.ObtenerAsync(solicitud.Contexto, solicitud.Paginacion, ct);
        return Resultado<IResultadoPaginado<EstadoDto>>.Ok(resultado.Mapear(e => new EstadoDto(e.Id, e.Codigo, e.Nombre, e.IdPais)));
    }
}
