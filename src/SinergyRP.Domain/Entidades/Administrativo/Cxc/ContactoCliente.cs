using SinergyRP.Domain.Guardias;

namespace SinergyRP.Domain.Entidades.Administrativo.Cxc;

public class ContactoCliente : EntidadBase
{
    public int ClienteId { get; private set; }
    public string Nombre { get; private set; } = string.Empty;
    public string? Puesto { get; private set; }
    public string? TipoContacto { get; private set; }
    public string? Telefono { get; private set; }
    public string? Email { get; private set; }
    public bool EsPrincipal { get; private set; }
    public bool Activo { get; private set; }

    public Cliente Cliente { get; private set; } = null!;

    public ContactoCliente(
        int clienteId,
        string nombre,
        string? puesto = null,
        string? tipoContacto = null,
        string? telefono = null,
        string? email = null,
        bool esPrincipal = false)
    {
        ClienteId = GuardiaDominio.MayorACero(clienteId, nameof(clienteId));
        Nombre = GuardiaDominio.NoEsNullOVacio(nombre, nameof(nombre));
        Puesto = GuardiaDominio.NormalizarString(puesto, nameof(puesto));
        TipoContacto = GuardiaDominio.NormalizarString(tipoContacto, nameof(tipoContacto));
        Telefono = GuardiaDominio.NormalizarString(telefono, nameof(telefono));
        Email = GuardiaDominio.NormalizarString(email, nameof(email));
        EsPrincipal = esPrincipal;
        Activo = true;
    }

    public void Actualizar(
        string nombre,
        string? puesto = null,
        string? tipoContacto = null,
        string? telefono = null,
        string? email = null,
        bool esPrincipal = false)
    {
        Nombre = GuardiaDominio.NoEsNullOVacio(nombre, nameof(nombre));
        Puesto = GuardiaDominio.NormalizarString(puesto, nameof(puesto));
        TipoContacto = GuardiaDominio.NormalizarString(tipoContacto, nameof(tipoContacto));
        Telefono = GuardiaDominio.NormalizarString(telefono, nameof(telefono));
        Email = GuardiaDominio.NormalizarString(email, nameof(email));
        EsPrincipal = esPrincipal;
    }

    public void MarcarPrincipal(bool esPrincipal)
    {
        EsPrincipal = esPrincipal;
    }
}
