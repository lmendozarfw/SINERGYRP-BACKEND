using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.Monedas;

public sealed record ObtenerMonedaConsulta(ContextoOperacion Contexto, int Id) : ISolicitud<Resultado<MonedaDto>>;

public sealed class ObtenerMonedaManejador(IMonedaRepositorio repositorio) : IManejadorSolicitud<ObtenerMonedaConsulta, Resultado<MonedaDto>>
{
    public async Task<Resultado<MonedaDto>> Ejecutar(ObtenerMonedaConsulta solicitud, CancellationToken ct)
    {
        var moneda = await repositorio.ObtenerPorIdAsync(solicitud.Id, solicitud.Contexto.OrganizacionId, ct);
        return moneda is null
            ? Resultado<MonedaDto>.Falla(ErrorOperacion.NoEncontrado, "Moneda no encontrada.")
            : Resultado<MonedaDto>.Ok(ListarMonedasManejador.Map(moneda));
    }
}
