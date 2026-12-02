using SinergyRP.Domain.Guardias;

namespace SinergyRP.Domain.Entidades.Administrativo.Cxp;

public class ContactoProveedor : EntidadBase
{
    public int ProveedorId { get; private set; }
    public string Nombre { get; private set; } = string.Empty;
    public string? Puesto { get; private set; }
    public string? TipoContacto { get; private set; }
    public string? Telefono { get; private set; }
    public string? Email { get; private set; }
    public bool EsPrincipal { get; private set; }
    public bool Activo { get; private set; }

    public Proveedor Proveedor { get; private set; } = null!;

    public ContactoProveedor(int proveedorId, string nombre, string? puesto = null, string? tipoContacto = null, string? telefono = null, string? email = null, bool esPrincipal = false)
    {
        ProveedorId = GuardiaDominio.MayorACero(proveedorId, nameof(proveedorId));
        Nombre = GuardiaDominio.NoEsNullOVacio(nombre, nameof(nombre));
        Puesto = GuardiaDominio.NormalizarString(puesto, nameof(puesto));
        TipoContacto = GuardiaDominio.NormalizarString(tipoContacto, nameof(tipoContacto));
        Telefono = GuardiaDominio.NormalizarString(telefono, nameof(telefono));
        Email = GuardiaDominio.NormalizarString(email, nameof(email));
        EsPrincipal = esPrincipal;
        Activo = true;
    }
}
