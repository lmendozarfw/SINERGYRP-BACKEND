using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.Monedas;

public sealed record ObtenerMonedaConsulta(ContextoOperacion Contexto, int Id) : ISolicitud<ResultadoOperacion<MonedaDto>>;

public sealed class ObtenerMonedaManejador(IMonedaRepositorio repositorio) : IManejadorSolicitud<ObtenerMonedaConsulta, ResultadoOperacion<MonedaDto>>
{
    public async Task<ResultadoOperacion<MonedaDto>> Ejecutar(ObtenerMonedaConsulta solicitud, CancellationToken ct)
    {
        var moneda = await repositorio.ObtenerPorIdAsync(solicitud.Id, solicitud.Contexto.OrganizacionId, ct);
        return moneda is null
            ? ResultadoOperacion<MonedaDto>.Falla(ErrorOperacion.NoEncontrado, "Moneda no encontrada.")
            : ResultadoOperacion<MonedaDto>.Ok(ListarMonedasManejador.Map(moneda));
    }
}
