using SinergyRP.Application.Administrativo.Cxc.Repositorios;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Cxc.CasosUsos.Documentos;

public sealed record ListarDocumentosCobroConsulta(ContextoOperacion Contexto, int? ClienteId, bool SoloConSaldo)
    : ISolicitud<IReadOnlyList<DocumentoCobroRespuesta>>;

public sealed class ListarDocumentosCobroManejador(IDocumentoCobroRepositorio repositorio)
    : IManejadorSolicitud<ListarDocumentosCobroConsulta, IReadOnlyList<DocumentoCobroRespuesta>>
{
    public async Task<IReadOnlyList<DocumentoCobroRespuesta>> Ejecutar(ListarDocumentosCobroConsulta solicitud, CancellationToken cancellationToken) =>
        (await repositorio.ListarAsync(solicitud.Contexto.OrganizacionId, solicitud.ClienteId, solicitud.SoloConSaldo, cancellationToken))
            .Select(RegistrarDocumentoCobroManejador.Mapa)
            .ToList();
}
