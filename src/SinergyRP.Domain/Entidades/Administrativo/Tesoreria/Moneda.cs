using SinergyRP.Domain.Entidades.Seguridad;
using SinergyRP.Domain.Excepciones;
using SinergyRP.Domain.Guardias;

namespace SinergyRP.Domain.Entidades.Administrativo.Tesoreria;

public sealed class Moneda : EntidadBase, IEliminacionLogica, ICreacionActualizacion, ICreacionActualizacionPor
{
    public int IdOrganizacion { get; private set; }
    public string Codigo { get; private set; } = string.Empty;
    public string Nombre { get; private set; } = string.Empty;
    public int Decimales { get; private set; }
    public bool Activo { get; private set; }
    public DateTime? FechaEliminacion { get; private set; }
    public DateTime FechaCreacion { get; private set; }
    public DateTime? FechaActualizacion { get; private set; }
    public int? CreadoPorId { get; private set; }
    public int? ActualizadoPorId { get; private set; }

    public Organizacion Organizacion { get; private set; } = null!;

    public Moneda(int idOrganizacion, string codigo, string nombre, int decimales, int? creadoPorId)
    {
        IdOrganizacion = GuardiaDominio.MayorACero(idOrganizacion, nameof(idOrganizacion));
        Codigo = GuardiaDominio.NoEsNullOVacio(codigo, nameof(codigo));
        Nombre = GuardiaDominio.NoEsNullOVacio(nombre, nameof(nombre));
        Decimales = GuardiaDominio.MayorACero(decimales, nameof(decimales));
        CreadoPorId = GuardiaDominio.IdNumerico(creadoPorId, nameof(creadoPorId));
        Activo = true;
        FechaCreacion = DateTime.UtcNow;
    }

    public void Desactivar(int actualizadoPorId)
    {
        if (!Activo)
        {
            throw new ExcepcionDominio("La moneda ya está desactivada.", TipoErrorDominio.ReglaNegocio);
        }
        Activo = false;
        FechaEliminacion = DateTime.UtcNow;
        Tocar(actualizadoPorId);
    }

    public void Activar(int actualizadoPorId)
    {
        if (Activo)
        {
            throw new ExcepcionDominio("La moneda ya está activada.", TipoErrorDominio.ReglaNegocio);
        }
        Activo = true;
        FechaEliminacion = null;
        Tocar(actualizadoPorId);
    }

    public void Actualizar(string codigo, string nombre, int decimales, int actualizadoPorId)
    {
        Codigo = GuardiaDominio.NoEsNullOVacio(codigo, nameof(codigo));
        Nombre = GuardiaDominio.NoEsNullOVacio(nombre, nameof(nombre));
        Decimales = GuardiaDominio.MayorACero(decimales, nameof(decimales));
        Tocar(actualizadoPorId);
    }

    private void Tocar(int actualizadoPorId)
    {
        ActualizadoPorId = GuardiaDominio.MayorACero(actualizadoPorId, nameof(actualizadoPorId));
        FechaActualizacion = DateTime.UtcNow;
    }
}
