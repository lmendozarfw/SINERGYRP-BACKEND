using SinergyRP.Domain.Guardias;

namespace SinergyRP.Domain.Entidades.Administrativo.Cxp;

public class ProgramacionPagoDetalle : EntidadBase
{
    public int ProgramacionPagoId { get; private set; }
    public int FacturaProveedorId { get; private set; }
    public decimal MontoProgramado { get; private set; }
    public bool IncluirEnPago { get; private set; }

    public ProgramacionPago ProgramacionPago { get; private set; } = null!;
    public FacturaProveedor FacturaProveedor { get; private set; } = null!;

    public ProgramacionPagoDetalle(int programacionPagoId, int facturaProveedorId, decimal montoProgramado, bool incluirEnPago)
    {
        ProgramacionPagoId = GuardiaDominio.IdNumerico(programacionPagoId, nameof(programacionPagoId));
        FacturaProveedorId = GuardiaDominio.MayorACero(facturaProveedorId, nameof(facturaProveedorId));
        if (montoProgramado <= 0)
            throw new ArgumentException("El monto programado debe ser mayor a cero.", nameof(montoProgramado));
        MontoProgramado = montoProgramado;
        IncluirEnPago = incluirEnPago;
    }
}