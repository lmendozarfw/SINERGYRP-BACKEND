using SinergyRP.Application.Administrativo.Cxp.Repositorios;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Cxp.CasosUsos.OrdenesCompra;

public sealed record ObtenerOrdenCompraConsulta(ContextoOperacion Contexto, int OrdenCompraId) : ISolicitud<Resultado<OrdenCompraRespuesta>>;

public sealed class ObtenerOrdenCompraManejador(IOrdenCompraRepositorio repositorio)
    : IManejadorSolicitud<ObtenerOrdenCompraConsulta, Resultado<OrdenCompraRespuesta>>
{
    public async Task<Resultado<OrdenCompraRespuesta>> Ejecutar(ObtenerOrdenCompraConsulta solicitud, CancellationToken cancellationToken)
    {
        var orden = await repositorio.ObtenerPorIdAsync(solicitud.OrdenCompraId, solicitud.Contexto.OrganizacionId, cancellationToken);
        return orden is null
            ? Resultado<OrdenCompraRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Orden de compra no encontrada.")
            : Resultado<OrdenCompraRespuesta>.Ok(CrearOrdenCompraManejador.Mapa(orden));
    }
}
