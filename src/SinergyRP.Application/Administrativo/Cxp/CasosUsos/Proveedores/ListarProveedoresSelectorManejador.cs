using SinergyRP.Application.Administrativo.Cxp.Repositorios;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Cxp.CasosUsos.Proveedores;

public sealed record ListarProveedoresSelectorConsulta(ContextoOperacion Contexto) : ISolicitud<IReadOnlyList<ProveedorSelectorRespuesta>>;

public sealed class ListarProveedoresSelectorManejador(IProveedorRepositorio repositorio)
    : IManejadorSolicitud<ListarProveedoresSelectorConsulta, IReadOnlyList<ProveedorSelectorRespuesta>>
{
    public async Task<IReadOnlyList<ProveedorSelectorRespuesta>> Ejecutar(ListarProveedoresSelectorConsulta solicitud, CancellationToken cancellationToken) =>
        (await repositorio.ListarAsync(solicitud.Contexto.OrganizacionId, cancellationToken))
            .Select(ProveedorMapa.Selector)
            .ToList();
}
