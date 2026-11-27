using SinergyRP.Domain.Guardias;

namespace SinergyRP.Domain.Entidades.Administrativo.Cxp;

public class AplicacionPagoProveedor : EntidadBase
{
    public int PagoProveedorId { get; private set; }
    public int FacturaProveedorId { get; private set; }
    public decimal MontoAplicado { get; private set; }

    public PagoProveedor PagoProveedor { get; private set; } = null!;
    public FacturaProveedor FacturaProveedor { get; private set; } = null!;

    public AplicacionPagoProveedor(int pagoProveedorId, int facturaProveedorId, decimal montoAplicado)
    {
        PagoProveedorId = GuardiaDominio.IdNumerico(pagoProveedorId, nameof(pagoProveedorId));
        FacturaProveedorId = GuardiaDominio.MayorACero(facturaProveedorId, nameof(facturaProveedorId));
        if (montoAplicado <= 0)
            throw new ArgumentException("El monto aplicado debe ser mayor a cero.", nameof(montoAplicado));
        MontoAplicado = montoAplicado;
    }
}