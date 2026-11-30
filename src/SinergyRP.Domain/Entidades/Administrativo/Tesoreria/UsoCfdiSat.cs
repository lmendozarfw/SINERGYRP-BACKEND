using SinergyRP.Domain.Guardias;

namespace SinergyRP.Domain.Entidades.Administrativo.Tesoreria;

public sealed class UsoCfdiSat : EntidadBase, IEliminacionLogica
{
    public string Codigo { get; private set; } = string.Empty;
    public string Descripcion { get; private set; } = string.Empty;
    public bool? AplicaPersonaFisica { get; private set; }
    public bool? AplicaPersonaMoral { get; private set; }
    public bool Activo { get; private set; }
    public DateTime? FechaEliminacion { get; private set; }

    public UsoCfdiSat(string codigo, string descripcion, bool? aplicaPersonaFisica, bool? aplicaPersonaMoral)
    {
        Codigo = GuardiaDominio.NoEsNullOVacio(codigo, nameof(codigo));
        Descripcion = GuardiaDominio.NoEsNullOVacio(descripcion, nameof(descripcion));
        AplicaPersonaFisica = aplicaPersonaFisica;
        AplicaPersonaMoral = aplicaPersonaMoral;
        Activo = true;
    }

    public void Desactivar()
    {
        if (!Activo)
        {
            throw new InvalidOperationException("El uso de CFDI ya está desactivado.");
        }
        Activo = false;
        FechaEliminacion = DateTime.UtcNow;
    }

    public void Activar()
    {
        if (Activo)
        {
            throw new InvalidOperationException("El uso de CFDI ya está activado.");
        }
        Activo = true;
        FechaEliminacion = null;
    }
}
