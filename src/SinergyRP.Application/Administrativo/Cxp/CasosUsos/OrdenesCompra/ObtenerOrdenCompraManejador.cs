using SinergyRP.Application.Administrativo.Cxp.Repositorios;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Cxp.CasosUsos.OrdenesCompra;

public sealed record ObtenerOrdenCompraConsulta(ContextoOperacion Contexto, int OrdenCompraId) : ISolicitud<ResultadoOperacion<OrdenCompraRespuesta>>;

public sealed class ObtenerOrdenCompraManejador(IOrdenCompraRepositorio repositorio)
    : IManejadorSolicitud<ObtenerOrdenCompraConsulta, ResultadoOperacion<OrdenCompraRespuesta>>
{
    public async Task<ResultadoOperacion<OrdenCompraRespuesta>> Ejecutar(ObtenerOrdenCompraConsulta solicitud, CancellationToken cancellationToken)
    {
        var orden = await repositorio.ObtenerPorIdAsync(solicitud.OrdenCompraId, solicitud.Contexto.OrganizacionId, cancellationToken);
        return orden is null
            ? ResultadoOperacion<OrdenCompraRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Orden de compra no encontrada.")
            : ResultadoOperacion<OrdenCompraRespuesta>.Ok(CrearOrdenCompraManejador.Mapa(orden));
    }
}
