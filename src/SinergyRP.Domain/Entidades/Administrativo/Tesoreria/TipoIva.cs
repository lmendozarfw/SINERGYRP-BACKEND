using SinergyRP.Domain.Entidades;
using SinergyRP.Domain.Excepciones;
using SinergyRP.Domain.Guardias;

public class TipoIva : EntidadBase, IEliminacionLogica
{
    public string Codigo {get; private set;}
    public string Nombre {get; private set;}
    public decimal Tasa {get; private set;}
    public bool Activo {get; private set;}
    public DateTime? FechaEliminacion {get; private set;}

    public TipoIva(string codigo, string nombre, decimal tasa)
    {
        Codigo = GuardiaDominio.NoEsNullOVacio(codigo, nameof(codigo));
        Nombre = GuardiaDominio.NoEsNullOVacio(nombre, nameof(nombre));
        Tasa = GuardiaDominio.MayorACero(tasa, nameof(tasa));
        Activo = true;
    }

    public void Desactivar(int actualizadoPorId)
    {
        if (!Activo)
        {
            throw new ExcepcionDominio("El tipo de IVA  ya está desactivado.", TipoErrorDominio.ReglaNegocio);
        }
        Activo = false;
        FechaEliminacion = DateTime.UtcNow;
    }

    public void Activar(int actualizadoPorId)
    {
        if (Activo)
        {
            throw new ExcepcionDominio("El tipo de IVA ya está activado.", TipoErrorDominio.ReglaNegocio);
        }
        Activo = true;
        FechaEliminacion = null;
    }

    public void Actualizar(string codigo, string nombre, decimal tasa)
    {
        Codigo = GuardiaDominio.NoEsNullOVacio(codigo, nameof(codigo));
        Nombre = GuardiaDominio.NoEsNullOVacio(nombre, nameof(nombre));
        Tasa = GuardiaDominio.MayorACero(tasa, nameof(tasa));
    }
}