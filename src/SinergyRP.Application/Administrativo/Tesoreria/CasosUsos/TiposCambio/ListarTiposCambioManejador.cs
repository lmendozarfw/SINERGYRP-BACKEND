using SinergyRP.Application.Comun.Paginacion;
using SinergyRP.Application.Mediador;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.TiposCambio;


public sealed record ListarTiposCambioConsulta(
    ContextoOperacion Contexto,
    PaginacionDto Paginacion
) : ISolicitud<Resultado<IResultadoPaginado<TipoCambioDto>>>;

public sealed class ListarTiposCambioManejador
(
    ITipoCambioRepositorio repositorio
) : IManejadorSolicitud<ListarTiposCambioConsulta, Resultado<IResultadoPaginado<TipoCambioDto>>>
{
    public async Task<Resultado<IResultadoPaginado<TipoCambioDto>>> Ejecutar(ListarTiposCambioConsulta solicitud, CancellationToken ct)
    {
        var resultado = await repositorio.ObtenerAsync(solicitud.Contexto, solicitud.Paginacion, ct);
        return Resultado<IResultadoPaginado<TipoCambioDto>>.Ok(resultado.Mapear(Map));
    }

    public static TipoCambioDto Map(TipoCambio elemento)
    {
        return new TipoCambioDto
        (
            elemento.Id,
            elemento.IdMonedaOrigen,
            elemento.IdMonedaDestino,
            elemento.MonedaOrigen.Nombre,
            elemento.MonedaDestino.Nombre,
            elemento.Fecha,
            elemento.Valor,
            elemento.Fuente
        );
    }
}