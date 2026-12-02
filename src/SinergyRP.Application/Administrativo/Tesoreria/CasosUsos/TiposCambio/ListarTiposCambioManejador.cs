using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Comun.Paginacion;
using SinergyRP.Application.Mediador;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;

public sealed record ListarTiposCambioConsulta(
    ContextoOperacion Contexto,
    PaginacionDto Paginacion
) : ISolicitud<IResultadoPaginado<TipoCambioDto>>;

public sealed class ListarTiposCambioManejador
(
    ITipoCambioRepositorio repositorio
) : IManejadorSolicitud<ListarTiposCambioConsulta, IResultadoPaginado<TipoCambioDto>>
{
    public async Task<IResultadoPaginado<TipoCambioDto>> Ejecutar(ListarTiposCambioConsulta solicitud, CancellationToken ct)
    {
        var resultado = await repositorio.ObtenerAsync(solicitud.Contexto, solicitud.Paginacion, ct);
        return resultado.Mapear(Map);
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
            elemento.Valor
        );
    }
}