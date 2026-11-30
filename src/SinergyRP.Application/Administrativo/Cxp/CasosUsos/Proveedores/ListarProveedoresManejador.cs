using SinergyRP.Application.Administrativo.Cxp.Repositorios;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Cxp.CasosUsos.Proveedores;

public sealed record ListarProveedoresConsulta(ContextoOperacion Contexto) : ISolicitud<IReadOnlyList<ProveedorRespuesta>>;

public sealed class ListarProveedoresManejador(IProveedorRepositorio repositorio)
    : IManejadorSolicitud<ListarProveedoresConsulta, IReadOnlyList<ProveedorRespuesta>>
{
    public async Task<IReadOnlyList<ProveedorRespuesta>> Ejecutar(ListarProveedoresConsulta solicitud, CancellationToken cancellationToken) =>
        (await repositorio.ListarAsync(solicitud.Contexto.OrganizacionId, cancellationToken))
            .Select(CrearProveedorManejador.Mapa)
            .ToList();
}
