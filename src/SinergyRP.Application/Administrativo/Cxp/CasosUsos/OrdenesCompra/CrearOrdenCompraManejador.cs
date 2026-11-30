using SinergyRP.Application.Administrativo.Cxp.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;
using SinergyRP.Domain.Entidades.Administrativo.Cxp;
using SinergyRP.Domain.Enumeraciones.Administrativo;

namespace SinergyRP.Application.Administrativo.Cxp.CasosUsos.OrdenesCompra;

public sealed record CrearPartidaOrdenSolicitud(
    int NumeroLinea, string Descripcion, decimal CantidadOrdenada, decimal PrecioUnitario, string UnidadMedida, string? ClaveProducto);

public sealed record CrearOrdenCompraSolicitud(
    int ProveedorId, string Folio, TipoCompra TipoCompra, DateOnly FechaOrden, string Moneda,
    decimal TipoCambio, string? Observaciones, IReadOnlyList<CrearPartidaOrdenSolicitud> Partidas);

public sealed record CrearOrdenCompraComando(ContextoOperacion Contexto, CrearOrdenCompraSolicitud Solicitud)
    : ISolicitud<ResultadoOperacion<OrdenCompraRespuesta>>;

public sealed class CrearOrdenCompraManejador(
    IOrdenCompraRepositorio ordenes,
    IProveedorRepositorio proveedores,
    IUnitOfWork unitOfWork) : IManejadorSolicitud<CrearOrdenCompraComando, ResultadoOperacion<OrdenCompraRespuesta>>
{
    public async Task<ResultadoOperacion<OrdenCompraRespuesta>> Ejecutar(CrearOrdenCompraComando solicitud, CancellationToken cancellationToken)
    {
        var ctx = solicitud.Contexto;
        var datos = solicitud.Solicitud;
        var folio = datos.Folio.Trim();
        if (await proveedores.ObtenerPorIdAsync(datos.ProveedorId, ctx.OrganizacionId, cancellationToken) is null)
            return ResultadoOperacion<OrdenCompraRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Proveedor no encontrado.");
        if (await ordenes.ExistePorFolioAsync(ctx.OrganizacionId, folio, cancellationToken))
            return ResultadoOperacion<OrdenCompraRespuesta>.Falla(ErrorOperacion.Duplicado, "Ya existe una orden con ese folio.");

        try
        {
            var orden = new OrdenCompra(ctx.OrganizacionId, datos.ProveedorId, folio, datos.TipoCompra, datos.FechaOrden, datos.Moneda, datos.TipoCambio, ctx.UsuarioId);
            foreach (var partida in datos.Partidas)
                orden.AgregarPartida(partida.NumeroLinea, partida.Descripcion, partida.CantidadOrdenada, partida.PrecioUnitario, partida.UnidadMedida, partida.ClaveProducto);
            ordenes.Agregar(orden);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return ResultadoOperacion<OrdenCompraRespuesta>.Ok(Mapa(orden));
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            return ResultadoOperacion<OrdenCompraRespuesta>.Falla(ErrorOperacion.Validacion, ex.Message);
        }
    }

    internal static OrdenCompraRespuesta Mapa(OrdenCompra orden) => new(
        orden.Id, orden.ProveedorId, orden.Folio, orden.TipoCompra, orden.Estado, orden.FechaOrden, orden.Moneda, orden.TipoCambio, orden.MontoTotal,
        orden.Partidas.Select(p => new PartidaOrdenRespuesta(p.Id, p.NumeroLinea, p.ClaveProducto, p.Descripcion, p.CantidadOrdenada, p.CantidadRecibida, p.PrecioUnitario, p.UnidadMedida)).ToList());
}
