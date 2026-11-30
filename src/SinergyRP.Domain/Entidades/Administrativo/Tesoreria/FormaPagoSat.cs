using SinergyRP.Domain.Entidades;
using SinergyRP.Domain.Excepciones;
using SinergyRP.Domain.Guardias;

public class FormaPagoSat : EntidadBase, IEliminacionLogica
{
    public string Codigo {get; private set;}
    public string Descripcion {get; private set;}
    public bool Activo {get; private set;}
    public DateTime? FechaEliminacion {get; private set;}

   public FormaPagoSat(string codigo, string descripcion)
    {
        Codigo = GuardiaDominio.NoEsNullOVacio(codigo, nameof(codigo));
        Descripcion = GuardiaDominio.NoEsNullOVacio(descripcion, nameof(descripcion));
        Activo = true;
    }

    public void Desactivar(int actualizadoPorId)
    {
        if (!Activo)
        {
            throw new ExcepcionDominio("La forma de pago ya está desactivada.", TipoErrorDominio.ReglaNegocio);
        }
        Activo = false;
        FechaEliminacion = DateTime.UtcNow;
    }

    public void Activar(int actualizadoPorId)
    {
        if (Activo)
        {
            throw new ExcepcionDominio("La forma de pago ya está activada.", TipoErrorDominio.ReglaNegocio);
        }
        Activo = true;
        FechaEliminacion = null;
    }
}