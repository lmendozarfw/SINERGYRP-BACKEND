using SinergyRP.Domain.Entidades;
using SinergyRP.Domain.Entidades.Seguridad;
using SinergyRP.Domain.Excepciones;
using SinergyRP.Domain.Guardias;

public class SerieFolio : EntidadBase, IEliminacionLogica
{
    public int IdUnidadNegocio {get; private set;}
    public string TipoDocumento {get; private set;} // Crear Enum
    public string Serie {get; private set;}
    public int SiguienteFolio {get; private set;}
    public bool Activo {get; private set;}
    public DateTime? FechaEliminacion {get; private set;}

    public UnidadNegocio UnidadNegocio {get; private set;} = null!;

    public SerieFolio(int idUnidadNegocio, string tipoDocumento, string serie, int siguienteFolio)
    {
        IdUnidadNegocio = GuardiaDominio.IdNumerico(idUnidadNegocio, nameof(idUnidadNegocio));
        TipoDocumento = GuardiaDominio.NoEsNullOVacio(tipoDocumento, nameof(tipoDocumento));
        Serie = GuardiaDominio.NoEsNullOVacio(serie, nameof(serie));
        SiguienteFolio = GuardiaDominio.MayorACero(siguienteFolio, nameof(siguienteFolio));
        Activo = true;
    }

    public void Desactivar()
    {
        if (!Activo)
        {
            throw new ExcepcionDominio("La serie ya está desactivada.", TipoErrorDominio.ReglaNegocio);
        }
        Activo = false;
        FechaEliminacion = DateTime.UtcNow;
    }

    public void Activar()
    {
        if (Activo)
        {
            throw new ExcepcionDominio("La serie ya está activada.", TipoErrorDominio.ReglaNegocio);
        }
        Activo = true;
        FechaEliminacion = null;
    }

    public void Actualizar(int idUnidadNegocio, string tipoDocumento, string serie)
    {
        IdUnidadNegocio = GuardiaDominio.IdNumerico(idUnidadNegocio, nameof(idUnidadNegocio));
        TipoDocumento = GuardiaDominio.NoEsNullOVacio(tipoDocumento, nameof(tipoDocumento));
        Serie = GuardiaDominio.NoEsNullOVacio(serie, nameof(serie));
    }
}