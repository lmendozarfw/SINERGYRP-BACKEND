using SinergyRP.Domain.Excepciones;
using SinergyRP.Domain.Guardias;

namespace SinergyRP.Domain.Entidades.Administrativo.Cxc;

public class ClasificacionCliente : EntidadBase, IEliminacionLogica, ICreacionActualizacion, ICreacionActualizacionPor
{
    public int OrganizacionId { get; private set; }
    public string Codigo { get; private set; } = string.Empty;
    public string Descripcion { get; private set; } = string.Empty;
    public bool Activo { get; private set; }
    public DateTime? FechaEliminacion { get; private set; }
    public DateTime FechaCreacion { get; private set; }
    public DateTime? FechaActualizacion { get; private set; }
    public int? CreadoPorId { get; private set; }
    public int? ActualizadoPorId { get; private set; }

    private ClasificacionCliente()
    {
    }

    public ClasificacionCliente(int organizacionId, string codigo, string descripcion, int? creadoPorId)
    {
        OrganizacionId = GuardiaDominio.MayorACero(organizacionId, nameof(organizacionId));
        CreadoPorId = GuardiaDominio.IdNumerico(creadoPorId, nameof(creadoPorId));
        Aplicar(codigo, descripcion);
        Activo = true;
        FechaCreacion = DateTime.UtcNow;
    }

    public void Actualizar(string codigo, string descripcion, bool activo, int actualizadoPorId)
    {
        if (FechaEliminacion is not null)
            throw new ExcepcionDominio("La clasificación ya está eliminada.", TipoErrorDominio.ReglaNegocio);
        Aplicar(codigo, descripcion);
        Activo = activo;
        ActualizadoPorId = GuardiaDominio.MayorACero(actualizadoPorId, nameof(actualizadoPorId));
        FechaActualizacion = DateTime.UtcNow;
    }

    public void Desactivar(int actualizadoPorId)
    {
        if (FechaEliminacion is not null)
            throw new ExcepcionDominio("La clasificación ya está eliminada.", TipoErrorDominio.ReglaNegocio);
        Activo = false;
        FechaEliminacion = DateTime.UtcNow;
        ActualizadoPorId = GuardiaDominio.MayorACero(actualizadoPorId, nameof(actualizadoPorId));
        FechaActualizacion = DateTime.UtcNow;
    }

    private void Aplicar(string codigo, string descripcion)
    {
        Codigo = Texto(codigo, 30, nameof(codigo)).ToUpperInvariant();
        Descripcion = Texto(descripcion, 150, nameof(descripcion));
    }

    private static string Texto(string? valor, int maximo, string nombre)
    {
        var texto = GuardiaDominio.NoEsNullOVacio(valor, nombre).Trim();
        if (texto.Length > maximo)
            throw new ExcepcionDominio($"La propiedad {nombre} no puede exceder {maximo} caracteres.", TipoErrorDominio.Validacion, nombre);
        return texto;
    }
}
