using SinergyRP.Domain.Entidades.Seguridad;
using SinergyRP.Domain.Guardias;

namespace SinergyRP.Domain.Entidades.Administrativo.Cxc;

public class Cliente : EntidadBase, IEliminacionLogica, ICreacionActualizacion, ICreacionActualizacionPor
{
    public int OrganizacionId { get; private set; }
    public string Codigo { get; private set; } = string.Empty;
    public string Rfc { get; private set; } = string.Empty;
    public string RazonSocial { get; private set; } = string.Empty;
    public string? NombreComercial { get; private set; }
    public bool Activo { get; private set; }
    public DateTime? FechaEliminacion { get; private set; }
    public DateTime FechaCreacion { get; private set; }
    public DateTime? FechaActualizacion { get; private set; }
    public int? CreadoPorId { get; private set; }
    public int? ActualizadoPorId { get; private set; }

    public Organizacion Organizacion { get; private set; } = null!;

    public Cliente(int organizacionId, string codigo, string rfc, string razonSocial, int? creadoPorId)
    {
        OrganizacionId = GuardiaDominio.MayorACero(organizacionId, nameof(organizacionId));
        Codigo = GuardiaDominio.NoEsNullOVacio(codigo, nameof(codigo));
        Rfc = GuardiaDominio.NoEsNullOVacio(rfc, nameof(rfc));
        RazonSocial = GuardiaDominio.NoEsNullOVacio(razonSocial, nameof(razonSocial));
        CreadoPorId = GuardiaDominio.IdNumerico(creadoPorId, nameof(creadoPorId));
        Activo = true;
        FechaCreacion = DateTime.UtcNow;
    }

    public void DefinirNombreComercial(string? nombreComercial, int actualizadoPorId)
    {
        NombreComercial = GuardiaDominio.NormalizarString(nombreComercial, nameof(nombreComercial));
        ActualizadoPorId = GuardiaDominio.MayorACero(actualizadoPorId, nameof(actualizadoPorId));
        FechaActualizacion = DateTime.UtcNow;
    }
}