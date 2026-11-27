using System.Collections.ObjectModel;
using SinergyRP.Domain.Entidades.Seguridad;
using SinergyRP.Domain.Guardias;

namespace SinergyRP.Domain.Entidades.Administrativo.Cxp;

public class PagoProveedor : EntidadBase, ICreacionActualizacion, ICreacionActualizacionPor
{
    public int OrganizacionId { get; private set; }
    public int ProveedorId { get; private set; }
    public int? ProgramacionPagoId { get; private set; }
    public string Folio { get; private set; } = string.Empty;
    public DateOnly FechaPago { get; private set; }
    public decimal Monto { get; private set; }
    public string? ReferenciaBancaria { get; private set; }
    public DateTime FechaCreacion { get; private set; }
    public DateTime? FechaActualizacion { get; private set; }
    public int? CreadoPorId { get; private set; }
    public int? ActualizadoPorId { get; private set; }

    public Organizacion Organizacion { get; private set; } = null!;
    public Proveedor Proveedor { get; private set; } = null!;
    public ProgramacionPago? ProgramacionPago { get; private set; }

    private readonly Collection<AplicacionPagoProveedor> _aplicaciones = new();
    public IReadOnlyCollection<AplicacionPagoProveedor> Aplicaciones => _aplicaciones;

    public PagoProveedor(
        int organizacionId,
        int proveedorId,
        string folio,
        DateOnly fechaPago,
        decimal monto,
        int? programacionPagoId,
        int? creadoPorId)
    {
        OrganizacionId = GuardiaDominio.MayorACero(organizacionId, nameof(organizacionId));
        ProveedorId = GuardiaDominio.MayorACero(proveedorId, nameof(proveedorId));
        Folio = GuardiaDominio.NoEsNullOVacio(folio, nameof(folio));
        FechaPago = GuardiaDominio.NormalizarDateOnly(fechaPago, nameof(fechaPago));
        if (monto <= 0)
            throw new ArgumentException("El monto del pago debe ser mayor a cero.", nameof(monto));
        Monto = monto;
        ProgramacionPagoId = programacionPagoId is null or <= 0 ? null : programacionPagoId;
        CreadoPorId = GuardiaDominio.IdNumerico(creadoPorId, nameof(creadoPorId));
        FechaCreacion = DateTime.UtcNow;
    }

    public void RegistrarReferencia(string? referenciaBancaria, int actualizadoPorId)
    {
        ReferenciaBancaria = GuardiaDominio.NormalizarString(referenciaBancaria, nameof(referenciaBancaria));
        ActualizadoPorId = GuardiaDominio.MayorACero(actualizadoPorId, nameof(actualizadoPorId));
        FechaActualizacion = DateTime.UtcNow;
    }

    public AplicacionPagoProveedor AgregarAplicacion(int facturaProveedorId, decimal montoAplicado)
    {
        if (_aplicaciones.Any(a => a.FacturaProveedorId == facturaProveedorId))
            throw new InvalidOperationException("La factura ya tiene una aplicación en este pago.");
        var aplicacion = new AplicacionPagoProveedor(Id, facturaProveedorId, montoAplicado);
        _aplicaciones.Add(aplicacion);
        return aplicacion;
    }
}