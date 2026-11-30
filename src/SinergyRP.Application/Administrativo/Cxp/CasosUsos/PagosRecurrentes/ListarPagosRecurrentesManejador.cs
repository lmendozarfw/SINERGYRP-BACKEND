using SinergyRP.Application.Administrativo.Cxp.Repositorios;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Cxp.CasosUsos.PagosRecurrentes;

public sealed record ListarPagosRecurrentesConsulta(ContextoOperacion Contexto) : ISolicitud<IReadOnlyList<PagoRecurrenteRespuesta>>;

public sealed class ListarPagosRecurrentesManejador(IPagoRecurrenteRepositorio repositorio)
    : IManejadorSolicitud<ListarPagosRecurrentesConsulta, IReadOnlyList<PagoRecurrenteRespuesta>>
{
    public async Task<IReadOnlyList<PagoRecurrenteRespuesta>> Ejecutar(ListarPagosRecurrentesConsulta solicitud, CancellationToken cancellationToken) =>
        (await repositorio.ListarAsync(solicitud.Contexto.OrganizacionId, cancellationToken))
            .Select(CrearPagoRecurrenteManejador.Mapa)
            .ToList();
}
