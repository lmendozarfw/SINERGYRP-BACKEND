using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.Monedas;

public sealed record ListarMonedasSelectorConsulta(

) : ISolicitud<Resultado<ICollection<MonedaSelectorDto>>>;

public sealed class ListarMonedasSelectorManejador(
    IMonedaRepositorio repositorio
) : IManejadorSolicitud<ListarMonedasSelectorConsulta, Resultado<ICollection<MonedaSelectorDto>>>
{
    public async Task<Resultado<ICollection<MonedaSelectorDto>>> Ejecutar(ListarMonedasSelectorConsulta solicitud, CancellationToken ct)
    {
        var tiposCambio = await repositorio.ObtenerParaSelectorAsync(ct);
        var resultado = tiposCambio.Select(m => new MonedaSelectorDto(
            m.Id,
            m.Nombre
        )).ToList();
        
        return Resultado<ICollection<MonedaSelectorDto>>.Ok(resultado);
    }
}