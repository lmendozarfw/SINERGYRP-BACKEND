using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Comun.Paginacion;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.TiposIva;


public sealed record ListarTiposIvaConsulta(
    ContextoOperacion Contexto,
    PaginacionDto Paginacion
) : ISolicitud<Resultado<IResultadoPaginado<TipoIvaDto>>>;

public sealed class ListarTiposIvaManejador
(
    ITipoIvaRepositorio repositorio
) : IManejadorSolicitud<ListarTiposIvaConsulta, Resultado<IResultadoPaginado<TipoIvaDto>>>
{
    public async Task<Resultado<IResultadoPaginado<TipoIvaDto>>> Ejecutar(ListarTiposIvaConsulta solicitud, CancellationToken ct)
    {
        var resultado = await repositorio.ObtenerAsync(solicitud.Contexto, solicitud.Paginacion, ct);
        return Resultado<IResultadoPaginado<TipoIvaDto>>.Ok(resultado.Mapear(Map));
    }

    public static TipoIvaDto Map(TipoIva elemento)
    {
        return new TipoIvaDto
        (
            elemento.Id,
            elemento.Codigo,
            elemento.Nombre,
            elemento.Tasa
        );
    }
}