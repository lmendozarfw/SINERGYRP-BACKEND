using SinergyRP.Domain.Entidades;
using SinergyRP.Domain.Excepciones;
using SinergyRP.Domain.Guardias;

public class RegimenFiscal : EntidadBase, IEliminacionLogica
{
    public string Codigo {get; private set;}
    public string Descripcion {get; private set;}
    public bool AplicaPersonaFisica {get; private set;}
    public bool AplicaPersonaMoral {get; private set;}
    public bool Activo {get; private set;}
    public DateTime? FechaEliminacion {get; private set;}

    public RegimenFiscal(string codigo, string descripcion, bool aplicaPersonaFisica, bool aplicaPersonaMoral)
    {
        Codigo = GuardiaDominio.NoEsNullOVacio(codigo, nameof(codigo));
        Descripcion = GuardiaDominio.NoEsNullOVacio(descripcion, nameof(descripcion));
        AplicaPersonaFisica = aplicaPersonaFisica;
        AplicaPersonaMoral = aplicaPersonaMoral;
        AplicaPersonaFisica = aplicaPersonaFisica;
        AplicaPersonaMoral = aplicaPersonaMoral;
        Activo = true;
    }

    public void Desactivar(int actualizadoPorId)
    {
        if (!Activo)
        {
            throw new ExcepcionDominio("El régimen fiscal ya está desactivado.", TipoErrorDominio.ReglaNegocio);
        }
        Activo = false;
        FechaEliminacion = DateTime.UtcNow;
    }

    public void Activar(int actualizadoPorId)
    {
        if (Activo)
        {
            throw new ExcepcionDominio("El régimen fiscal ya está activado.", TipoErrorDominio.ReglaNegocio);
        }
        Activo = true;
        FechaEliminacion = null;
    }
}