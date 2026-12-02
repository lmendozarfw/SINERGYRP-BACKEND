using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Comun.Paginacion;
using SinergyRP.Application.Mediador;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.Monedas;

public sealed record ListarMonedasConsulta(
    ContextoOperacion Contexto,
    PaginacionDto Paginacion
) : ISolicitud<IResultadoPaginado<MonedaDto>>;


public sealed class ListarMonedasManejador(IMonedaRepositorio repositorio) : IManejadorSolicitud<ListarMonedasConsulta, IResultadoPaginado<MonedaDto>>
{
    public async Task<IResultadoPaginado<MonedaDto>> Ejecutar(ListarMonedasConsulta solicitud, CancellationToken cancellationToken)
    {
        var resultado = await repositorio.ObtenerAsync(solicitud.Contexto, solicitud.Paginacion, cancellationToken);
        return resultado.Mapear(Map);
    }
    public static MonedaDto Map(Moneda moneda)
    {
        return new MonedaDto(
            moneda.Id,
            moneda.IdOrganizacion,
            moneda.Codigo,
            moneda.Nombre,
            moneda.Decimales,
            moneda.Activo
        );
    }
}
