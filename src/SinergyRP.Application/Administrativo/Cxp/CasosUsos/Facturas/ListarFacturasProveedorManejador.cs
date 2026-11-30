using SinergyRP.Application.Administrativo.Cxp.Repositorios;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Cxp.CasosUsos.Facturas;

public sealed record ListarFacturasProveedorConsulta(ContextoOperacion Contexto, int? ProveedorId, bool SoloConSaldo)
    : ISolicitud<IReadOnlyList<FacturaProveedorRespuesta>>;

public sealed class ListarFacturasProveedorManejador(IFacturaProveedorRepositorio repositorio)
    : IManejadorSolicitud<ListarFacturasProveedorConsulta, IReadOnlyList<FacturaProveedorRespuesta>>
{
    public async Task<IReadOnlyList<FacturaProveedorRespuesta>> Ejecutar(ListarFacturasProveedorConsulta solicitud, CancellationToken cancellationToken) =>
        (await repositorio.ListarAsync(solicitud.Contexto.OrganizacionId, solicitud.ProveedorId, solicitud.SoloConSaldo, cancellationToken))
            .Select(RegistrarFacturaProveedorManejador.Mapa)
            .ToList();
}
