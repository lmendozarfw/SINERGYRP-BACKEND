using SinergyRP.Domain.Excepciones;
using SinergyRP.Domain.Guardias;

namespace SinergyRP.Domain.Entidades.Administrativo.Tesoreria;

public sealed class TipoFactorSat : EntidadBase, IEliminacionLogica
{
    public string Codigo { get; private set; } = string.Empty;
    public bool Activo { get; private set; }
    public DateTime? FechaEliminacion { get; private set; }

    private TipoFactorSat() { }

    public TipoFactorSat(string codigo)
    {
        Codigo = GuardiaDominio.NoEsNullOVacio(codigo, nameof(codigo));
        Activo = true;
    }

    public void Desactivar()
    {
        if (!Activo)
            throw new ExcepcionDominio("El tipo de factor SAT ya está desactivado.", TipoErrorDominio.ReglaNegocio);

        Activo = false;
        FechaEliminacion = DateTime.UtcNow;
    }

    public void Activar()
    {
        if (Activo)
            throw new ExcepcionDominio("El tipo de factor SAT ya está activado.", TipoErrorDominio.ReglaNegocio);

        Activo = true;
        FechaEliminacion = null;
    }
}
