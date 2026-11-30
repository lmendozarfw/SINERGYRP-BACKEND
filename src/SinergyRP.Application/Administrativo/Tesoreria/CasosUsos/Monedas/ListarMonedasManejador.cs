using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.Monedas;

public sealed record ListarMonedasConsulta(ContextoOperacion Contexto) : ISolicitud<IReadOnlyList<MonedaRespuesta>>;


public sealed class ListarMonedasManejador(IMonedaRepositorio repo) : IManejadorSolicitud<ListarMonedasConsulta, IReadOnlyList<MonedaRespuesta>>
{
    public async Task<IReadOnlyList<MonedaRespuesta>> Ejecutar(
        ListarMonedasConsulta solicitud, CancellationToken cancellationToken)
    {
        return (await repo.ListarAsync(solicitud.Contexto.OrganizacionId, cancellationToken))
            .Select(CrearMonedaManejador.Mapa)
            .ToList();
    }
}
