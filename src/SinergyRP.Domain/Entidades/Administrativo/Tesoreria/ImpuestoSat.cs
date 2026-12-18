using SinergyRP.Domain.Excepciones;
using SinergyRP.Domain.Guardias;

namespace SinergyRP.Domain.Entidades.Administrativo.Tesoreria;

public sealed class ImpuestoSat : EntidadBase, IEliminacionLogica
{
    public string Codigo { get; private set; } = string.Empty;
    public string Nombre { get; private set; } = string.Empty;
    public bool AplicaRetencion { get; private set; }
    public bool AplicaTraslado { get; private set; }
    public bool Activo { get; private set; }
    public DateTime? FechaEliminacion { get; private set; }

    private ImpuestoSat() { }

    public ImpuestoSat(string codigo, string nombre, bool aplicaRetencion, bool aplicaTraslado)
    {
        Codigo = GuardiaDominio.NoEsNullOVacio(codigo, nameof(codigo));
        Nombre = GuardiaDominio.NoEsNullOVacio(nombre, nameof(nombre));
        AplicaRetencion = aplicaRetencion;
        AplicaTraslado = aplicaTraslado;
        Activo = true;
    }

    public void Desactivar()
    {
        if (!Activo)
            throw new ExcepcionDominio("El impuesto SAT ya está desactivado.", TipoErrorDominio.ReglaNegocio);

        Activo = false;
        FechaEliminacion = DateTime.UtcNow;
    }

    public void Activar()
    {
        if (Activo)
            throw new ExcepcionDominio("El impuesto SAT ya está activado.", TipoErrorDominio.ReglaNegocio);

        Activo = true;
        FechaEliminacion = null;
    }
}
