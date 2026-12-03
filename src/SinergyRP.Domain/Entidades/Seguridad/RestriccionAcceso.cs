using SinergyRP.Domain.Entidades;
using SinergyRP.Domain.Enumeraciones.Seguridad;
using SinergyRP.Domain.Excepciones;
using SinergyRP.Domain.Guardias;

namespace SinergyRP.Domain.Entidades.Seguridad;

public class RestriccionAcceso : EntidadBase, ICreacionActualizacionPor
{
    public int IdOrganizacion {get; private set;}
    public string Nombre {get; private set;}
    public string Mensaje {get; private set;}
    public DateTime Inicio {get; private set;}
    public DateTime Fin {get; private set;}
    public EstadoRestriccionAcceso Estado {get; private set;}
    public AlcanceRestriccionAcceso Alcance {get; private set;}
    public int? CreadoPorId {get; private set;}
    public int? ActualizadoPorId {get; private set;}

    public RestriccionAcceso(int idOrganizacion, string nombre, string mensaje, DateTime inicio, DateTime fin, AlcanceRestriccionAcceso alcance, int? creadoPorId)
    {
        IdOrganizacion = GuardiaDominio.IdNumerico(idOrganizacion, nameof(idOrganizacion));
        Nombre = GuardiaDominio.NoEsNullOVacio(nombre, nameof(nombre));
        Mensaje = GuardiaDominio.NoEsNullOVacio(mensaje, nameof(mensaje));
        Inicio = GuardiaDominio.DateTimeNoPredeterminada(inicio, nameof(inicio));
        Fin = GuardiaDominio.DateTimeNoPredeterminada(fin, nameof(fin));
        Alcance = GuardiaDominio.EstaEnEnum<AlcanceRestriccionAcceso>(alcance, nameof(alcance));
        CreadoPorId = GuardiaDominio.IdNumerico(creadoPorId, nameof(creadoPorId));

        if (Inicio >= Fin)
        {
            throw new ExcepcionDominio($"La fecha de inicio debe ser menor a la fecha de fin.", TipoErrorDominio.Validacion, nameof(inicio));
        }

        Estado = DeterminarEstado(Inicio, Fin, DateTime.UtcNow);
    }

    private static EstadoRestriccionAcceso DeterminarEstado(DateTime inicio, DateTime fin, DateTime referencia)
    {
        if (referencia < inicio)
        {
            return EstadoRestriccionAcceso.PROGRAMADO;
        }

        if (referencia >= fin)
        {
            return EstadoRestriccionAcceso.FINALIZADO;
        }

        return EstadoRestriccionAcceso.ACTIVO;
    }
}