using SinergyRP.Domain.Entidades.Seguridad;
using SinergyRP.Domain.Guardias;

namespace SinergyRP.Domain.Entidades.Administrativo.Cxp;

public class Proveedor : EntidadBase, IEliminacionLogica, ICreacionActualizacion, ICreacionActualizacionPor
{
    public int OrganizacionId { get; private set; }
    public string Codigo { get; private set; } = string.Empty;
    public string Rfc { get; private set; } = string.Empty;
    public string RazonSocial { get; private set; } = string.Empty;
    public string? NombreComercial { get; private set; }
    public bool RequiereContrarrecibo { get; private set; }
    public string? Clabe { get; private set; }
    public string? Banco { get; private set; }
    public string Moneda { get; private set; } = "MXN";
    public bool Activo { get; private set; }
    public DateTime? FechaEliminacion { get; private set; }
    public DateTime FechaCreacion { get; private set; }
    public DateTime? FechaActualizacion { get; private set; }
    public int? CreadoPorId { get; private set; }
    public int? ActualizadoPorId { get; private set; }

    public Organizacion Organizacion { get; private set; } = null!;

    public Proveedor(
        int organizacionId,
        string codigo,
        string rfc,
        string razonSocial,
        bool requiereContrarrecibo,
        string moneda,
        int? creadoPorId)
    {
        OrganizacionId = GuardiaDominio.MayorACero(organizacionId, nameof(organizacionId));
        Codigo = GuardiaDominio.NoEsNullOVacio(codigo, nameof(codigo));
        Rfc = GuardiaDominio.NoEsNullOVacio(rfc, nameof(rfc));
        RazonSocial = GuardiaDominio.NoEsNullOVacio(razonSocial, nameof(razonSocial));
        RequiereContrarrecibo = requiereContrarrecibo;
        Moneda = GuardiaDominio.NoEsNullOVacio(moneda, nameof(moneda));
        CreadoPorId = GuardiaDominio.IdNumerico(creadoPorId, nameof(creadoPorId));
        Activo = true;
        FechaCreacion = DateTime.UtcNow;
    }

    /// <summary>Activa o desactiva el contrarrecibo que restringe la liberación del pago.</summary>
    public void DefinirNombreComercial(string? nombreComercial, int actualizadoPorId)
    {
        NombreComercial = GuardiaDominio.NormalizarString(nombreComercial, nameof(nombreComercial));
        Tocar(actualizadoPorId);
    }

    public void DefinirContrarrecibo(bool requiereContrarrecibo, int actualizadoPorId)
    {
        RequiereContrarrecibo = requiereContrarrecibo;
        Tocar(actualizadoPorId);
    }

    public void DefinirCuentaBancaria(string? clabe, string? banco, int actualizadoPorId)
    {
        Clabe = GuardiaDominio.NormalizarString(clabe, nameof(clabe));
        Banco = GuardiaDominio.NormalizarString(banco, nameof(banco));
        Tocar(actualizadoPorId);
    }

    private void Tocar(int actualizadoPorId)
    {
        ActualizadoPorId = GuardiaDominio.MayorACero(actualizadoPorId, nameof(actualizadoPorId));
        FechaActualizacion = DateTime.UtcNow;
    }
}