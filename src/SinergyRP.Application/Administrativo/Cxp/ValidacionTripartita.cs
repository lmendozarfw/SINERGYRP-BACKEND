using SinergyRP.Domain.Entidades.Administrativo.Cxp;
using SinergyRP.Domain.Enumeraciones.Administrativo;

namespace SinergyRP.Application.Administrativo.Cxp;

/// <summary>
/// Compara orden de compra, recepción y factura (validación 3-tripartita del BBP de CXP).
/// </summary>
public static class ValidacionTripartita
{
    /// <summary>Diferencia máxima admitida entre subtotal facturado e importe recibido.</summary>
    public const decimal ToleranciaImporte = 0.01m;

    /// <summary>Devuelve el motivo de rechazo, o null si la factura puede registrarse como validada.</summary>
    public static string? Evaluar(OrdenCompra orden, RecepcionCompra? recepcion, int proveedorId, decimal subtotal)
    {
        if (orden.Estado == EstadoOrdenCompra.Cancelada)
            return "La orden de compra está cancelada.";
        if (orden.ProveedorId != proveedorId)
            return "El proveedor de la factura no coincide con el de la orden de compra.";

        var exigeRecepcion = orden.TipoCompra is TipoCompra.MaterialDirecto or TipoCompra.MaterialIndirecto or TipoCompra.Importacion;
        if (exigeRecepcion && recepcion is null)
            return "La factura de materiales o importación requiere una recepción.";
        if (recepcion is not null && recepcion.OrdenCompraId != orden.Id)
            return "La recepción no pertenece a la orden de compra.";
        if (recepcion is null)
            return null;

        var importeRecibido = recepcion.Partidas.Sum(p => p.CantidadRecibida * p.OrdenCompraPartida.PrecioUnitario);
        if (subtotal - importeRecibido > ToleranciaImporte)
            return "El subtotal de la factura supera el importe de la recepción.";

        return null;
    }
}
