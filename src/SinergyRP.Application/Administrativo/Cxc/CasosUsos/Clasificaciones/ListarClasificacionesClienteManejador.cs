using SinergyRP.Application.Administrativo.Cxc.Repositorios;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Cxc.CasosUsos.Clasificaciones;

public sealed record ListarClasificacionesClienteConsulta(ContextoOperacion Contexto)
    : ISolicitud<IReadOnlyList<ClasificacionClienteRespuesta>>;

public sealed class ListarClasificacionesClienteManejador(IClasificacionClienteRepositorio repositorio)
    : IManejadorSolicitud<ListarClasificacionesClienteConsulta, IReadOnlyList<ClasificacionClienteRespuesta>>
{
    public async Task<IReadOnlyList<ClasificacionClienteRespuesta>> Ejecutar(ListarClasificacionesClienteConsulta solicitud, CancellationToken cancellationToken) =>
        (await repositorio.ListarAsync(solicitud.Contexto.OrganizacionId, cancellationToken))
            .Select(ClasificacionClienteMapa.Desde)
            .ToList();
}
