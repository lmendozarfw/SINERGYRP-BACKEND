using SinergyRP.Domain.Excepciones;
using SinergyRP.Domain.Guardias;

namespace SinergyRP.Domain.Entidades.Administrativo.Tesoreria;

public sealed class ProductoServicioSat : EntidadBase, IEliminacionLogica
{
    public string Codigo { get; private set; } = string.Empty;
    public string Descripcion { get; private set; } = string.Empty;
    public DateOnly? FechaInicioVigencia { get; private set; }
    public DateOnly? FechaFinVigencia { get; private set; }
    public bool Activo { get; private set; }
    public DateTime? FechaEliminacion { get; private set; }

    public ProductoServicioSat(string codigo, string descripcion, DateOnly? fechaInicioVigencia, DateOnly? fechaFinVigencia)
    {
        Codigo = GuardiaDominio.NoEsNullOVacio(codigo, nameof(codigo));
        Descripcion = GuardiaDominio.NoEsNullOVacio(descripcion, nameof(descripcion));
        FechaInicioVigencia = GuardiaDominio.NormalizarDateOnly(fechaInicioVigencia, nameof(fechaInicioVigencia));
        FechaFinVigencia = GuardiaDominio.NormalizarDateOnly(fechaFinVigencia, nameof(fechaFinVigencia));
        Activo = true;
    }

    public void Desactivar()
    {
        if (!Activo)
        {
            throw new ExcepcionDominio("El producto o servicio ya está desactivado.", TipoErrorDominio.ReglaNegocio);
        }
        Activo = false;
        FechaEliminacion = DateTime.UtcNow;
    }

    public void Activar()
    {
        if (Activo)
        {
            throw new ExcepcionDominio("El producto o servicio ya está activado.", TipoErrorDominio.ReglaNegocio);
        }
        Activo = true;
        FechaEliminacion = null;
    }
}
