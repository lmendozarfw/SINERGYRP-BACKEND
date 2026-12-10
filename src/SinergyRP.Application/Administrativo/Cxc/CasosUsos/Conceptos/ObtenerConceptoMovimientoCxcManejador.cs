using SinergyRP.Application.Administrativo.Cxc.Repositorios;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Cxc.CasosUsos.Conceptos;

public sealed record ObtenerConceptoMovimientoCxcConsulta(ContextoOperacion Contexto, int Id)
    : ISolicitud<Resultado<ConceptoMovimientoCxcRespuesta>>;

public sealed class ObtenerConceptoMovimientoCxcManejador(IConceptoMovimientoCxcRepositorio repositorio)
    : IManejadorSolicitud<ObtenerConceptoMovimientoCxcConsulta, Resultado<ConceptoMovimientoCxcRespuesta>>
{
    public async Task<Resultado<ConceptoMovimientoCxcRespuesta>> Ejecutar(ObtenerConceptoMovimientoCxcConsulta solicitud, CancellationToken cancellationToken)
    {
        var concepto = await repositorio.ObtenerPorIdAsync(solicitud.Id, solicitud.Contexto.OrganizacionId, cancellationToken);
        return concepto is null
            ? Resultado<ConceptoMovimientoCxcRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Concepto de movimiento no encontrado.")
            : Resultado<ConceptoMovimientoCxcRespuesta>.Ok(ConceptoMovimientoCxcMapa.Desde(concepto));
    }
}
