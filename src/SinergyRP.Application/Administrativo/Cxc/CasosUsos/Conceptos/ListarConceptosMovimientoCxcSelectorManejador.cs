using SinergyRP.Application.Administrativo.Cxc.Repositorios;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Cxc.CasosUsos.Conceptos;

public sealed record ListarConceptosMovimientoCxcSelectorConsulta(ContextoOperacion Contexto)
    : ISolicitud<IReadOnlyList<ConceptoMovimientoCxcSelectorRespuesta>>;

public sealed class ListarConceptosMovimientoCxcSelectorManejador(IConceptoMovimientoCxcRepositorio repositorio)
    : IManejadorSolicitud<ListarConceptosMovimientoCxcSelectorConsulta, IReadOnlyList<ConceptoMovimientoCxcSelectorRespuesta>>
{
    public async Task<IReadOnlyList<ConceptoMovimientoCxcSelectorRespuesta>> Ejecutar(ListarConceptosMovimientoCxcSelectorConsulta solicitud, CancellationToken cancellationToken) =>
        (await repositorio.ListarActivosAsync(solicitud.Contexto.OrganizacionId, cancellationToken))
            .Select(ConceptoMovimientoCxcMapa.Selector)
            .ToList();
}
