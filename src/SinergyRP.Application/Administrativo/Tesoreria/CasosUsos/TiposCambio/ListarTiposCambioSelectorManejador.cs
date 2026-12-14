using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.TiposCambio;

public sealed record ListarTiposCambioSelectorConsulta(

) : ISolicitud<Resultado<ICollection<TipoCambioSelectorDto>>>;

public sealed class ListarTiposCambioSelectorManejador(
    ITipoCambioRepositorio repositorio
) : IManejadorSolicitud<ListarTiposCambioSelectorConsulta, Resultado<ICollection<TipoCambioSelectorDto>>>
{
    public async Task<Resultado<ICollection<TipoCambioSelectorDto>>> Ejecutar(ListarTiposCambioSelectorConsulta solicitud, CancellationToken ct)
    {
        var tiposCambio = await repositorio.ObtenerParaSelectorAsync(ct);
        var resultado = tiposCambio.Select(t => new TipoCambioSelectorDto(
            t.Id,
            t.MonedaOrigen.Nombre, 
            t.MonedaDestino.Nombre, 
            t.Fecha, 
            t.Valor
        )).ToList();
        
        return Resultado<ICollection<TipoCambioSelectorDto>>.Ok(resultado);
    }
}