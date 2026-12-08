using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Comun.Paginacion;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.Paises;

public sealed record ListarPaisesConsulta(
    ContextoOperacion Contexto,
    PaginacionDto Paginacion
) : ISolicitud<Resultado<IResultadoPaginado<PaisDto>>>;

public sealed class ListarPaisesManejador(IPaisRepositorio repositorio) : IManejadorSolicitud<ListarPaisesConsulta, Resultado<IResultadoPaginado<PaisDto>>>
{
    public async Task<Resultado<IResultadoPaginado<PaisDto>>> Ejecutar(ListarPaisesConsulta solicitud, CancellationToken ct)
    {
        var resultado = await repositorio.ObtenerAsync(solicitud.Contexto, solicitud.Paginacion, ct);
        return Resultado<IResultadoPaginado<PaisDto>>.Ok(resultado.Mapear(p => new PaisDto(p.Id, p.Codigo, p.Nombre)));
    }
}
