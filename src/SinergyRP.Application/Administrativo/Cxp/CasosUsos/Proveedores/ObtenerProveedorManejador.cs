using SinergyRP.Application.Administrativo.Cxp.Repositorios;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Cxp.CasosUsos.Proveedores;

public sealed record ObtenerProveedorConsulta(ContextoOperacion Contexto, int Id) : ISolicitud<Resultado<ProveedorDetalleRespuesta>>;

public sealed class ObtenerProveedorManejador(IProveedorRepositorio repositorio)
    : IManejadorSolicitud<ObtenerProveedorConsulta, Resultado<ProveedorDetalleRespuesta>>
{
    public async Task<Resultado<ProveedorDetalleRespuesta>> Ejecutar(ObtenerProveedorConsulta solicitud, CancellationToken cancellationToken)
    {
        var proveedor = await repositorio.ObtenerDetalleAsync(solicitud.Id, solicitud.Contexto.OrganizacionId, cancellationToken);
        return proveedor is null
            ? Resultado<ProveedorDetalleRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Proveedor no encontrado.")
            : Resultado<ProveedorDetalleRespuesta>.Ok(ProveedorMapa.Detalle(proveedor));
    }
}
