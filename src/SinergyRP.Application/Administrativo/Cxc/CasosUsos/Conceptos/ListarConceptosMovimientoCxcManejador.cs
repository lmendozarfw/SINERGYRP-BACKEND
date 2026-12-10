using SinergyRP.Application.Administrativo.Cxc.Repositorios;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Cxc.CasosUsos.Conceptos;

public sealed record ListarConceptosMovimientoCxcConsulta(ContextoOperacion Contexto)
    : ISolicitud<IReadOnlyList<ConceptoMovimientoCxcRespuesta>>;

public sealed class ListarConceptosMovimientoCxcManejador(IConceptoMovimientoCxcRepositorio repositorio)
    : IManejadorSolicitud<ListarConceptosMovimientoCxcConsulta, IReadOnlyList<ConceptoMovimientoCxcRespuesta>>
{
    public async Task<IReadOnlyList<ConceptoMovimientoCxcRespuesta>> Ejecutar(ListarConceptosMovimientoCxcConsulta solicitud, CancellationToken cancellationToken) =>
        (await repositorio.ListarAsync(solicitud.Contexto.OrganizacionId, cancellationToken))
            .Select(ConceptoMovimientoCxcMapa.Desde)
            .ToList();
}
