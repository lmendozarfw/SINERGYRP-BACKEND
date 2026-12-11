using SinergyRP.Application.Administrativo.Cxc.Repositorios;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Cxc.CasosUsos.Clasificaciones;

public sealed record ListarClasificacionesClienteSelectorConsulta(ContextoOperacion Contexto)
    : ISolicitud<IReadOnlyList<ClasificacionClienteSelectorRespuesta>>;

public sealed class ListarClasificacionesClienteSelectorManejador(IClasificacionClienteRepositorio repositorio)
    : IManejadorSolicitud<ListarClasificacionesClienteSelectorConsulta, IReadOnlyList<ClasificacionClienteSelectorRespuesta>>
{
    public async Task<IReadOnlyList<ClasificacionClienteSelectorRespuesta>> Ejecutar(ListarClasificacionesClienteSelectorConsulta solicitud, CancellationToken cancellationToken) =>
        (await repositorio.ListarActivasAsync(solicitud.Contexto.OrganizacionId, cancellationToken))
            .Select(ClasificacionClienteMapa.Selector)
            .ToList();
}
