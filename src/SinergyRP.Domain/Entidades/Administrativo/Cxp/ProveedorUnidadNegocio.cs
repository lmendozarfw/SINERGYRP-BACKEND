using SinergyRP.Domain.Entidades.Seguridad;
using SinergyRP.Domain.Excepciones;
using SinergyRP.Domain.Guardias;

namespace SinergyRP.Domain.Entidades.Administrativo.Cxp;

public class ProveedorUnidadNegocio : EntidadBase
{
    public int ProveedorId { get; private set; }
    public int UnidadNegocioId { get; private set; }
    public bool EsPrincipal { get; private set; }
    public DateOnly? FechaInicio { get; private set; }
    public DateOnly? FechaFin { get; private set; }

    public Proveedor Proveedor { get; private set; } = null!;
    public UnidadNegocio UnidadNegocio { get; private set; } = null!;

    public ProveedorUnidadNegocio(int proveedorId, int unidadNegocioId, bool esPrincipal = false, DateOnly? fechaInicio = null, DateOnly? fechaFin = null)
    {
        ProveedorId = GuardiaDominio.MayorACero(proveedorId, nameof(proveedorId));
        UnidadNegocioId = GuardiaDominio.MayorACero(unidadNegocioId, nameof(unidadNegocioId));
        Aplicar(esPrincipal, fechaInicio, fechaFin);
    }

    public void Actualizar(bool esPrincipal, DateOnly? fechaInicio, DateOnly? fechaFin) =>
        Aplicar(esPrincipal, fechaInicio, fechaFin);

    public void QuitarPrincipal() => EsPrincipal = false;

    private void Aplicar(bool esPrincipal, DateOnly? fechaInicio, DateOnly? fechaFin)
    {
        EsPrincipal = esPrincipal;
        FechaInicio = GuardiaDominio.NormalizarDateOnly(fechaInicio, nameof(fechaInicio));
        FechaFin = GuardiaDominio.NormalizarDateOnly(fechaFin, nameof(fechaFin));
        if (FechaInicio is not null && FechaFin is not null && FechaInicio > FechaFin)
            throw new ExcepcionDominio("La fecha de inicio no puede ser mayor a la fecha de fin.", TipoErrorDominio.Validacion, nameof(fechaInicio));
    }
}
