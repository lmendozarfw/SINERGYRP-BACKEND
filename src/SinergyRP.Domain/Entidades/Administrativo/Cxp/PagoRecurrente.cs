using SinergyRP.Domain.Entidades.Seguridad;
using SinergyRP.Domain.Guardias;

namespace SinergyRP.Domain.Entidades.Administrativo.Cxp;

public class PagoRecurrente : EntidadBase, IEliminacionLogica, ICreacionActualizacion, ICreacionActualizacionPor
{
    public int OrganizacionId { get; private set; }
    public int? ProveedorId { get; private set; }
    public string Concepto { get; private set; } = string.Empty;
    public decimal MontoEstimado { get; private set; }
    public int DiaProgramado { get; private set; }
    public bool Activo { get; private set; }
    public DateTime? FechaEliminacion { get; private set; }
    public DateTime FechaCreacion { get; private set; }
    public DateTime? FechaActualizacion { get; private set; }
    public int? CreadoPorId { get; private set; }
    public int? ActualizadoPorId { get; private set; }

    public Organizacion Organizacion { get; private set; } = null!;
    public Proveedor? Proveedor { get; private set; }

    public PagoRecurrente(
        int organizacionId,
        string concepto,
        decimal montoEstimado,
        int diaProgramado,
        int? proveedorId,
        int? creadoPorId)
    {
        OrganizacionId = GuardiaDominio.MayorACero(organizacionId, nameof(organizacionId));
        Concepto = GuardiaDominio.NoEsNullOVacio(concepto, nameof(concepto));
        if (montoEstimado < 0)
            throw new ArgumentException("El monto estimado no puede ser negativo.", nameof(montoEstimado));
        MontoEstimado = montoEstimado;
        if (diaProgramado is not (15 or 30))
            throw new ArgumentException("El día programado debe ser 15 o 30.", nameof(diaProgramado));
        DiaProgramado = diaProgramado;
        ProveedorId = proveedorId is null or <= 0 ? null : proveedorId;
        CreadoPorId = GuardiaDominio.IdNumerico(creadoPorId, nameof(creadoPorId));
        Activo = true;
        FechaCreacion = DateTime.UtcNow;
    }
}