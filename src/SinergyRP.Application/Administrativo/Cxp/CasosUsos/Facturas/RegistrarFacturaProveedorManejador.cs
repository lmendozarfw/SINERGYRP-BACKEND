using SinergyRP.Application.Administrativo.Cxp.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;
using SinergyRP.Domain.Entidades.Administrativo.Cxp;

namespace SinergyRP.Application.Administrativo.Cxp.CasosUsos.Facturas;

public sealed record RegistrarFacturaProveedorSolicitud(
    int ProveedorId, int OrdenCompraId, int? RecepcionCompraId, string Uuid, string? Serie, string Folio,
    DateOnly FechaFactura, DateOnly? FechaVencimiento, DateOnly? FechaTentativaPago,
    decimal Subtotal, decimal Iva, decimal Total, string Moneda, decimal TipoCambio,
    string? RutaArchivoPdf, string? RutaArchivoXml, string? FolioValeRecepcionParcial);

public sealed record RegistrarFacturaProveedorComando(ContextoOperacion Contexto, RegistrarFacturaProveedorSolicitud Solicitud)
    : ISolicitud<ResultadoOperacion<FacturaProveedorRespuesta>>;

public sealed class RegistrarFacturaProveedorManejador(
    IFacturaProveedorRepositorio facturas,
    IOrdenCompraRepositorio ordenes,
    IRecepcionCompraRepositorio recepciones,
    IUnitOfWork unitOfWork) : IManejadorSolicitud<RegistrarFacturaProveedorComando, ResultadoOperacion<FacturaProveedorRespuesta>>
{
    public async Task<ResultadoOperacion<FacturaProveedorRespuesta>> Ejecutar(RegistrarFacturaProveedorComando solicitud, CancellationToken cancellationToken)
    {
        var ctx = solicitud.Contexto;
        var datos = solicitud.Solicitud;
        var uuid = datos.Uuid.Trim();
        if (await facturas.ExistePorUuidAsync(ctx.OrganizacionId, uuid, cancellationToken))
            return ResultadoOperacion<FacturaProveedorRespuesta>.Falla(ErrorOperacion.Duplicado, "El UUID ya está registrado.");

        var orden = await ordenes.ObtenerPorIdAsync(datos.OrdenCompraId, ctx.OrganizacionId, cancellationToken);
        if (orden is null)
            return ResultadoOperacion<FacturaProveedorRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Orden de compra no encontrada.");

        RecepcionCompra? recepcion = null;
        if (datos.RecepcionCompraId is int recepcionId)
        {
            recepcion = await recepciones.ObtenerConPartidasAsync(recepcionId, cancellationToken);
            if (recepcion is null || recepcion.OrdenCompraId != orden.Id)
                return ResultadoOperacion<FacturaProveedorRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Recepción no encontrada para la orden.");
        }

        var motivo = ValidacionTripartita.Evaluar(orden, recepcion, datos.ProveedorId, datos.Subtotal);
        if (motivo is not null)
            return ResultadoOperacion<FacturaProveedorRespuesta>.Falla(ErrorOperacion.Validacion, motivo);

        try
        {
            var tentativa = datos.FechaTentativaPago ?? CalendarioCorrida.Proxima(datos.FechaFactura);
            var factura = new FacturaProveedor(
                ctx.OrganizacionId, datos.ProveedorId, uuid, datos.Folio.Trim(), datos.FechaFactura,
                datos.Subtotal, datos.Iva, datos.Total, datos.Moneda, datos.TipoCambio, orden.Id, recepcion?.Id, ctx.UsuarioId);
            factura.CompletarCaptura(datos.FechaVencimiento, tentativa, datos.RutaArchivoPdf, datos.RutaArchivoXml, datos.FolioValeRecepcionParcial);
            factura.MarcarValidada(ctx.UsuarioId);
            facturas.Agregar(factura);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return ResultadoOperacion<FacturaProveedorRespuesta>.Ok(Mapa(factura));
        }
        catch (ArgumentException ex)
        {
            return ResultadoOperacion<FacturaProveedorRespuesta>.Falla(ErrorOperacion.Validacion, ex.Message);
        }
    }

    internal static FacturaProveedorRespuesta Mapa(FacturaProveedor factura) =>
        new(factura.Id, factura.ProveedorId, factura.OrdenCompraId, factura.Uuid, factura.Folio, factura.FechaFactura,
            factura.FechaTentativaPago, factura.FechaRealPago, factura.Total, factura.SaldoPendiente, factura.Estado);
}
