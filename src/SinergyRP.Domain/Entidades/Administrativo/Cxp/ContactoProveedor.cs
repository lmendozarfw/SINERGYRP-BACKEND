using SinergyRP.Domain.Excepciones;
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
        Aplicar(nombre, puesto, tipoContacto, telefono, email, esPrincipal);
        Activo = true;
    }

    public void Actualizar(string nombre, string? puesto, string? tipoContacto, string? telefono, string? email, bool esPrincipal, bool activo)
    {
        Aplicar(nombre, puesto, tipoContacto, telefono, email, esPrincipal);
        Activo = activo;
    }

    public void QuitarPrincipal() => EsPrincipal = false;

    private void Aplicar(string nombre, string? puesto, string? tipoContacto, string? telefono, string? email, bool esPrincipal)
    {
        Nombre = Acotar(GuardiaDominio.NoEsNullOVacio(nombre, nameof(nombre)), 150, nameof(nombre));
        Puesto = Acotar(GuardiaDominio.NormalizarString(puesto, nameof(puesto)), 100, nameof(puesto));
        TipoContacto = Acotar(GuardiaDominio.NormalizarString(tipoContacto, nameof(tipoContacto)), 30, nameof(tipoContacto));
        Telefono = Acotar(GuardiaDominio.NormalizarString(telefono, nameof(telefono)), 50, nameof(telefono));
        Email = Acotar(GuardiaDominio.NormalizarString(email, nameof(email)), 254, nameof(email));
        EsPrincipal = esPrincipal;
    }

    private static string? Acotar(string? valor, int maximo, string nombre)
    {
        if (valor is null)
            return null;
        if (valor.Length > maximo)
            throw new ExcepcionDominio($"La propiedad {nombre} no puede exceder {maximo} caracteres.", TipoErrorDominio.Validacion, nombre);
        return valor;
    }
}
