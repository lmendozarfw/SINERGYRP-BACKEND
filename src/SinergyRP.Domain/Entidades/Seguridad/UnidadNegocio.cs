using SinergyRP.Domain.Entidades;
using SinergyRP.Domain.Excepciones;
using SinergyRP.Domain.Guardias;

namespace SinergyRP.Domain.Entidades.Seguridad;

public class UnidadNegocio : EntidadBase, IEliminacionLogica,  ICreacionActualizacion, ICreacionActualizacionPor
{
    public int IdOrganizacion {get; private set;}
    public string Codigo {get; private set;} = string.Empty;
    public string Nombre {get; private set;} = string.Empty;
    public bool Activo {get; private set;}
    public DateTime? FechaEliminacion {get; private set;}
    public DateTime FechaCreacion { get; private set; }
    public DateTime? FechaActualizacion { get; private set; }
    public int? CreadoPorId { get; private set; }
    public int? ActualizadoPorId { get; private set; }

    public UnidadNegocio(int idOrganizacion, string codigo, string nombre, int? creadoPorId)
    {
        IdOrganizacion = GuardiaDominio.IdNumerico(idOrganizacion, nameof(idOrganizacion));
        Codigo = GuardiaDominio.NoEsNullOVacio(codigo, nameof(codigo));
        Nombre = GuardiaDominio.NoEsNullOVacio(nombre, nameof(nombre));
        FechaCreacion = DateTime.UtcNow;
        if (creadoPorId != null)
        {
            CreadoPorId = GuardiaDominio.IdNumerico(creadoPorId, nameof(creadoPorId));
        }
        Activo = true;
    }

    public void Actualizar(string codigo, string nombre, int actualizadoPorId)
    {
        Codigo = GuardiaDominio.NoEsNullOVacio(codigo, nameof(codigo));
        Nombre = GuardiaDominio.NoEsNullOVacio(nombre, nameof(nombre));
        Tocar(actualizadoPorId);
    }

    public void Desactivar(int actualizadoPorId)
    {
        if (!Activo)
        {
            throw new ExcepcionDominio("La unidad de negocio ya está desactivada.", TipoErrorDominio.ReglaNegocio);
        }
        Activo = false;
        FechaEliminacion = DateTime.UtcNow;
        Tocar(actualizadoPorId);
    }

    public void Activar(int actualizadoPorId)
    {
        if (Activo)
        {
            throw new ExcepcionDominio("La unidad de negocio ya está activada.", TipoErrorDominio.ReglaNegocio);
        }
        Activo = true;
        FechaEliminacion = null;
        Tocar(actualizadoPorId);
    }

    private void Tocar(int actualizadoPorId)
    {
        ActualizadoPorId = GuardiaDominio.MayorACero(actualizadoPorId, nameof(actualizadoPorId));
        FechaActualizacion = DateTime.UtcNow;
    }
}